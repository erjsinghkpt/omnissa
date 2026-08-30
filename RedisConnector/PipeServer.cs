using Microsoft.Extensions.Logging;
using SharedContracts;
using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Text.Json;

namespace MyAgentService;

/// <summary>
/// Manages Named Pipe server for IPC communication with UI clients
/// Enforces security through ACLs and user authorization
/// </summary>
public class PipeServer : IDisposable
{
    private readonly ILogger _logger;
    private NamedPipeServerStream? _pipeServer;
    private bool _disposed;

    public PipeServer(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Initialize the Named Pipe server with security ACLs
    /// </summary>
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        try
        {
            // Create pipe with appropriate security settings
            var pipeSecurity = new PipeSecurity();

            // Add SYSTEM (running service) - full control
            var systemSid = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
            pipeSecurity.AddAccessRule(new PipeAccessRule(
                systemSid,
                PipeAccessRights.FullControl,
                AccessControlType.Allow));

            // Add Authenticated Users - read/write for IPC
            var authenticatedUsersSid = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
            pipeSecurity.AddAccessRule(new PipeAccessRule(
                authenticatedUsersSid,
                PipeAccessRights.ReadWrite,
                AccessControlType.Allow));

            // Create the server stream
            _pipeServer = new NamedPipeServerStream(
                IpcConstants.PipeName,
                PipeDirection.InOut,
                NamedPipeServerStream.MaxAllowedServerInstances,
                PipeTransmissionMode.Message,
                PipeOptions.Asynchronous,
                1024,
                1024);

            // Apply the security settings
            _pipeServer.SetAccessControl(pipeSecurity);

            _logger.LogInformation("Named Pipe server initialized with security ACLs");
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize Named Pipe server");
            throw;
        }
    }

    /// <summary>
    /// Main loop that listens for client connections and processes requests
    /// </summary>
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                // Use the pipe created in InitializeAsync
                if (_pipeServer == null)
                {
                    _logger.LogError("Pipe server was not initialized");
                    break;
                }

                try
                {
                    _logger.LogInformation("Waiting for client connection on pipe");
                    
                    // Wait for a client to connect to this pipe
                    await _pipeServer.WaitForConnectionAsync(cancellationToken);
                    _logger.LogInformation("Client connected to Named Pipe");

                    // Get the connected pipe before creating new one
                    var connectedPipe = _pipeServer;

                    // Create a new pipe server instance for the next client
                    _pipeServer = new NamedPipeServerStream(
                        IpcConstants.PipeName,
                        PipeDirection.InOut,
                        NamedPipeServerStream.MaxAllowedServerInstances,
                        PipeTransmissionMode.Message,
                        PipeOptions.Asynchronous,
                        1024,
                        1024);

                    // Apply security settings to the new pipe
                    var pipeSecurity = new PipeSecurity();
                    var systemSid = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
                    pipeSecurity.AddAccessRule(new PipeAccessRule(
                        systemSid,
                        PipeAccessRights.FullControl,
                        AccessControlType.Allow));
                    
                    var authenticatedUsersSid = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
                    pipeSecurity.AddAccessRule(new PipeAccessRule(
                        authenticatedUsersSid,
                        PipeAccessRights.ReadWrite,
                        AccessControlType.Allow));
                    
                    _pipeServer.SetAccessControl(pipeSecurity);
                    _logger.LogInformation("New pipe created with security ACLs for next client");

                    // Handle the connected client
                    await HandleClientAsync(connectedPipe, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Pipe server operation cancelled");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error accepting client connection");
                }
            }
        }
        finally
        {
            _logger.LogInformation("Named Pipe server shutting down");
        }
    }

    /// <summary>
    /// Handles communication with a single connected client
    /// </summary>
    private async Task HandleClientAsync(NamedPipeServerStream pipeStream, CancellationToken cancellationToken)
    {
        try
        {
            // Get client identity for authorization
            var clientIdentity = pipeStream.GetImpersonationUserName();
            _logger.LogInformation("[HandleClient] Client connected: {ClientIdentity}", clientIdentity);

            // Read request from client
            _logger.LogInformation("[HandleClient] Reading request from client");
            var requestJson = await ReadMessageAsync(pipeStream, cancellationToken);
            if (string.IsNullOrEmpty(requestJson))
            {
                _logger.LogWarning("[HandleClient] Empty request received from client");
                pipeStream.Close();
                return;
            }

            _logger.LogInformation("[HandleClient] Received request JSON: {RequestJson}", requestJson);

            // Deserialize request
            var request = IpcSerializer.DeserializeRequest(requestJson);
            if (request == null)
            {
                _logger.LogWarning("[HandleClient] Failed to deserialize request");
                var errorResponse = new ServiceResponse
                {
                    Status = ServiceOperationStatus.InvalidRequest,
                    Message = "Failed to deserialize request",
                    Error = "Invalid JSON format"
                };
                await WriteMessageAsync(pipeStream, IpcSerializer.SerializeResponse(errorResponse), cancellationToken);
                pipeStream.Close();
                return;
            }

            _logger.LogInformation("[HandleClient] Request {CorrelationId}: {CommandType}", request.CorrelationId, request.CommandType);

            // Validate and authorize the request
            var userIdentity = new SystemUserIdentity(clientIdentity);
            if (!AuthorizeRequest(request, userIdentity))
            {
                _logger.LogWarning("[HandleClient] Unauthorized request from {ClientIdentity}", clientIdentity);
                var unauthorizedResponse = new ServiceResponse
                {
                    CorrelationId = request.CorrelationId,
                    Status = ServiceOperationStatus.Unauthorized,
                    Message = "User is not authorized to execute this command",
                    Error = $"Unauthorized access by {clientIdentity}"
                };
                await WriteMessageAsync(pipeStream, IpcSerializer.SerializeResponse(unauthorizedResponse), cancellationToken);
                pipeStream.Close();
                return;
            }

            // Process the request
            _logger.LogInformation("[HandleClient] Processing request {CorrelationId}", request.CorrelationId);
            var response = await ProcessRequestAsync(request, userIdentity, cancellationToken);
            
            // Send response back to client
            _logger.LogInformation("[HandleClient] Sending response for {CorrelationId}: {Status}", response.CorrelationId, response.Status);
            await WriteMessageAsync(pipeStream, IpcSerializer.SerializeResponse(response), cancellationToken);
            _logger.LogInformation("[HandleClient] Response {CorrelationId} sent successfully", response.CorrelationId);
            
            // Gracefully close the pipe
            _logger.LogInformation("[HandleClient] Closing pipe");
            pipeStream.Close();
            _logger.LogInformation("[HandleClient] Pipe closed");
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("[HandleClient] Client handling cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[HandleClient] Error handling client request");
        }
        finally
        {
            try
            {
                _logger.LogInformation("[HandleClient] Cleanup: disposing pipe");
                pipeStream?.Close();
                pipeStream?.Dispose();
                _logger.LogInformation("[HandleClient] Pipe disposed");
            }
            catch { }
        }
    }

    /// <summary>
    /// Validates whether the user is authorized to execute the requested command
    /// </summary>
    private bool AuthorizeRequest(ServiceRequest request, SystemUserIdentity userIdentity)
    {
        // All authenticated users can access read-only commands
        switch (request.CommandType)
        {
            case ServiceCommandType.WhoAmI:
            case ServiceCommandType.GetDeviceInventory:
            case ServiceCommandType.GetServiceStatus:
                return true; // Read-only commands - allow all authenticated users
            default:
                _logger.LogWarning("Unknown command: {CommandType}", request.CommandType);
                return false;
        }
    }

    /// <summary>
    /// Process the service request and generate response
    /// </summary>
    private async Task<ServiceResponse> ProcessRequestAsync(
        ServiceRequest request,
        SystemUserIdentity userIdentity,
        CancellationToken cancellationToken)
    {
        try
        {
            // Create a handler for the command
            var handler = new ServiceCommandHandler(_logger);
            
            // Use the request timeout for the operation
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(Math.Max(request.TimeoutMs, 1000));

            try
            {
                var result = await handler.ExecuteCommandAsync(request, userIdentity, cts.Token);
                return result;
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Command {CorrelationId} timed out", request.CorrelationId);
                return new ServiceResponse
                {
                    CorrelationId = request.CorrelationId,
                    Status = ServiceOperationStatus.Timeout,
                    Message = "Command execution timed out",
                    Error = $"Operation exceeded {request.TimeoutMs}ms timeout"
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing command {CorrelationId}", request.CorrelationId);
            return new ServiceResponse
            {
                CorrelationId = request.CorrelationId,
                Status = ServiceOperationStatus.InternalError,
                Message = "Internal service error",
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// Read a message from the Named Pipe (message mode)
    /// </summary>
    private async Task<string> ReadMessageAsync(PipeStream pipe, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("[ReadMessage] Starting message read from pipe");
            using var ms = new MemoryStream();
            byte[] buffer = new byte[4096];
            int bytesRead;
            int totalRead = 0;

            do
            {
                bytesRead = await pipe.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                _logger.LogInformation("[ReadMessage] Read {BytesRead} bytes, IsMessageComplete={IsComplete}", bytesRead, pipe.IsMessageComplete);
                
                if (bytesRead > 0)
                {
                    ms.Write(buffer, 0, bytesRead);
                    totalRead += bytesRead;
                }

                // Check if message is complete
                if (!pipe.IsMessageComplete)
                {
                    _logger.LogInformation("[ReadMessage] Message incomplete, continuing read");
                    continue;
                }

                _logger.LogInformation("[ReadMessage] Message complete, total bytes read: {Total}", totalRead);
                break;
            } while (bytesRead > 0);

            var result = Encoding.UTF8.GetString(ms.ToArray());
            _logger.LogInformation("[ReadMessage] Decoded message (first 200 chars): {Message}", result.Substring(0, Math.Min(200, result.Length)));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ReadMessage] Error reading message from pipe");
            return string.Empty;
        }
    }

    /// <summary>
    /// Write a message to the Named Pipe (message mode)
    /// </summary>
    private async Task WriteMessageAsync(PipeStream pipe, string message, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("[WriteMessage] Starting message write, message (first 200 chars): {Message}", message.Substring(0, Math.Min(200, message.Length)));
            
            byte[] buffer = Encoding.UTF8.GetBytes(message);
            _logger.LogInformation("[WriteMessage] Encoded to {ByteCount} bytes", buffer.Length);
            
            if (buffer.Length > IpcConstants.MaxMessageSize)
            {
                _logger.LogError("[WriteMessage] Message size {Size} exceeds maximum {Max}", buffer.Length, IpcConstants.MaxMessageSize);
                return;
            }

            _logger.LogInformation("[WriteMessage] Calling pipe.WriteAsync");
            await pipe.WriteAsync(buffer, 0, buffer.Length, cancellationToken);
            _logger.LogInformation("[WriteMessage] WriteAsync completed");
            
            _logger.LogInformation("[WriteMessage] Calling pipe.FlushAsync");
            await pipe.FlushAsync(cancellationToken);
            _logger.LogInformation("[WriteMessage] FlushAsync completed, message sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[WriteMessage] Error writing message to pipe");
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        try
        {
            _pipeServer?.Dispose();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disposing pipe server");
        }

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Represents the identity of a user connecting to the service
/// </summary>
public class SystemUserIdentity
{
    public string UserName { get; }
    public string FullIdentity { get; }

    public SystemUserIdentity(string impersonationUserName)
    {
        FullIdentity = impersonationUserName;
        
        // Parse domain\user format
        var parts = impersonationUserName.Split('\\');
        UserName = parts.Length > 1 ? parts[1] : impersonationUserName;
    }
}
