using System.Net;
using Cojonux.Infrastructure.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;

namespace Cojonux.Infrastructure.Repositories.Cosmos.EmployeeContainer;

public interface ICosmosClientRequest<T>
{
    Task<RepoResult<T>> GetEntitiesAsync(Container container, string query);
    Task<Result<T>> GetEntityAsync(Container container, string query);
    Task<EntityExistResult<T>> GetEntityIfExistAsync(Container container, string query);
    Task<Result<bool>> DoesEntityExistAsync(Container container, string query, string entityIdy);
    Task<Result<T>> SaveNewEntityAsync(Container container, T entity, string versionId);
    Task<RepoResult<T>> SaveNewEntitiesAsync(Container container, IEnumerable<T> entities);
    Task<Result<T>> UpdateExistingEntityAsync(Container container, T entity, string entityId, string versionId);
}

public class CosmosClientRequest<T> : ICosmosClientRequest<T>
{
    private readonly ILogger<CosmosClientRequest<T>> _logger;

    public CosmosClientRequest(ILogger<CosmosClientRequest<T>> logger)
    {
        _logger = logger;
    }

    public async Task<Result<bool>> DoesEntityExistAsync(Container container, string query, string entityId)
    {
        try
        {
            var iterator = container.GetItemQueryIterator<T>(query);
            FeedResponse<T> page = await iterator.ReadNextAsync();

            _logger.LogInformation("Total RUs for {MethodName} to see if entity exists. Request charge: {RequestCharge}", nameof(DoesEntityExistAsync), page.RequestCharge);
            if (page.StatusCode == HttpStatusCode.OK && page.Resource.Any())
                return Result<bool>.Successful(true);

            if (page.StatusCode == HttpStatusCode.OK)
                return Result<bool>.Successful(false);

            return Result<bool>.NotSuccessful([$"Searching for id: {entityId}. Cosmost did not return ok. Status: {page.StatusCode}"]);
        }

        catch (CosmosException exception)
        {
            return Result<bool>.NotSuccessful([$"Status Code: {exception.StatusCode}. Message: {exception.Message}. Response Body: {exception.ResponseBody}"]);
        }

        catch (Exception exception)
        {
            return Result<bool>.NotSuccessful([$"Message: {exception.Message}. Stack trace: {exception.StackTrace}"]);
        }
    }

    public async Task<RepoResult<T>> GetEntitiesAsync(Container container, string query)
    {
        var entities = new List<T>();
        var errors = new List<UnsuccessfulEntites<T>>();
        var totalRous = 0.0;

        try
        {
            var iterator = container.GetItemQueryIterator<T>(query);
            while (iterator.HasMoreResults)
            {
                FeedResponse<T> response = await iterator.ReadNextAsync();
                totalRous += response.RequestCharge;
                entities.AddRange(response.Resource);
            }
        }
        catch (CosmosException ex)
        {
            _logger.LogError(ex, "CosmosException occurred while getting entities.");
            errors.Add(new UnsuccessfulEntites<T>(default, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while getting entities.");
            errors.Add(new UnsuccessfulEntites<T>(default, ex.Message));
        }

        _logger.LogInformation("Total RUs for {MethodName} to get entities. Request charge: {RequestCharge}", nameof(GetEntitiesAsync), totalRous);
        return new RepoResult<T>(isSuccessful: errors.Any() is false, entities, errors);
    }

    public async Task<Result<T>> GetEntityAsync(Container container, string query)
    {
        try
        {
            var iterator = container.GetItemQueryIterator<T>(query);
            while (iterator.HasMoreResults)
            {
                FeedResponse<T> response = await iterator.ReadNextAsync();
                if (response.StatusCode == HttpStatusCode.OK && response.Resource.Count() == 1)
                    return Result<T>.Successful(response.Resource.First());

                if (response.StatusCode == HttpStatusCode.OK && response.Resource.Count() == 0)
                    return Result<T>.NotSuccessful(["Entity does not exist"]);

                if (response.StatusCode == HttpStatusCode.OK && response.Resource.Count() > 1)
                    return Result<T>.NotSuccessful(["Multiple entities exist using this query."]);
            }

            return Result<T>.NotSuccessful(["Could not find entity"]);
        }
        catch (CosmosException ex)
        {
            return Result<T>.NotSuccessful([$"Status Code: {ex.StatusCode}. Message: {ex.Message}. Response Body: {ex.ResponseBody}"]);
        }
        catch (Exception ex)
        {
            return Result<T>.NotSuccessful([$"Message: {ex.Message}. Stack trace: {ex.StackTrace}"]);
        }
    }

    public async Task<EntityExistResult<T>> GetEntityIfExistAsync(Container container, string query)
    {
        try
        {
            var iterator = container.GetItemQueryIterator<T>(query);
            while (iterator.HasMoreResults)
            {
                FeedResponse<T> response = await iterator.ReadNextAsync();
                if (response.StatusCode == HttpStatusCode.OK && response.Resource.Count() == 1)
                    return EntityExistResult<T>.EntityExist(response.Resource.First());

                if (response.StatusCode == HttpStatusCode.OK && response.Resource.Count() == 0)
                    return EntityExistResult<T>.EntityDoesNotExist();

                if (response.StatusCode == HttpStatusCode.OK && response.Resource.Count() > 1)
                    return EntityExistResult<T>.NotSuccessful([$"Multiple entities exist using this query {query}."]);
            }

            return EntityExistResult<T>.EntityDoesNotExist();
        }
        catch (CosmosException exception)
        {
            return EntityExistResult<T>.NotSuccessful([$"Repo Exception thrown when getting entity if exist. Query: {query}. Exception: {exception.Message}. Stack trace: {exception.StackTrace}"]);
        }
        catch (Exception exception)
        {
            return EntityExistResult<T>.NotSuccessful([$"Repo Exception thrown when getting entity if exist. Query: {query}. Exception: {exception.Message}. Stack trace: {exception.StackTrace}"]);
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
                unsuccessfulEntities.Add(new UnsuccessfulEntites<T>(entity, string.Join(", ", result.Errors)));
        }

        return unsuccessfulEntities.Count != 0 ?
            new RepoResult<T>(false, successfulEntites, unsuccessfulEntities) :
            new RepoResult<T>(true, successfulEntites, unsuccessfulEntities);
    }

    public async Task<Result<T>> SaveNewEntityAsync(Container container, T entity, string versionId)
    {
        try
        {
            var requestOptions = new ItemRequestOptions { IfMatchEtag = versionId };
            ItemResponse<T> result = await container.CreateItemAsync<T>(entity, requestOptions: requestOptions);
            if (result.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK)
                return Result<T>.Successful(entity);

            return Result<T>.NotSuccessful([$"{result.StatusCode}"]);
        }

        catch (CosmosException exception)
        {
            return Result<T>.NotSuccessful([$"Status Code: {exception.StatusCode}. Message: {exception.Message}. Response Body: {exception.ResponseBody}"]);
        }

        catch (Exception exception)
        {
            return Result<T>.NotSuccessful([$"Message: {exception.Message}"]);
        }
    }

    public async Task<Result<T>> UpdateExistingEntityAsync(Container container, T entity, string entityId, string versionId)
    {
        try
        {
            var requestOptions = new ItemRequestOptions { IfMatchEtag = versionId };
            ItemResponse<T> result = await container.ReplaceItemAsync<T>(entity, entityId, requestOptions: requestOptions);
            if (result.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK)
                return Result<T>.Successful(result.Resource);

            return Result<T>.NotSuccessful([$"{result.StatusCode}"]);
        }

        catch (CosmosException exception)
        {
            return Result<T>.NotSuccessful([$"Status Code: {exception.StatusCode}. Message: {exception.Message}. Response Body: {exception.ResponseBody}"]);
        }

        catch (Exception exception)
        {
            return Result<T>.NotSuccessful([$"Message: {exception.Message}"]);
        }
    }
}