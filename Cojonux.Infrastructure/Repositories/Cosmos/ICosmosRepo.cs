using Cojonux.Infrastructure.Context;
using Microsoft.Azure.Cosmos;

namespace Cojonux.Infrastructure.Repositories.Cosmos;

public interface ICosmosRepo
{
    CosmosClient Client { get; }
    Container EmployeeContainer { get; }
}

public class CosmosRepo : ICosmosRepo
{
    public CosmosClient Client { get; }
    public Container EmployeeContainer { get; }

    public CosmosRepo(IConfigurationSettingsService configurationSettingsService)
    {
        string databaseId = configurationSettingsService.AppSettings.DatabaseConnectionString; // Database name
        string helixEmployeesContainerId = "HelixEmployees";

        string endpoint = configurationSettingsService.AppSettings.DatabaseConnectionString; // Endpoint
        string masterkey = configurationSettingsService.AppSettings.DatabaseConnectionString; // Master key

        Client = new CosmosClient(endpoint, masterkey,
            new CosmosClientOptions
            {
                ConnectionMode = ConnectionMode.Gateway,
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                }
            });

        EmployeeContainer = Client.GetContainer(databaseId, helixEmployeesContainerId);
    }
}