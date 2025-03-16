using Cojonux.Infrastructure.Context;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Fluent;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cojonux.Infrastructure;

public static class InjectDependencies
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // var client = new CosmosClientBuilder("https://localhost:8081", "C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==")
        //     .WithSerializerOptions(new CosmosSerializationOptions {  PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase })
        //     .Build();
        return services;
    }

    public static IServiceCollection AddAppSettings(this IServiceCollection services, IConfiguration namedConfigurationSection)
    {
        services.AddSingleton<IConfigurationSettingsService>(provider =>
            new ConfigurationSettingsEnvironmentConfigurations(namedConfigurationSection));
        return services;
    }
}