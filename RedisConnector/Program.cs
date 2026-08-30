using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.WindowsServices;
using Microsoft.Extensions.Logging;
using MyAgentService;

var builder = Host.CreateApplicationBuilder(args);

// Configure as Windows Service
builder.Services.AddWindowsService();

// Configure logging
builder.Logging.AddEventLog(new Microsoft.Extensions.Logging.EventLog.EventLogSettings
{
    LogName = "Application",
    SourceName = "EucAgent"
});

// Add hosted services
builder.Services.AddHostedService<AgentService>();

var host = builder.Build();

// Add a shutdown handler for graceful shutdown
var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStopping.Register(() =>
{
    var logger = host.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Service is shutting down gracefully");
});

await host.RunAsync();
