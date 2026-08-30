using System.Text.Json.Serialization;

namespace SharedContracts;

/// <summary>
/// Enumeration of supported service commands
/// </summary>
public enum ServiceCommandType
{
    Undefined = 0,
    WhoAmI = 1,
    GetDeviceInventory = 2,
    GetServiceStatus = 3
}

/// <summary>
/// Represents the status of a service operation
/// </summary>
public enum ServiceOperationStatus
{
    Success = 0,
    Unauthorized = 1,
    CommandNotFound = 2,
    InternalError = 3,
    InvalidRequest = 4,
    Timeout = 5
}

/// <summary>
/// Typed JSON request sent from UI to Service over Named Pipe
/// </summary>
public class ServiceRequest
{
    /// <summary>
    /// Unique correlation ID for tracing request/response pairs
    /// </summary>
    [JsonPropertyName("correlationId")]
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// The command type to execute
    /// </summary>
    [JsonPropertyName("commandType")]
    public ServiceCommandType CommandType { get; set; }

    /// <summary>
    /// Optional command parameters as JSON
    /// </summary>
    [JsonPropertyName("parameters")]
    public Dictionary<string, object>? Parameters { get; set; }

    /// <summary>
    /// Timeout in milliseconds for operation
    /// </summary>
    [JsonPropertyName("timeoutMs")]
    public int TimeoutMs { get; set; } = 30000;

    /// <summary>
    /// Timestamp when request was created
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}

/// <summary>
/// Typed JSON response returned from Service to UI over Named Pipe
/// </summary>
public class ServiceResponse
{
    /// <summary>
    /// Correlation ID matching the request
    /// </summary>
    [JsonPropertyName("correlationId")]
    public string CorrelationId { get; set; } = string.Empty;

    /// <summary>
    /// Status of the operation
    /// </summary>
    [JsonPropertyName("status")]
    public ServiceOperationStatus Status { get; set; }

    /// <summary>
    /// Human-readable status message
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Command result data as JSON
    /// </summary>
    [JsonPropertyName("data")]
    public Dictionary<string, object>? Data { get; set; }

    /// <summary>
    /// Error details if operation failed
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; set; }

    /// <summary>
    /// Timestamp when response was created
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}

/// <summary>
/// Device inventory information
/// </summary>
public class DeviceInventory
{
    [JsonPropertyName("hostname")]
    public string Hostname { get; set; } = Environment.MachineName;

    [JsonPropertyName("windowsVersion")]
    public string WindowsVersion { get; set; } = string.Empty;

    [JsonPropertyName("osVersion")]
    public string OsVersion { get; set; } = Environment.OSVersion.ToString();

    [JsonPropertyName("processorCount")]
    public int ProcessorCount { get; set; } = Environment.ProcessorCount;

    [JsonPropertyName("totalMemoryMb")]
    public long TotalMemoryMb { get; set; }

    [JsonPropertyName("availableMemoryMb")]
    public long AvailableMemoryMb { get; set; }

    [JsonPropertyName("systemDrives")]
    public List<DriveSummary> SystemDrives { get; set; } = new();
}

/// <summary>
/// Drive summary information
/// </summary>
public class DriveSummary
{
    [JsonPropertyName("driveName")]
    public string DriveName { get; set; } = string.Empty;

    [JsonPropertyName("driveType")]
    public string DriveType { get; set; } = string.Empty;

    [JsonPropertyName("totalSizeGb")]
    public double TotalSizeGb { get; set; }

    [JsonPropertyName("availableSpaceGb")]
    public double AvailableSpaceGb { get; set; }

    [JsonPropertyName("percentUsed")]
    public double PercentUsed { get; set; }
}

/// <summary>
/// User identity information
/// </summary>
public class UserIdentity
{
    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;

    [JsonPropertyName("domain")]
    public string Domain { get; set; } = string.Empty;

    [JsonPropertyName("isAdmin")]
    public bool IsAdmin { get; set; }

    [JsonPropertyName("sid")]
    public string Sid { get; set; } = string.Empty;
}
