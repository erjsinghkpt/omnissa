using SharedContracts;
using System.IO.Pipes;
using System.Text;

namespace MyAgentUI;

/// <summary>
/// Client for communicating with the EUC Agent Service over Named Pipes
/// Handles request/response protocol with async support and reconnection logic
/// </summary>
public class PipeClient : IDisposable
{
    private NamedPipeClientStream? _pipeClient;
    private bool _disposed;
    private readonly object _lockObject = new object();
    private bool _connected;

    /// <summary>
    /// Connects to the service Named Pipe
    /// </summary>
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        lock (_lockObject)
        {
            if (_connected && _pipeClient != null)
            {
                return; // Already connected
            }

            _pipeClient = new NamedPipeClientStream(
                IpcConstants.PipeServer,
                IpcConstants.PipeName,
                PipeDirection.InOut,
                PipeOptions.Asynchronous);
        }

        try
        {
            await _pipeClient.ConnectAsync(IpcConstants.DefaultTimeoutMs, cancellationToken);
            
            // Set the pipe to Message transmission mode
            _pipeClient.ReadMode = PipeTransmissionMode.Message;
            
            _connected = true;
            Console.WriteLine("✓ Connected to EUC Agent Service");
        }
        catch (TimeoutException)
        {
            Console.WriteLine("✗ Connection timeout: Service may not be running");
            Disconnect();
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Connection failed: {ex.Message}");
            Disconnect();
            throw;
        }
    }

    /// <summary>
    /// Sends a request to the service and waits for response
    /// </summary>
    public async Task<ServiceResponse> SendRequestAsync(
        ServiceRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_pipeClient == null || !_connected)
        {
            throw new InvalidOperationException("Not connected to service. Call ConnectAsync first.");
        }

        try
        {
            // Serialize request
            Console.WriteLine($"[Client] Serializing request {request.CorrelationId}");
            var requestJson = IpcSerializer.SerializeRequest(request);
            var requestBytes = Encoding.UTF8.GetBytes(requestJson);
            Console.WriteLine($"[Client] Request JSON: {requestJson.Substring(0, Math.Min(200, requestJson.Length))}");

            // Validate size
            if (requestBytes.Length > IpcConstants.MaxMessageSize)
            {
                throw new InvalidOperationException(
                    $"Request size exceeds maximum allowed ({requestBytes.Length} > {IpcConstants.MaxMessageSize})");
            }

            // Send request
            Console.WriteLine($"[Client] Sending {requestBytes.Length} bytes to service");
            await _pipeClient.WriteAsync(requestBytes, 0, requestBytes.Length, cancellationToken);
            Console.WriteLine($"[Client] Write completed, flushing");
            await _pipeClient.FlushAsync(cancellationToken);
            Console.WriteLine($"[Client] Flush completed");

            // Read response
            Console.WriteLine($"[Client] Reading response");
            var responseJson = await ReadMessageAsync(cancellationToken);
            Console.WriteLine($"[Client] Response received: {responseJson.Substring(0, Math.Min(200, responseJson.Length))}");
            
            // Deserialize response
            var response = IpcSerializer.DeserializeResponse(responseJson);
            if (response == null)
            {
                return new ServiceResponse
                {
                    CorrelationId = request.CorrelationId,
                    Status = ServiceOperationStatus.InternalError,
                    Message = "Failed to deserialize response",
                    Error = "Invalid JSON response from service"
                };
            }

            return response;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"✗ Request cancelled");
            Disconnect();
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Request failed: {ex.Message}");
            Disconnect();
            throw;
        }
    }

    /// <summary>
    /// Tries to reconnect to the service
    /// </summary>
    public async Task<bool> TryReconnectAsync(int maxRetries = 3, CancellationToken cancellationToken = default)
    {
        Disconnect();

        for (int i = 0; i < maxRetries; i++)
        {
            try
            {
                Console.WriteLine($"Reconnecting... (attempt {i + 1}/{maxRetries})");
                await ConnectAsync(cancellationToken);
                return true;
            }
            catch
            {
                if (i < maxRetries - 1)
                {
                    await Task.Delay(1000, cancellationToken); // Wait before retry
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Disconnect from the service
    /// </summary>
    public void Disconnect()
    {
        lock (_lockObject)
        {
            try
            {
                _pipeClient?.Dispose();
                _pipeClient = null;
                _connected = false;
            }
            catch { }
        }
    }

    /// <summary>
    /// Check if currently connected
    /// </summary>
    public bool IsConnected => _connected && _pipeClient != null;

    /// <summary>
    /// Read a message from the Named Pipe (message mode)
    /// </summary>
    private async Task<string> ReadMessageAsync(CancellationToken cancellationToken)
    {
        if (_pipeClient == null)
            throw new InvalidOperationException("Pipe client is not initialized");

        try
        {
            Console.WriteLine("[Client] Starting to read response");
            using var ms = new MemoryStream();
            byte[] buffer = new byte[4096];
            int bytesRead;
            int totalRead = 0;

            do
            {
                Console.WriteLine("[Client] Calling ReadAsync");
                bytesRead = await _pipeClient.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                Console.WriteLine($"[Client] Read {bytesRead} bytes, IsMessageComplete={_pipeClient.IsMessageComplete}");
                
                if (bytesRead > 0)
                {
                    ms.Write(buffer, 0, bytesRead);
                    totalRead += bytesRead;
                }

                if (!_pipeClient.IsMessageComplete)
                {
                    Console.WriteLine("[Client] Message not complete, continuing read");
                    continue;
                }

                Console.WriteLine($"[Client] Message complete, total bytes: {totalRead}");
                break;
            } while (bytesRead > 0);

            var result = Encoding.UTF8.GetString(ms.ToArray());
            Console.WriteLine($"[Client] Decoded response: {result.Substring(0, Math.Min(200, result.Length))}");
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Client] Error reading response: {ex.Message}");
            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        try
        {
            Disconnect();
        }
        catch { }

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
