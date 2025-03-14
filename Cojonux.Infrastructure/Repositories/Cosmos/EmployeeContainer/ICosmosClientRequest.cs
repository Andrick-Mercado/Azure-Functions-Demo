using System.Net;
using Cojonux.Infrastructure.Models;
using Microsoft.Azure.Cosmos;

namespace Cojonux.Infrastructure.Repositories.Cosmos.EmployeeContainer;

public interface ICosmosClientRequest<T>
{
    Task<RepoResult<T>> GetEntitiesAsync(Container container, string query);
    Task<Result<T>> GetEntityAsync(Container container, string query);
    Task<EntityExistResult<T>> GetEntityIfExistAsync(Container container, string query);
    Task<Result<bool>> DoesEntityExistAsync(Container container, string quer, string entityIdy);
    Task<Result<T>> SaveNewEntityAsync(Container container, T entity, string versionId);
    Task<IntegratedResult<T>> SaveNewEntityAsync(Container container, T entity, string versionId, string entityIdentifier);
    Task<RepoResult<T>> SaveNewEntitiesAsync(Container container, IEnumerable<T> entities);
    Task<Result<T>> UpdateExistingEntityAsync(Container container, T entity, string entityId, string versionId);
    Task<IntegratedResult<T>> UpdateExistingEntityAsync(Container container, T entity, string entityId, string versionId, string entityIdentifier);
}

public class CosmosClientRequest<T> : ICosmosClientRequest<T>
{
    public async Task<Result<bool>> DoesEntityExistAsync(Container container, string query, string entityId)
    {
        try
        {
            var iterator = container.GetItemQueryIterator<T>(query);
            FeedResponse<T> page = await iterator.ReadNextAsync();

            //Console.WriteLine($"Total rous to see if entity exist. {page.RequestCharge}");

            if (page.StatusCode == HttpStatusCode.OK && page.Resource.Any())
                return Result<bool>.Successful(true);

            if (page.StatusCode == HttpStatusCode.OK)
                return Result<bool>.Successful(false);

            return Result<bool>.NotSuccessful(new List<string> { $"Searching for id: {entityId}. Cosmost did not return ok. Status: {page.StatusCode}" });
        }

        catch (CosmosException exception)
        {
            return Result<bool>.NotSuccessful(new List<string> { $"Status Code: {exception.StatusCode}. Message: {exception.Message}. Response Body: {exception.ResponseBody}" });
        }

        catch (Exception exception)
        {
            return Result<bool>.NotSuccessful(new List<string> { $"Message: {exception.Message}. Stack trace: {exception.StackTrace}" });
        }
    }

    public async Task<RepoResult<T>> GetEntitiesAsync(Container container, string query)
    {
        var entity = new List<T>();
        var errors = new List<UnsuccessfulEntites<T>>();
        var continuationToken = default(string);
        double totalRous = 0;

        do
        {
            try
            {
                var iterator = container.GetItemQueryIterator<T>(query, continuationToken);
                FeedResponse<T> page = await iterator.ReadNextAsync();
                entity.AddRange(page.Resource);
                continuationToken = page.ContinuationToken;
                totalRous += page.RequestCharge;
            }
            catch (Exception exception)
            {
                errors.Add(new UnsuccessfulEntites<T>(GetEntityInstance(), exception.Message));
            }
        } while (continuationToken != null);

        //Console.WriteLine($"Total rous to GET all {entity.Count} entities: {totalRous}");
        bool isSuccessful = !errors.Any();
        return new RepoResult<T>(isSuccessful, entity, errors);
    }

    public async Task<Result<T>> GetEntityAsync(Container container, string query)
    {
        try
        {
            var iterator = container.GetItemQueryIterator<T>(query);
            FeedResponse<T> page = await iterator.ReadNextAsync();

            if (page.StatusCode == HttpStatusCode.OK && page.Resource.Count() == 1)
                return Result<T>.Successful(page.Resource.First());

            else
            {
                if (page.StatusCode == HttpStatusCode.OK && page.Resource.Count() == 0)
                    return Result<T>.NotSuccessful(new List<string> { $"Entity does not exist" });

                if (page.StatusCode == HttpStatusCode.OK && page.Resource.Count() > 1)
                    return Result<T>.NotSuccessful(new List<string> { $"Multiple entities exist using this query." });

                return Result<T>.NotSuccessful(new List<string> { $"Status: {page?.StatusCode}. Could not find entity" });
            }
        }
        catch (Exception exception)
        {
            return Result<T>.NotSuccessful(new List<string>
            {
                $"Helix Employee Repo Exception thrown when getting employee by id. Exception: {exception.Message}. Stack trace: {exception.StackTrace}"
            });
        }
    }

    public async Task<EntityExistResult<T>> GetEntityIfExistAsync(Container container, string query)
    {
        try
        {
            var iterator = container.GetItemQueryIterator<T>(query);
            FeedResponse<T> page = await iterator.ReadNextAsync();

            if (page.StatusCode == HttpStatusCode.OK && page.Resource.Count() == 1)
                return new EntityExistResult<T>(true, true, page.Resource.First());

            else
            {
                if (page.StatusCode == HttpStatusCode.OK && page.Resource.Count() == 0)
                    return new EntityExistResult<T>(true, false, GetEntityInstance());

                if (page.StatusCode == HttpStatusCode.OK && page.Resource.Count() > 1)
                    return new EntityExistResult<T>(false, false, GetEntityInstance(), $"Multiple entities exist using this query {query}.");

                return new EntityExistResult<T>(true, false, GetEntityInstance());
            }
        }
        catch (CosmosException exception)
        {
            return new EntityExistResult<T>(false, false, GetEntityInstance(), $"Repo Exception thrown when getting entity if exist. Query: {query}. Exception: {exception.Message}. Stack trace: {exception.StackTrace}");
        }

        catch (Exception exception)
        {
            return new EntityExistResult<T>(false, false, GetEntityInstance(), $"Repo Exception thrown when getting entity if exist. Query: {query}. Exception: {exception.Message}. Stack trace: {exception.StackTrace}");
        }
    }

    public async Task<RepoResult<T>> SaveNewEntitiesAsync(Container container, IEnumerable<T> entities)
    {
        var successfulEntites = new List<T>();
        var unsuccessfulEntities = new List<UnsuccessfulEntites<T>>();

        foreach (var entity in entities)
        {
            var result = await SaveNewEntityAsync(container, entity, null);
            if (result.IsSuccessful)
                successfulEntites.Add(result.Data);

            if (result.IsNotSuccessful)
                unsuccessfulEntities.Add(new UnsuccessfulEntites<T>(entity, result.Errors.FirstOrDefault()));
        }

        return unsuccessfulEntities.Any() ? new RepoResult<T>(false, successfulEntites, unsuccessfulEntities) : new RepoResult<T>(true, successfulEntites, unsuccessfulEntities);
    }

    public async Task<Result<T>> SaveNewEntityAsync(Container container, T entity, string versionId)
    {
        try
        {
            var requestOptions = new ItemRequestOptions { IfMatchEtag = versionId };

            ItemResponse<T> result = await container.CreateItemAsync<T>(entity);

            if (result.StatusCode == HttpStatusCode.Created || result.StatusCode == HttpStatusCode.OK)
                return Result<T>.Successful(entity);

            else
                return Result<T>.NotSuccessful(new List<string> { $"{result.StatusCode}" });
        }

        catch (CosmosException exception)
        {
            return Result<T>.NotSuccessful(new List<string> { $"Status Code: {exception.StatusCode}. Message: {exception.Message}. Response Body: {exception.ResponseBody}" });
        }

        catch (Exception exception)
        {
            return Result<T>.NotSuccessful(new List<string> { $"Message: {exception.Message}" });
        }
    }

    public async Task<IntegratedResult<T>> SaveNewEntityAsync(Container container, T entity, string versionId, string entityIdentifier)
    {
        try
        {
            var requestOptions = new ItemRequestOptions { IfMatchEtag = versionId };
            ItemResponse<T> result = await container.CreateItemAsync<T>(entity);
            return result.StatusCode == HttpStatusCode.Created || result.StatusCode == HttpStatusCode.OK ?
                new IntegratedResult<T>(entity, false) :
                new IntegratedResult<T>(GetEntityInstance(), true, new Issue());
        }

        catch (CosmosException exception)
        {
            return new IntegratedResult<T>(GetEntityInstance(), true, new Issue());
        }

        catch (Exception exception)
        {
            return new IntegratedResult<T>(GetEntityInstance(), true, new Issue());
        }
    }

    public async Task<Result<T>> UpdateExistingEntityAsync(Container container, T entity, string entityId, string versionId)
    {
        try
        {
            var requestOptions = new ItemRequestOptions { IfMatchEtag = versionId };
            ItemResponse<T> result = await container.ReplaceItemAsync<T>(entity, entityId, null, requestOptions);
            if (result.StatusCode == HttpStatusCode.Created || result.StatusCode == HttpStatusCode.OK)
                return Result<T>.Successful(result.Resource);

            else
            {
                return Result<T>.NotSuccessful(new List<string> { $"{result.StatusCode}" });
            }
        }

        catch (CosmosException exception)
        {
            return Result<T>.NotSuccessful(new List<string> { $"Status Code: {exception.StatusCode}. Message: {exception.Message}. Response Body: {exception.ResponseBody}" });
        }

        catch (Exception exception)
        {
            return Result<T>.NotSuccessful(new List<string> { $"Message: {exception.Message}" });
        }
    }

    public async Task<IntegratedResult<T>> UpdateExistingEntityAsync(Container container, T entity, string entityId, string versionId, string entityIdentifier)
    {
        try
        {
            var requestOptions = new ItemRequestOptions { IfMatchEtag = versionId };
            ItemResponse<T> result = await container.ReplaceItemAsync<T>(entity, entityId, null, requestOptions);
            return result.StatusCode == HttpStatusCode.Created || result.StatusCode == HttpStatusCode.OK ?
                new IntegratedResult<T>(entity, false) :
                new IntegratedResult<T>(GetEntityInstance(), true, new Issue());
        }

        catch (CosmosException exception)
        {
            return new IntegratedResult<T>(GetEntityInstance(), true, new Issue());
        }

        catch (Exception exception)
        {
            return new IntegratedResult<T>(GetEntityInstance(), true, new Issue());
        }
    }

    private T GetEntityInstance()
    {
        return default;
    }
}