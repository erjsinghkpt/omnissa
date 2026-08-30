using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SharedContracts;
using System.IO.Pipes;

namespace MyAgentService;

/// <summary>
/// Main hosted service that runs the IPC Named Pipe server for the EUC Agent
/// </summary>
public class AgentService : BackgroundService
{
    private readonly ILogger<AgentService> _logger;
    private readonly IHostApplicationLifetime _lifetime;
    private CancellationTokenSource? _internalCts;
    private PipeServer? _pipeServer;

    public AgentService(ILogger<AgentService> logger, IHostApplicationLifetime lifetime)
    {
        _logger = logger;
        _lifetime = lifetime;
    }

    /// <summary>
    /// Starts the service and initializes the Named Pipe server
    /// </summary>
    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("EUC Agent Service starting");

        try
        {
            _internalCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            
            // Initialize and start the pipe server
            _pipeServer = new PipeServer(_logger);
            await _pipeServer.InitializeAsync(_internalCts.Token);
            
            _logger.LogInformation("EUC Agent Service started successfully");
            await base.StartAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start EUC Agent Service");
            _lifetime.StopApplication();
            throw;
        }
    }

    /// <summary>
    /// Main execution loop
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation("EUC Agent Service is running");
            
            if (_pipeServer != null)
            {
                await _pipeServer.RunAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Service execution cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in service execution");
            throw;
        }
    }

    /// <summary>
    /// Stops the service gracefully
    /// </summary>
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("EUC Agent Service stopping");

        try
        {
            _internalCts?.Cancel();
            _pipeServer?.Dispose();
            
            await base.StopAsync(cancellationToken);
            _logger.LogInformation("EUC Agent Service stopped");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during service shutdown");
        }
    }

    public override void Dispose()
    {
        _internalCts?.Dispose();
        _pipeServer?.Dispose();
        base.Dispose();
    }
}
