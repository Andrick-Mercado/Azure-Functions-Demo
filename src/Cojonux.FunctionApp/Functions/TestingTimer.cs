using Cojonux.Application.Common.Interfaces;
using Cojonux.Infrastructure.ExtMethods;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cojonux.FunctionApp.Functions;

public class TestingTimer
{
    private readonly ILogger<TestingTimer> _logger;
    private readonly IApplicationDbContext _context;

    public TestingTimer(ILogger<TestingTimer> logger, IApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    [Function("TestingTimer")]
    public async Task TestingTimerAsync([TimerTrigger("0 * * * * *", RunOnStartup = false)] TimerInfo myTimer, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(GetAllCancellationTokenMetaData(cancellationToken));
            _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");
            if (myTimer.ScheduleStatus is not null)
            {
                _logger.LogInformation($"Next timer schedule at: {myTimer.ScheduleStatus.Next}");
            }
            _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");

            await Task.Delay(TimeSpan.FromSeconds(55), cancellationToken);

            var employees = await _context.Employees
                //.Where(x => x.Name.StartsWith("A"))
                .ToListAsync(cancellationToken);

            _logger.LogInformation(employees.ToJsonCamelCase());
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation($"{nameof(TestingTimerAsync)} was cancelled.");
            _logger.LogInformation(GetAllCancellationTokenMetaData(cancellationToken));
            throw;
        }
        catch (Exception e)
        {
            _logger.LogCritical($"Exception in {nameof(TestingTimerAsync)}: {e.Message}, {e.StackTrace}");
            throw;
        }
    }

    private static string GetAllCancellationTokenMetaData(CancellationToken cancellationToken)
    {
        return $"IsCancellationRequested: {cancellationToken.IsCancellationRequested}, " +
               $"CanBeCanceled: {cancellationToken.CanBeCanceled}";
    }

}