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
        string databaseId = "CojonuxDB";
        string employeesContainerId = "Employees";

        string endpoint = configurationSettingsService.AppSettings.CosmosDbEndpoint;
        string masterkey = configurationSettingsService.AppSettings.CosmosDbMasterKey;

        Client = new CosmosClient(endpoint, masterkey,
            new CosmosClientOptions
            {
                ConnectionMode = ConnectionMode.Gateway,
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                }
            });

        // var client = new CosmosClientBuilder("https://localhost:8081", "C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==")
        //     .WithSerializerOptions(new CosmosSerializationOptions {  PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase })
        //     .Build();

        EmployeeContainer = Client.GetContainer(databaseId, employeesContainerId);
    }
}