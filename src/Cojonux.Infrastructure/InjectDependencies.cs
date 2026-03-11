using Cojonux.Application.Common.Interfaces;
using Cojonux.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cojonux.Infrastructure;

public static class InjectDependencies
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Database
        services.AddDbContext<CojonuxDbContext>((sp, options) =>
        {
            var configService = sp.GetRequiredService<IConfigurationSettingsService>();
            options.UseCosmos(
                configService.AppSettings.CosmosDbEndpoint,
                configService.AppSettings.CosmosDbMasterKey,
                databaseName: CojonuxDbContext.DatabaseName);
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<CojonuxDbContext>());

        return services;
    }

    public static IServiceCollection AddAppSettings(this IServiceCollection services, IConfiguration namedConfigurationSection)
    {
        services.AddSingleton<IConfigurationSettingsService>(provider =>
            new ConfigurationSettingsEnvironmentConfigurations(namedConfigurationSection));
        return services;
    }
}