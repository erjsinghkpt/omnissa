using SharedContracts;
using System.Text.Json;

namespace MyAgentUI;

/// <summary>
/// Console UI for the EUC Agent - provides menu-driven interface for user interaction
/// </summary>
public class AgentUI
{
    private readonly PipeClient _client;
    private bool _running = true;

    public AgentUI(PipeClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Run the interactive UI
    /// </summary>
    public async Task RunAsync()
    {
        Console.Clear();
        DisplayHeader();

        try
        {
            // Connect to service
            if (!await TryConnectAsync())
            {
                return;
            }

            // Main command loop
            while (_running)
            {
                DisplayMenu();
                var choice = Console.ReadLine()?.Trim().ToUpper() ?? "";

                switch (choice)
                {
                    case "1":
                        await ExecuteWhoAmI();
                        break;
                    case "2":
                        await ExecuteGetDeviceInventory();
                        break;
                    case "3":
                        await ExecuteGetServiceStatus();
                        break;
                    case "4":
                        await ReconnectService();
                        break;
                    case "5":
                        _running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                        break;
                }

                if (_running && choice != "4" && choice != "5")
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Unexpected error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nDisconnecting from service...");
            _client.Disconnect();
            Console.WriteLine("Goodbye!");
        }
    }

    /// <summary>
    /// Try to connect to the service with reconnection logic
    /// </summary>
    private async Task<bool> TryConnectAsync()
    {
        try
        {
            Console.WriteLine("\nConnecting to EUC Agent Service...");
            await _client.ConnectAsync();
            return true;
        }
        catch
        {
            Console.WriteLine("\n✗ Failed to connect to EUC Agent Service");
            Console.WriteLine("The service may not be running. Please ensure the service is started:");
            Console.WriteLine("  - Run 'Services.msc' and look for 'EUC Agent'");
            Console.WriteLine("  - Or run 'net start MyAgentService' in an elevated command prompt");
            Console.WriteLine("\nExiting...");
            return false;
        }
    }

    /// <summary>
    /// Execute WhoAmI command
    /// </summary>
    private async Task ExecuteWhoAmI()
    {
        try
        {
            Console.WriteLine("\n[WhoAmI] Retrieving user identity information...");

            var request = new ServiceRequest
            {
                CommandType = ServiceCommandType.WhoAmI,
                TimeoutMs = 10000
            };

            var response = await SendCommandWithRetryAsync(request);
            DisplayResponse(response);

            if (response.Status == ServiceOperationStatus.Success && response.Data != null)
            {
                var userData = response.Data;
                if (userData.TryGetValue("requestingUser", out var user))
                {
                    Console.WriteLine($"\nYour Identity:");
                    DisplayJsonObject(user);
                }
                if (userData.TryGetValue("serviceRunsAs", out var service))
                {
                    Console.WriteLine($"\nService Runs As:");
                    DisplayJsonObject(service);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Command failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Execute GetDeviceInventory command
    /// </summary>
    private async Task ExecuteGetDeviceInventory()
    {
        try
        {
            Console.WriteLine("\n[Device Inventory] Retrieving hardware information...");

            var request = new ServiceRequest
            {
                CommandType = ServiceCommandType.GetDeviceInventory,
                TimeoutMs = 15000
            };

            var response = await SendCommandWithRetryAsync(request);
            DisplayResponse(response);

            if (response.Status == ServiceOperationStatus.Success && response.Data != null)
            {
                if (response.Data.TryGetValue("inventory", out var inventory))
                {
                    Console.WriteLine("\nDevice Information:");
                    DisplayJsonObject(inventory);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Command failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Execute GetServiceStatus command
    /// </summary>
    private async Task ExecuteGetServiceStatus()
    {
        try
        {
            Console.WriteLine("\n[Service Status] Retrieving service information...");

            var request = new ServiceRequest
            {
                CommandType = ServiceCommandType.GetServiceStatus,
                TimeoutMs = 10000
            };

            var response = await SendCommandWithRetryAsync(request);
            DisplayResponse(response);

            if (response.Status == ServiceOperationStatus.Success && response.Data != null)
            {
                Console.WriteLine("\nService Status:");
                foreach (var kvp in response.Data)
                {
                    Console.WriteLine($"  {kvp.Key}: {FormatValue(kvp.Value)}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Command failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Reconnect to the service
    /// </summary>
    private async Task ReconnectService()
    {
        Console.WriteLine("\n[Reconnect] Attempting to reconnect to service...");
        if (await _client.TryReconnectAsync())
        {
            Console.WriteLine("✓ Reconnected successfully");
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("✗ Reconnection failed. Service may not be available.");
        }
    }

    /// <summary>
    /// Send a command with automatic reconnection on failure
    /// </summary>
    private async Task<ServiceResponse> SendCommandWithRetryAsync(ServiceRequest request)
    {
        try
        {
            if (!_client.IsConnected)
            {
                if (!await _client.TryReconnectAsync())
                {
                    throw new InvalidOperationException("Not connected to service");
                }
            }

            return await _client.SendRequestAsync(request);
        }
        catch
        {
            // Try reconnect and retry once
            if (await _client.TryReconnectAsync())
            {
                return await _client.SendRequestAsync(request);
            }
            throw;
        }
    }

    /// <summary>
    /// Display the main menu
    /// </summary>
    private void DisplayMenu()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("EUC AGENT - Main Menu");
        Console.WriteLine(new string('=', 60));
        Console.WriteLine($"Status: {(_client.IsConnected ? "✓ Connected" : "✗ Disconnected")}");
        Console.WriteLine("\n  1. WhoAmI          - Display current user identity");
        Console.WriteLine("  2. Device Info     - Display device hardware information");
        Console.WriteLine("  3. Service Status  - Display service status");
        Console.WriteLine("  4. Reconnect       - Reconnect to service");
        Console.WriteLine("  5. Exit            - Exit the application");
        Console.WriteLine(new string('=', 60));
        Console.Write("Select option (1-5): ");
    }

    /// <summary>
    /// Display header
    /// </summary>
    private void DisplayHeader()
    {
        Console.WriteLine(new string('=', 60));
        Console.WriteLine("EUC AGENT - Windows End User Computing Agent");
        Console.WriteLine(new string('=', 60));
        Console.WriteLine("Secure IPC Communication via Named Pipes");
        Console.WriteLine("Requires .NET 10.0 Runtime");
    }

    /// <summary>
    /// Display a service response
    /// </summary>
    private void DisplayResponse(ServiceResponse response)
    {
        if (response.Status == ServiceOperationStatus.Success)
        {
            Console.WriteLine($"✓ {response.Message}");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ [{response.Status}] {response.Message}");
            if (!string.IsNullOrEmpty(response.Error))
            {
                Console.WriteLine($"   Error: {response.Error}");
            }
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Display a JSON object in a formatted way
    /// </summary>
    private void DisplayJsonObject(object? obj)
    {
        if (obj == null)
        {
            Console.WriteLine("  (null)");
            return;
        }

        if (obj is JsonElement element)
        {
            DisplayJsonElement(element, 1);
        }
        else if (obj is Dictionary<string, object> dict)
        {
            foreach (var kvp in dict)
            {
                Console.WriteLine($"  {kvp.Key}: {FormatValue(kvp.Value)}");
            }
        }
        else
        {
            Console.WriteLine($"  {obj}");
        }
    }

    /// <summary>
    /// Display a JsonElement
    /// </summary>
    private void DisplayJsonElement(JsonElement element, int indentLevel = 0)
    {
        var indent = new string(' ', indentLevel * 2);

        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    Console.Write($"{indent}{property.Name}: ");
                    DisplayJsonElement(property.Value, indentLevel);
                }
                break;

            case JsonValueKind.Array:
                Console.WriteLine("[");
                var count = 0;
                foreach (var item in element.EnumerateArray())
                {
                    Console.Write($"{indent}  [{count}]: ");
                    DisplayJsonElement(item, indentLevel + 1);
                    count++;
                }
                Console.WriteLine($"{indent}]");
                break;

            case JsonValueKind.String:
                Console.WriteLine(element.GetString());
                break;

            case JsonValueKind.Number:
                Console.WriteLine(element.GetDouble());
                break;

            case JsonValueKind.True:
            case JsonValueKind.False:
                Console.WriteLine(element.GetBoolean());
                break;

            case JsonValueKind.Null:
                Console.WriteLine("null");
                break;

            default:
                Console.WriteLine(element.ToString());
                break;
        }
    }

    /// <summary>
    /// Format a value for display
    /// </summary>
    private string FormatValue(object? value)
    {
        return value switch
        {
            null => "(null)",
            bool b => b ? "Yes" : "No",
            double d => d.ToString("F2"),
            long l => l.ToString("N0"),
            int i => i.ToString("N0"),
            List<object> list => $"[{list.Count} items]",
            _ => value.ToString() ?? "(unknown)"
        };
    }
}
