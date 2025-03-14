using Cojonux.Infrastructure.Context;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Cojonux.FunctionApp.Functions;

public class TestingTimer
{
    private readonly ILogger<TestingTimer> _logger;

    public TestingTimer(ILogger<TestingTimer> logger)
    {
        _logger = logger;
    }

    [Function("TestingTimer")]
    public void Run([TimerTrigger("0 30 * * * *", RunOnStartup = true)] TimerInfo myTimer)
    {
        _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");

        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation($"Next timer schedule at: {myTimer.ScheduleStatus.Next}");
        }

        _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");
    }
}