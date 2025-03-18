using Cojonux.Infrastructure.ExtMethods;
using Cojonux.Infrastructure.Repositories.Cosmos;
using Cojonux.Infrastructure.Repositories.Cosmos.EmployeeContainer;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Cojonux.FunctionApp.Functions;

public class TestingTimer
{
    private readonly ILogger<TestingTimer> _logger;
    private readonly ICosmosRepo _cosmosRepo;
    private readonly ICosmosClientRequest<dynamic> _cosmosClientRequest;

    public TestingTimer(ILogger<TestingTimer> logger, ICosmosRepo cosmosRepo, ICosmosClientRequest<dynamic> cosmosClientRequest)
    {
        _logger = logger;
        _cosmosRepo = cosmosRepo;
        _cosmosClientRequest = cosmosClientRequest;
    }

    [Function("TestingTimer")]
    public async Task TestingTimerAsync([TimerTrigger("0 30 * * * *", RunOnStartup = true)] TimerInfo myTimer,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");

        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation($"Next timer schedule at: {myTimer.ScheduleStatus.Next}");
        }

        _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");


        var query = "SELECT * FROM c";
        var container = _cosmosRepo.EmployeeContainer;
        var result = await _cosmosClientRequest.GetEntitiesAsync(container, query);

        _logger.LogInformation(result.SuccessfulEntity.ToJsonCamelCase());
    }
}