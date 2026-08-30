# EUC Agent - Windows End User Computing Service

A production-ready Windows End User Computing (EUC) agent implemented in C#/.NET with a secure architecture that separates privileged service operations from user-facing UI through secure IPC communication.

## Architecture Overview

The solution consists of three core components:

### 1. **MyAgentService** (Privileged Service)
- Runs as `NT AUTHORITY\SYSTEM` in Session 0
- Hosts a Named Pipe server for secure IPC
- Executes privileged machine operations
- Enforces user authorization before executing commands
- Implements graceful shutdown and reconnection handling
- Logs all operations to Windows Event Log

### 2. **MyAgentUI** (User Application)
- Runs in user session with normal privileges
- Connects to service via Named Pipes
- Provides interactive menu-driven interface
- Handles reconnection and timeout logic
- Never requires elevated privileges

### 3. **SharedContracts** (Shared Library)
- Defines IPC protocol (request/response types)
- Provides JSON serialization utilities
- Contains service command definitions
- Implements ACL constants for security

## Security Architecture

### Named Pipe Security
- **Pipe Name**: `EucAgentPipe`
- **ACL Configuration**:
  - `NT AUTHORITY\SYSTEM`: Full Control (pipe owner/service)
  - `Authenticated Users`: Read/Write (for IPC communication)
  - Anonymous access: Denied
  - Guest access: Denied

### Authorization Model
- Caller identity is captured during pipe connection
- User identity validated before executing privileged commands
- Read-only commands allowed for all authenticated users
- Admin-level operations require admin verification (extensible)
- All authorization decisions logged to Event Log

### Input Validation
- Request size limited to 1 MB
- JSON schema validation on deserialization
- Correlation IDs prevent replay attacks
- Timeout enforcement prevents hanging operations

## Implementation Features

### IPC Protocol
- **Message Mode**: Full message framing
- **JSON Format**: Type-safe, extensible protocol
- **Correlation IDs**: Trace request/response pairs
- **Timeout Handling**: Configurable per-request timeouts
- **Error Reporting**: Detailed error messages with status codes

### Service Commands

#### `WhoAmI`
Returns current user identity and service principal information:
- Username and domain
- Windows SID
- Admin status
- Service account (SYSTEM)

#### `GetDeviceInventory`
Returns comprehensive hardware and OS information:
- Hostname
- Windows version and OS version
- CPU count and core count
- Total/available memory
- Drive inventory (size, free space, usage percentage)

#### `GetServiceStatus`
Returns service health and operational information:
- Service status and uptime
- Process ID and thread count
- Memory usage
- Named Pipe configuration

### Reliability Features
- **Automatic Reconnection**: UI automatically reconnects on connection loss
- **Graceful Shutdown**: Service shuts down cleanly with timeout handling
- **Timeout Management**: Operations timeout after configurable duration
- **Error Recovery**: Detailed error reporting with actionable messages
- **Event Logging**: All significant events logged to Windows Event Log

## EUC Learning and Future Roadmap

This project is also a practical learning path into End-User Computing. It demonstrates the endpoint side of a larger EUC system: a privileged Windows agent, a user-session client, secure local IPC, identity-aware authorization, inventory collection, health reporting, and operational logging.

The recommended progression is:

1. EUC, UEM, MDM, MAM, VDI, and DaaS fundamentals
2. Windows services, Session 0, named pipes, ACLs, and endpoint inventory
3. Identity, SSO, MFA, conditional access, and Zero Trust authorization
4. Agent check-ins, desired versus actual state, retries, acknowledgements, and idempotency
5. Cloud control planes, queues, workers, telemetry, and fleet observability
6. Workspace ONE UEM, Horizon, Unified Access Gateway, and application delivery

The future roadmap for this repository includes protocol versioning, command audit records, heartbeat reporting, policy synchronization, offline-device handling, durable queues, secure cloud connectivity, compliance evaluation, signed updates, and staged rollout.

See [docs/EUC-LEARNING-ROADMAP.md](docs/EUC-LEARNING-ROADMAP.md) for the full learning path, project exercises, architecture mapping, and near-, medium-, and long-term engineering roadmap.

For a role-specific plan based on the Omnissa Staff/Engineering job description, see [docs/30-90-180-DAY-ROLE-ROADMAP.md](docs/30-90-180-DAY-ROLE-ROADMAP.md). It covers expected outcomes for the first 30 days, 3 months, and 6 months across product learning, C#/.NET delivery, distributed systems, scale, security, observability, and technical leadership.

For the core 80 percent of the role's technical and leadership knowledge, see [docs/STAFF-ENGINEER-80-PERCENT-LEARNING-GUIDE.md](docs/STAFF-ENGINEER-80-PERCENT-LEARNING-GUIDE.md). It includes C#/.NET, event-driven systems, data platforms, debugging, security, cloud architecture, testing, Staff Engineer behaviors, projects, and interview preparation.

The topic-by-topic study files are available in the [docs](docs) folder, from [C# and modern .NET](docs/01-csharp-modern-dotnet.md) through [interview preparation](docs/15-interview-preparation-checklist.md).

The expanded ten-page 101 lessons are indexed in [docs/101/README.md](docs/101/README.md).

For the recommended books, official documentation, and technical blogs, see [docs/READING-LIST-BOOKS-AND-BLOGS.md](docs/READING-LIST-BOOKS-AND-BLOGS.md).

## Requirements

### System Requirements
- **OS**: Windows 10 (Build 1909) or later, Windows 11, Windows Server 2019+
- **Architecture**: x64 recommended
- **.NET Runtime**: .NET 10.0 or later
- **Privileges**: Service installation requires Administrator

### Development Requirements
- **.NET 10.0 SDK** or later
- **Visual Studio Code** or **Visual Studio** 2022+
- **PowerShell** 5.0+ (for installation scripts)

## Build and Deployment

### Step 1: Build the Solution

```powershell
# Using the provided build script
.\Build-And-Publish.ps1 -Configuration Release

# Or using dotnet directly
dotnet publish -c Release -o publish
```

This creates three directories:
- `publish/Service/` - MyAgentService executable and dependencies
- `publish/UI/` - MyAgentUI executable and dependencies
- `deployment.json` - Deployment manifest

### Step 2: Install the Service

**Requires Administrator privileges**

```powershell
# Open PowerShell as Administrator, then:
.\Install-Service.ps1 -Action Install
```

This will:
1. Verify .NET 10.0+ runtime is installed
2. Register the service with Windows SCM
3. Configure it to run as LocalSystem
4. Set it to start automatically on boot
5. Configure auto-restart on failure

### Step 3: Start the Service

```powershell
# Start via installation script
.\Install-Service.ps1 -Action Start

# Or via Windows Service Manager
net start MyAgentService

# Or via Services.msc
# Find "EUC Agent Service" and click "Start"
```

### Step 4: Run the UI

Run as normal user (do NOT run as Administrator):

```cmd
.\publish\UI\MyAgentUI.exe
```

The UI will:
1. Connect to the running service
2. Display an interactive menu
3. Allow execution of service commands
4. Display formatted responses

## Service Management

### Check Service Status
```powershell
.\Install-Service.ps1 -Action Status
```

### Stop the Service
```powershell
.\Install-Service.ps1 -Action Stop
# Or: net stop MyAgentService
```

### View Service Logs
```powershell
# Open Event Viewer
eventvwr.msc

# Navigate to: Windows Logs > Application
# Filter by Source: "EucAgent"
```

### Uninstall the Service
```powershell
# Requires Administrator
.\Install-Service.ps1 -Action Uninstall
```

## Testing

### Verify Service is Running
```powershell
Get-Service MyAgentService | Select-Object Status, StartType
```

Expected output:
```
Status    StartType
Running   Automatic
```

### Verify Named Pipe is Available
```powershell
[System.IO.Pipes.NamedPipeClientStream]::new(".", "EucAgentPipe")
```

### Test UI Connection
```cmd
.\publish\UI\MyAgentUI.exe
```

Select option 1 (WhoAmI) to verify the connection works.

### View Detailed Logs
```powershell
Get-EventLog -LogName Application -Source EucAgent -Newest 20 | Format-Table -AutoSize
```

## Troubleshooting

### "Connection refused" or "Named Pipe not found"
**Cause**: Service is not running
```powershell
# Check status
Get-Service MyAgentService

# Start the service
Start-Service -Name MyAgentService

# Check logs for errors
Get-EventLog -LogName Application -Source EucAgent -Newest 5
```

### "Access Denied" or "Unauthorized"
**Cause**: User account does not have IPC permissions
- Verify you're using an authenticated Windows user account
- Check Named Pipe ACLs: `icacls "\\.\pipe\EucAgentPipe"`

### Service fails to start
**Causes and solutions**:
1. **.NET Runtime not installed**
   ```powershell
   # Install .NET 10.0 Runtime or SDK
   # Download from: https://dotnet.microsoft.com/download/dotnet
   ```

2. **Service binary not found**
   - Verify publish path is correct
   - Run `Build-And-Publish.ps1` again

3. **Port/pipe conflicts**
   - Uninstall the service
   - Verify port/pipe is not in use
   - Reinstall

### UI Cannot Connect
1. Verify service is running: `Get-Service MyAgentService`
2. Check for firewall blocks (unlikely with Named Pipes)
3. Verify .NET runtime in UI path
4. Check Event Log for service errors

## Architecture Deep Dive

### Process Separation
```
User Session (User Privileges)          Session 0 (System Privileges)
┌──────────────────────────┐            ┌──────────────────────────┐
│    MyAgentUI.exe         │            │  MyAgentService.exe      │
│  ┌────────────────────┐  │            │  ┌────────────────────┐ │
│  │  Menu Interface    │  │            │  │  Agent Service     │ │
│  │  PipeClient (IPC)  │  ├───────────→│  │  PipeServer (IPC)  │ │
│  │                    │  │  Encrypted │  │                    │ │
│  │  Reconnect Logic   │  │  Named     │  │  Command Handler   │ │
│  └────────────────────┘  │  Pipes     │  │                    │ │
│                          │            │  │  Privilege Ops     │ │
│  No Elevated Privileges  │            │  │  Audit Logging     │ │
└──────────────────────────┘            │  │  Event Log         │ │
                                        │  └────────────────────┘ │
                                        │                          │
                                        │  Runs as: SYSTEM        │
                                        │  Session: 0             │
                                        └──────────────────────────┘
```

### Request/Response Flow
```
1. UI Creates Request
   ├─ CommandType: GetDeviceInventory
   ├─ CorrelationId: UUID
   ├─ Parameters: {...}
   └─ TimeoutMs: 30000

2. JSON Serialization
   └─ {"commandType": "GetDeviceInventory", ...}

3. Named Pipe Transport (Secure)
   └─ Encrypted by Windows OS

4. Service Receives & Deserializes
   ├─ Validates JSON
   ├─ Checks User Identity
   └─ Authorizes Request

5. Service Executes Command
   ├─ Collects Device Info
   ├─ Formats Response
   └─ Logs Operation

6. Response Serialized & Sent
   ├─ Status: Success/Error
   ├─ Data: {...results...}
   └─ CorrelationId: Echoed back

7. UI Receives & Displays
   ├─ Validates Response
   ├─ Formats Output
   └─ Handles Errors
```

## Extensibility Guide

### Adding New Service Commands

1. **Update SharedContracts**:
```csharp
public enum ServiceCommandType
{
    // ... existing commands ...
    MyNewCommand = 99  // Add new command ID
}
```

2. **Implement in ServiceCommandHandler**:
```csharp
case ServiceCommandType.MyNewCommand:
    return await ExecuteMyNewCommandAsync(request, userIdentity, cancellationToken);

private async Task<ServiceResponse> ExecuteMyNewCommandAsync(
    ServiceRequest request,
    SystemUserIdentity userIdentity,
    CancellationToken cancellationToken)
{
    // Implementation
}
```

3. **Add Authorization in PipeServer**:
```csharp
switch (request.CommandType)
{
    case ServiceCommandType.MyNewCommand:
        return IsUserAdmin(userIdentity); // or other auth check
}
```

4. **Add UI Menu Item in AgentUI**:
```csharp
case "6":
    await ExecuteMyNewCommand();
    break;
```

### Adding Admin-Level Commands

Implement authorization check:
```csharp
private bool AuthorizeRequest(ServiceRequest request, SystemUserIdentity userIdentity)
{
    switch (request.CommandType)
    {
        case ServiceCommandType.AdminOnlyCommand:
            return IsUserAdmin(userIdentity);
        // ...
    }
}

private bool IsUserAdmin(SystemUserIdentity identity)
{
    // Check against admin groups using WMI or DirectoryServices
}
```

## Performance Considerations

- **Named Pipe Overhead**: ~1-5ms per roundtrip
- **Message Size Limit**: 1 MB (configurable)
- **Concurrent Clients**: Limited to `MaxAllowedServerInstances` (unlimited in implementation)
- **Service Memory**: ~50 MB base + per-connection overhead
- **UI Memory**: ~30 MB

For high-throughput scenarios:
1. Implement connection pooling in PipeClient
2. Add request batching for multiple operations
3. Consider async/await patterns for UI responsiveness

## Security Considerations

### Least Privilege
- Service only runs with SYSTEM privileges (necessary for hardware access)
- UI runs with user privileges (no elevation)
- Commands are granular and auditable

### Input Validation
- JSON schema validation
- Size limits enforced
- Timeouts prevent DoS
- User identity always verified

### Audit Trail
- All operations logged to Event Log
- Correlation IDs enable tracing
- Failed authorization attempts logged
- Connection/disconnection events logged

### Future Enhancements
- Implement command signing with certificates
- Add encryption for sensitive data in transit
- Implement rate limiting per user
- Add multi-factor authentication for admin commands

## Limitations and Future Work

### Current Limitations
1. Single-pipe server (no connection pooling)
2. Basic user authorization (can be extended)
3. No command queuing or persistence
4. Device info uses simple methods (can use WMI for more detailed info)

### Future Enhancements
1. **Admin Commands**: Add privileged operations (restart, shutdown, update)
2. **Remote Access**: Support connecting over network (with encryption)
3. **Command Scheduling**: Queue and schedule operations
4. **Monitoring**: Real-time performance monitoring
5. **Reporting**: Generate device reports and export

## Contributing

### Code Style
- Follow Microsoft C# coding conventions
- Use nullable reference types
- Implement proper exception handling
- Add XML documentation comments

### Testing
- Unit test critical paths
- Integration test IPC communication
- Test authorization logic thoroughly
- Verify graceful shutdown

## License

[Your License Here]

## Support

For issues, questions, or suggestions:
1. Check the Troubleshooting section
2. Review Event Log entries
3. Verify system requirements
4. Check Named Pipe availability

## References

### Windows Services
- [Windows Service Applications](https://docs.microsoft.com/en-us/dotnet/framework/windows-services/introduction-to-windows-service-applications)
- [ServiceBase Class](https://docs.microsoft.com/en-us/dotnet/api/system.serviceprocess.servicebase)

### Named Pipes
- [Named Pipes](https://docs.microsoft.com/en-us/windows/win32/ipc/named-pipes)
- [NamedPipeServerStream](https://docs.microsoft.com/en-us/dotnet/api/system.io.pipes.namedpipeserverstream)

### Security
- [Windows Security](https://docs.microsoft.com/en-us/windows/security/)
- [Access Control](https://docs.microsoft.com/en-us/windows/win32/secauthz/access-control)

### .NET
- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Microsoft.Extensions.Hosting](https://docs.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting)
