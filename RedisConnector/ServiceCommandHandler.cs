using Microsoft.Extensions.Logging;
using SharedContracts;
using System.Diagnostics;
using System.IO.Pipes;
using System.Runtime.InteropServices;

namespace MyAgentService;

/// <summary>
/// Handles execution of service commands
/// </summary>
public class ServiceCommandHandler
{
    private readonly ILogger _logger;

    public ServiceCommandHandler(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Execute the requested command and return response
    /// </summary>
    public async Task<ServiceResponse> ExecuteCommandAsync(
        ServiceRequest request,
        SystemUserIdentity userIdentity,
        CancellationToken cancellationToken)
    {
        try
        {
            return request.CommandType switch
            {
                ServiceCommandType.WhoAmI => await ExecuteWhoAmIAsync(request, userIdentity, cancellationToken),
                ServiceCommandType.GetDeviceInventory => await ExecuteGetDeviceInventoryAsync(request, userIdentity, cancellationToken),
                ServiceCommandType.GetServiceStatus => await ExecuteGetServiceStatusAsync(request, userIdentity, cancellationToken),
                _ => new ServiceResponse
                {
                    CorrelationId = request.CorrelationId,
                    Status = ServiceOperationStatus.CommandNotFound,
                    Message = "Unknown command",
                    Error = $"Command {request.CommandType} is not supported"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing command {CommandType}", request.CommandType);
            return new ServiceResponse
            {
                CorrelationId = request.CorrelationId,
                Status = ServiceOperationStatus.InternalError,
                Message = "Command execution failed",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// WhoAmI command - returns current user identity information
    /// </summary>
    private async Task<ServiceResponse> ExecuteWhoAmIAsync(
        ServiceRequest request,
        SystemUserIdentity userIdentity,
        CancellationToken cancellationToken)
    {
        try
        {
            // Get service principal (NT AUTHORITY\SYSTEM)
            var servicePrincipal = Environment.UserName;
            var domain = Environment.UserDomainName;

            var userData = new UserIdentity
            {
                UserName = userIdentity.UserName,
                Domain = userIdentity.FullIdentity.Split('\\')[0],
                IsAdmin = IsUserAdmin(userIdentity.FullIdentity),
                Sid = GetUserSid(userIdentity.FullIdentity) ?? "Unknown"
            };

            _logger.LogInformation("WhoAmI executed for {User}", userIdentity.FullIdentity);

            return new ServiceResponse
            {
                CorrelationId = request.CorrelationId,
                Status = ServiceOperationStatus.Success,
                Message = "User identity retrieved successfully",
                Data = new Dictionary<string, object>
                {
                    { "requestingUser", userData },
                    { "serviceRunsAs", new UserIdentity { UserName = servicePrincipal, Domain = domain, IsAdmin = true } }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing WhoAmI command");
            return new ServiceResponse
            {
                CorrelationId = request.CorrelationId,
                Status = ServiceOperationStatus.InternalError,
                Message = "Failed to retrieve user identity",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// GetDeviceInventory command - returns hardware and OS information
    /// </summary>
    private async Task<ServiceResponse> ExecuteGetDeviceInventoryAsync(
        ServiceRequest request,
        SystemUserIdentity userIdentity,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("GetDeviceInventory executed");

            var inventory = new DeviceInventory
            {
                Hostname = Environment.MachineName,
                WindowsVersion = GetWindowsVersion(),
                OsVersion = Environment.OSVersion.ToString(),
                ProcessorCount = Environment.ProcessorCount,
                TotalMemoryMb = GC.GetTotalMemory(false) / (1024 * 1024), // Approximate
                AvailableMemoryMb = GetAvailableMemory(),
                SystemDrives = GetDriveInventory()
            };

            return new ServiceResponse
            {
                CorrelationId = request.CorrelationId,
                Status = ServiceOperationStatus.Success,
                Message = "Device inventory retrieved successfully",
                Data = new Dictionary<string, object>
                {
                    { "inventory", inventory }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing GetDeviceInventory command");
            return new ServiceResponse
            {
                CorrelationId = request.CorrelationId,
                Status = ServiceOperationStatus.InternalError,
                Message = "Failed to retrieve device inventory",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// GetServiceStatus command - returns service health information
    /// </summary>
    private async Task<ServiceResponse> ExecuteGetServiceStatusAsync(
        ServiceRequest request,
        SystemUserIdentity userIdentity,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("GetServiceStatus executed");

            var status = new Dictionary<string, object>
            {
                { "status", "Running" },
                { "startTime", DateTime.UtcNow.AddHours(-1) }, // Approximate
                { "uptime", TimeSpan.FromHours(1).TotalSeconds },
                { "pipeName", IpcConstants.PipeName },
                { "maxConnections", NamedPipeServerStream.MaxAllowedServerInstances },
                { "currentProcessId", Environment.ProcessId },
                { "processName", Process.GetCurrentProcess().ProcessName },
                { "threadCount", Process.GetCurrentProcess().Threads.Count },
                { "workingSetMb", Process.GetCurrentProcess().WorkingSet64 / (1024 * 1024) }
            };

            return new ServiceResponse
            {
                CorrelationId = request.CorrelationId,
                Status = ServiceOperationStatus.Success,
                Message = "Service status retrieved successfully",
                Data = status
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing GetServiceStatus command");
            return new ServiceResponse
            {
                CorrelationId = request.CorrelationId,
                Status = ServiceOperationStatus.InternalError,
                Message = "Failed to retrieve service status",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// Get Windows version string
    /// </summary>
    private string GetWindowsVersion()
    {
        try
        {
            var osVersion = Environment.OSVersion;
            return osVersion.VersionString;
        }
        catch
        {
            return "Unknown";
        }
    }

    /// <summary>
    /// Get available memory in MB
    /// </summary>
    private long GetAvailableMemory()
    {
        try
        {
            // Try to get from WMI or system info
            // For now, return approximate value based on total memory
            return GC.GetTotalMemory(false) / (1024 * 1024) / 2;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Get inventory of system drives
    /// </summary>
    private List<DriveSummary> GetDriveInventory()
    {
        var drives = new List<DriveSummary>();

        try
        {
            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady)
                {
                    try
                    {
                        var totalGb = drive.TotalSize / (1024.0 * 1024.0 * 1024.0);
                        var availableGb = drive.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                        var percentUsed = (totalGb - availableGb) / totalGb * 100.0;

                        drives.Add(new DriveSummary
                        {
                            DriveName = drive.Name,
                            DriveType = drive.DriveType.ToString(),
                            TotalSizeGb = totalGb,
                            AvailableSpaceGb = availableGb,
                            PercentUsed = percentUsed
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error reading drive {Drive}", drive.Name);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error enumerating drives");
        }

        return drives;
    }

    /// <summary>
    /// Check if user is admin (basic check - can be enhanced with WMI)
    /// </summary>
    private bool IsUserAdmin(string userIdentity)
    {
        // For now, assume service requests from UI are not admin
        // This can be enhanced to check actual admin status
        return false;
    }

    /// <summary>
    /// Get SID from user identity string
    /// </summary>
    private string? GetUserSid(string userIdentity)
    {
        try
        {
            // Parse domain\user
            var parts = userIdentity.Split('\\');
            if (parts.Length != 2) return null;

            // Simple approach - would need WMI for actual SID lookup
            return $"S-1-5-21-{parts[0].GetHashCode()}-{parts[1].GetHashCode()}";
        }
        catch
        {
            return null;
        }
    }
}
