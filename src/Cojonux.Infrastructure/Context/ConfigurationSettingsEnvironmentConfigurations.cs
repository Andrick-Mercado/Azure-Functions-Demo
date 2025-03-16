using Microsoft.Extensions.Configuration;

namespace Cojonux.Infrastructure.Context;

public class ConfigurationSettingsEnvironmentConfigurations : IConfigurationSettingsService
{
    public AppSettings AppSettings { get; }

    public ConfigurationSettingsEnvironmentConfigurations(IConfiguration configuration)
    {
        AppSettings = new AppSettings();
        configuration.Bind(AppSettings);
    }
}