using Cojonux.Application.Common.Interfaces;
using Cojonux.Infrastructure.ExtMethods;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Cojonux.FunctionApp.Functions;

public class TestingTimer
{
    private readonly ILogger<TestingTimer> _logger;
    private readonly IApplicationDbContext _context;
    private readonly IHostApplicationLifetime _appLifetime;

    public TestingTimer(ILogger<TestingTimer> logger, IApplicationDbContext context, IHostApplicationLifetime appLifetime)
    {
        _logger = logger;
        _context = context;
        _appLifetime = appLifetime;
    }

    [Function("TestingTimer")]
    public async Task TestingTimerAsync([TimerTrigger("0 * * * * *", RunOnStartup = false)] TimerInfo myTimer, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("C# Timer trigger function executed at: {Time}", DateTime.UtcNow);
            if (myTimer.ScheduleStatus is not null)
            {
                _logger.LogInformation("Next timer schedule at: {Next}", myTimer.ScheduleStatus.Next);
            }

            await Task.Delay(TimeSpan.FromSeconds(55), cancellationToken);

            var employees = await _context.Employees
                //.Where(x => x.Name.StartsWith("A"))
                .ToListAsync(cancellationToken);

            _logger.LogInformation(employees.ToJsonCamelCase());
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            var reason = GetCancellationReason();
            _logger.LogCritical("{Function} was cancelled. Reason: {Reason}", nameof(TestingTimerAsync), reason);
            throw;
        }
        catch (Exception e)
        {
            _logger.LogCritical(e, "Exception in {Function}", nameof(TestingTimerAsync));
            throw;
        }
    }

    private string GetCancellationReason()
    {
        if (_appLifetime.ApplicationStopping.IsCancellationRequested)
            return "Host is shutting down (scale-in, restart, or deployment)";

        if (_appLifetime.ApplicationStopped.IsCancellationRequested)
            return "Host has stopped";

        if(_appLifetime.ApplicationStarted.IsCancellationRequested)
            return "Host is starting up, why did it fail?";

        return "Function-level cancellation (timeout or manual trigger)";
    }
}