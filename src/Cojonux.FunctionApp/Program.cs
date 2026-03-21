using System.Reflection;
using Cojonux.Infrastructure;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

// Application Insights isn't enabled by default. See https://aka.ms/AAt8mw4.
// builder.Services
//     .AddApplicationInsightsTelemetryWorkerService()
//     .ConfigureFunctionsApplicationInsights();

var appName = Assembly.GetExecutingAssembly().GetName().Name;
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Worker", LogEventLevel.Warning)
    .MinimumLevel.Override("Host", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Error)
    .MinimumLevel.Override("Function", LogEventLevel.Debug)
    .MinimumLevel.Override("Azure.Storage", LogEventLevel.Error)
    .MinimumLevel.Override("Azure.Core", LogEventLevel.Error)
    .MinimumLevel.Override("Azure.Identity", LogEventLevel.Error)
    .Enrich.WithProperty("Application", appName)
    .Enrich.FromLogContext()
    //.WriteTo.ApplicationInsights(TelemetryConfiguration.CreateDefault(), TelemetryConverter.Traces)
    .WriteTo.Console(theme: AnsiConsoleTheme.Code)
    .CreateLogger();

builder.Services.AddLogging(lb => { lb.ClearProviders().AddSerilog(Log.Logger, true);});
//builder.Services.AddLogging(lb => { lb.AddSerilog(Log.Logger, true); });

builder.Services.AddInfrastructure();

if (builder.Configuration["Environment"] == "Development")
    builder.Services.AddAppSettings(builder.Configuration);
else
    builder.Services.AddAppSettings(builder.Configuration); // TODO - Here use Azure KeyVault


builder.Build().Run();