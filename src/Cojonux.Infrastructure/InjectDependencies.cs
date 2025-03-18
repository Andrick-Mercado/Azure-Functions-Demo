using Cojonux.Infrastructure.Context;
using Cojonux.Infrastructure.Repositories.Cosmos;
using Cojonux.Infrastructure.Repositories.Cosmos.EmployeeContainer;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Fluent;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cojonux.Infrastructure;

public static class InjectDependencies
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {

        // Database
        services.AddSingleton<ICosmosRepo, CosmosRepo>();
        services.AddSingleton(typeof(ICosmosClientRequest<>), typeof(CosmosClientRequest<>));

        return services;
    }

    public static IServiceCollection AddAppSettings(this IServiceCollection services, IConfiguration namedConfigurationSection)
    {
        services.AddSingleton<IConfigurationSettingsService>(provider =>
            new ConfigurationSettingsEnvironmentConfigurations(namedConfigurationSection));
        return services;
    }
}