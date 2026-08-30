using System.Text.Json;
using System.Text.Json.Serialization;

namespace SharedContracts;

/// <summary>
/// Constants for IPC communication
/// </summary>
public static class IpcConstants
{
    /// <summary>
    /// Named pipe name for service communication
    /// </summary>
    public const string PipeName = "EucAgentPipe";

    /// <summary>
    /// Default server name (localhost)
    /// </summary>
    public const string PipeServer = ".";

    /// <summary>
    /// Maximum message size in bytes
    /// </summary>
    public const int MaxMessageSize = 1024 * 1024; // 1 MB

    /// <summary>
    /// Default request timeout in milliseconds
    /// </summary>
    public const int DefaultTimeoutMs = 30000;
}

/// <summary>
/// JSON serialization utilities for IPC protocol
/// </summary>
public static class IpcSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    /// <summary>
    /// Serialize request to JSON string
    /// </summary>
    public static string SerializeRequest(ServiceRequest request)
    {
        return JsonSerializer.Serialize(request, Options);
    }

    /// <summary>
    /// Deserialize JSON string to request
    /// </summary>
    public static ServiceRequest? DeserializeRequest(string json)
    {
        return JsonSerializer.Deserialize<ServiceRequest>(json, Options);
    }

    /// <summary>
    /// Serialize response to JSON string
    /// </summary>
    public static string SerializeResponse(ServiceResponse response)
    {
        return JsonSerializer.Serialize(response, Options);
    }

    /// <summary>
    /// Deserialize JSON string to response
    /// </summary>
    public static ServiceResponse? DeserializeResponse(string json)
    {
        return JsonSerializer.Deserialize<ServiceResponse>(json, Options);
    }
}
