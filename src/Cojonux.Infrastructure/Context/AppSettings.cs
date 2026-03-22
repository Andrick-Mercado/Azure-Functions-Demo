namespace Cojonux.Infrastructure.Context;

public class AppSettings
{
    public string CosmosDbEndpoint { get; set; } = null!;
    public string CosmosDbMasterKey { get; set; } = null!;
}