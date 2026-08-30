# EUC Agent - Architecture Documentation

## System Architecture Diagram

```
╔════════════════════════════════════════════════════════════════════╗
║                        WINDOWS OPERATING SYSTEM                     ║
║                                                                      ║
║  ┌──────────────────────────────┐    ┌──────────────────────────┐  ║
║  │   User Session (Session 1)   │    │  System Session (Session 0)  ║
║  │   (User Privileges)          │    │  (SYSTEM Privileges)     │  ║
║  │                              │    │                          │  ║
║  │  ┌────────────────────────┐  │    │  ┌────────────────────┐  │  ║
║  │  │                        │  │    │  │                    │  │  ║
║  │  │   MyAgentUI.exe        │  │    │  │ MyAgentService.exe │  │  ║
║  │  │                        │  │    │  │                    │  │  ║
║  │  │ ┌────────────────────┐ │  │    │  │ ┌────────────────┐ │  │  ║
║  │  │ │  AgentUI.cs        │ │  │    │  │ │ AgentService.cs│ │  │  ║
║  │  │ │ - Menu Interface   │ │  │    │  │ │ - Host Service │ │  │  ║
║  │  │ │ - Display Results  │ │  │    │  │ │ - Manage Pipes │ │  │  ║
║  │  │ └────────┬───────────┘ │  │    │  │ └────────┬──────┘ │  │  ║
║  │  │          │              │  │    │  │          │        │  │  ║
║  │  │ ┌────────▼───────────┐  │  │    │  │ ┌────────▼──────┐ │  │  ║
║  │  │ │  PipeClient.cs    │  │  │    │  │ │ PipeServer.cs │ │  │  ║
║  │  │ │ - IPC Request      │  │  │    │  │ │ - Listen Pipe │ │  │  ║
║  │  │ │ - Reconnection     │  │  │    │  │ │ - Auth User   │ │  │  ║
║  │  │ │ - Error Handling   │  │  │    │  │ │ - Serialize   │ │  │  ║
║  │  │ └────────┬───────────┘  │  │    │  │ └────────┬──────┘ │  │  ║
║  │  │          │               │  │    │  │          │        │  │  ║
║  │  └──────────┼───────────────┘  │    │  │ ┌────────▼──────┐ │  │  ║
║  └─────────────┼───────────────────┘    │  │ │ CommandHandler│ │  │  ║
║                │ Named Pipe             │  │ │ - WhoAmI      │ │  │  ║
║                │ "EucAgentPipe"         │  │ │ - Device Info │ │  │  ║
║                │                        │  │ │ - Service Stat│ │  │  ║
║                │ Encrypted by Windows   │  │ └───────────────┘ │  │  ║
║                │ ACL Protected          │  │                    │  │  ║
║                │                        │  │                    │  │  ║
║                └────────────┬───────────┘  │                    │  │  ║
║                             │              │ ┌────────────────┐ │  │  ║
║                             │              │ │ Event Logging  │ │  │  ║
║                             │              │ │ - Operations   │ │  │  ║
║                             │              │ │ - Errors       │ │  │  ║
║                             │              │ │ - Security     │ │  │  ║
║                             │              │ └────────────────┘ │  │  ║
║                             │              └────────────────────┘  │  ║
║                             │                                        ║
║                             │  ◄─── Secure IPC Tunnel ──►            ║
║                             │                                        ║
║════════════════════════════════════════════════════════════════════║
```

## Request/Response Flow

```
┌──────────────────────────────────────────────────────────────────┐
│ USER INTERFACE PROCESS (MyAgentUI.exe)                           │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  Step 1: Create Request                                          │
│  ┌────────────────────────────────────────────┐                  │
│  │ ServiceRequest {                           │                  │
│  │   CommandType: GetDeviceInventory          │                  │
│  │   CorrelationId: "UUID"                    │                  │
│  │   TimeoutMs: 30000                         │                  │
│  │ }                                          │                  │
│  └────────────────────────────────────────────┘                  │
│                           ▼                                       │
│  Step 2: Serialize to JSON                                       │
│  ┌────────────────────────────────────────────┐                  │
│  │ {"commandType":"GetDeviceInventory",       │                  │
│  │  "correlationId":"UUID",                   │                  │
│  │  "timeoutMs":30000}                        │                  │
│  └────────────────────────────────────────────┘                  │
│                           ▼                                       │
│  Step 3: Send via Named Pipe                                     │
│  │                                                               │
│  └──► [Named Pipe Transport] ──────────────────┐                 │
│                                                 │                 │
└─────────────────────────────────────────────────┼─────────────────┘
                                                  │
                                    ┌─────────────┴──────────────┐
                                    │ ENCRYPTION BY OS            │
                                    │ ACL VALIDATION              │
                                    └─────────────┬──────────────┘
                                                  │
┌─────────────────────────────────────────────────▼──────────────────┐
│ SERVICE PROCESS (MyAgentService.exe)                               │
├──────────────────────────────────────────────────────────────────────┤
│                                                                       │
│  Step 1: Receive Message                                            │
│  ┌──────────────────────────────────────────────┐                   │
│  │ {"commandType":"GetDeviceInventory",...}     │                   │
│  └──────────────────────────────────────────────┘                   │
│                           ▼                                          │
│  Step 2: Deserialize JSON                                           │
│  ┌──────────────────────────────────────────────┐                   │
│  │ ServiceRequest {                             │                   │
│  │   CommandType: GetDeviceInventory            │                   │
│  │   ...                                        │                   │
│  │ }                                            │                   │
│  └──────────────────────────────────────────────┘                   │
│                           ▼                                          │
│  Step 3: Validate Request                                           │
│  ├─ Check JSON format: ✓                                            │
│  ├─ Validate size: ✓                                                │
│  ├─ Get caller identity: "DOMAIN\User"                              │
│  └─ Authorize: ✓ (read-only command allowed)                        │
│                           ▼                                          │
│  Step 4: Execute Command                                            │
│  ┌──────────────────────────────────────────────┐                   │
│  │ CommandHandler.ExecuteGetDeviceInventoryAsync│                   │
│  │ - Collect CPU count                          │                   │
│  │ - Collect memory info                        │                   │
│  │ - Enumerate drives                           │                   │
│  │ - Build response object                      │                   │
│  └──────────────────────────────────────────────┘                   │
│                           ▼                                          │
│  Step 5: Create Response                                            │
│  ┌──────────────────────────────────────────────┐                   │
│  │ ServiceResponse {                            │                   │
│  │   CorrelationId: "UUID" (echoed)             │                   │
│  │   Status: Success                            │                   │
│  │   Data: { inventory: {...} }                 │                   │
│  │ }                                            │                   │
│  └──────────────────────────────────────────────┘                   │
│                           ▼                                          │
│  Step 6: Serialize to JSON                                          │
│  ┌──────────────────────────────────────────────┐                   │
│  │ {"status":"Success",                         │                   │
│  │  "correlationId":"UUID",                     │                   │
│  │  "data":{...}}                               │                   │
│  └──────────────────────────────────────────────┘                   │
│                           ▼                                          │
│  Step 7: Send Response via Pipe                                     │
│  │                                                                  │
│  └──► [Named Pipe Transport] ──────────────────────┐                │
│                                                    │                │
└────────────────────────────────────────────────────┼────────────────┘
                                                    │
                                ┌───────────────────┴────────────┐
                                │ ENCRYPTION BY OS                │
                                │ ACL VALIDATION                  │
                                └───────────────────┬────────────┘
                                                    │
┌───────────────────────────────────────────────────▼──────────────┐
│ USER INTERFACE PROCESS (MyAgentUI.exe)                            │
├───────────────────────────────────────────────────────────────────┤
│                                                                   │
│  Step 1: Receive Message                                         │
│  ┌──────────────────────────────────────────┐                    │
│  │ {"status":"Success","data":{...}}        │                    │
│  └──────────────────────────────────────────┘                    │
│                           ▼                                       │
│  Step 2: Deserialize JSON                                        │
│  ┌──────────────────────────────────────────┐                    │
│  │ ServiceResponse {                        │                    │
│  │   Status: Success                        │                    │
│  │   Data: {...}                            │                    │
│  │ }                                        │                    │
│  └──────────────────────────────────────────┘                    │
│                           ▼                                       │
│  Step 3: Display Results                                         │
│  ┌──────────────────────────────────────────┐                    │
│  │ ✓ Device inventory retrieved successfully │                    │
│  │                                          │                    │
│  │ Device Information:                      │                    │
│  │   hostname: MYCOMPUTER                   │                    │
│  │   windowsVersion: Windows 11             │                    │
│  │   processorCount: 8                      │                    │
│  │   totalMemoryMb: 16384                   │                    │
│  │   systemDrives: [...]                    │                    │
│  └──────────────────────────────────────────┘                    │
│                                                                   │
└───────────────────────────────────────────────────────────────────┘
```

## Security Model

```
┌─────────────────────────────────────────────────────────────────┐
│                   SECURITY LAYERS                               │
└─────────────────────────────────────────────────────────────────┘

Layer 1: Operating System
─────────────────────────
  • Process Isolation (Session 0 vs User Sessions)
  • File System ACLs
  • Windows Firewall (if remote)

Layer 2: IPC Channel
─────────────────────
  Named Pipe Encryption (OS-managed)
  ├─ Transport encryption
  ├─ Data integrity verification
  └─ Authenticated connection

Layer 3: Access Control
──────────────────────
  Named Pipe ACLs
  ├─ SYSTEM: Full Control (pipe owner)
  ├─ Authenticated Users: Read/Write (communication)
  └─ Others: Denied

Layer 4: User Authorization
────────────────────────────
  At connection time:
  ├─ Capture caller identity
  ├─ Extract Windows SID
  ├─ Verify not anonymous
  └─ Verify authenticated

  Per-command authorization:
  ├─ Validate command type
  ├─ Check user permissions
  ├─ Enforce least-privilege
  └─ Audit all operations

Layer 5: Input Validation
──────────────────────────
  Request Validation:
  ├─ JSON schema validation
  ├─ Size limit enforcement (1 MB max)
  ├─ Correlation ID verification
  └─ Timeout validation

  Execution Safeguards:
  ├─ Timeout enforcement
  ├─ CancellationToken support
  └─ Exception handling

Layer 6: Audit Logging
──────────────────────
  Event Log Recording:
  ├─ Connection events
  ├─ Command execution
  ├─ Authorization successes/failures
  ├─ Error conditions
  └─ Service lifecycle
```

## State Diagram: Service Lifecycle

```
┌─────────────────┐
│  Not Installed  │
└────────┬────────┘
         │
         │ Install-Service.ps1 -Action Install
         │ (sc.exe create MyAgentService)
         │
         ▼
┌──────────────────────┐
│  Installed - Stopped │
│  (Status: Stopped)   │
└────────┬─────────────┘
         │
         │ Install-Service.ps1 -Action Start
         │ (net start MyAgentService)
         │
         ▼
┌──────────────────────────────┐
│  Installed - Starting        │ ◄─── Service.ServiceName = StartPending
│  (Status: StartPending)      │
└────────┬─────────────────────┘
         │
         │ Service initializes
         │ - AgentService.StartAsync()
         │ - PipeServer.InitializeAsync()
         │
         ▼
┌──────────────────────────────┐     ┌─────────────────┐
│  Installed - Running         │────►│  Listening for  │
│  (Status: Running)           │     │  Client         │
│  (AcceptingConnections: Yes) │     │  Connections    │
└────────┬─────────────────────┘     └─────────────────┘
         │
         │ Install-Service.ps1 -Action Stop
         │ (net stop MyAgentService)
         │
         ▼
┌──────────────────────────────┐
│  Installed - Stopping        │
│  (Status: StopPending)       │
│  - Processing shutdown       │
│  - Graceful cleanup          │
└────────┬─────────────────────┘
         │
         │ Service cleanup complete
         │
         ▼
┌──────────────────────────────┐
│  Installed - Stopped         │
└────────┬─────────────────────┘
         │
         │ Install-Service.ps1 -Action Uninstall
         │ (sc.exe delete MyAgentService)
         │
         ▼
┌──────────────────────────────┐
│  Uninstalled                 │
│  (Not in Services.msc)       │
└──────────────────────────────┘
```

## Concurrency Model

```
┌─────────────────────────────────────────────────────────────┐
│ PipeServer.RunAsync() [Main Event Loop]                     │
│                                                               │
│  while (!cancellationToken.IsCancellationRequested)          │
│  {                                                            │
│    WaitForConnectionAsync()  ◄────────────────────┐          │
│         │                                         │          │
│         ├─► Client Connection Received           │          │
│         │       │                                 │          │
│         │       ▼                                 │          │
│         │   HandleClientAsync() [Background Task]│          │
│         │       │                                 │          │
│         │       ├─ Get Client Identity           │          │
│         │       ├─ Authorize User                │          │
│         │       ├─ Process Command               │          │
│         │       │   └─ Return Response           │          │
│         │       │                                 │          │
│         │       └─ Dispose Connection            │          │
│         │                                         │          │
│         └─► New PipeServerStream Created ────────┘          │
│    }                                                          │
│                                                               │
│  Each client connection is handled independently             │
│  by a separate background task (fire & forget)               │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

## Error Handling Flow

```
┌────────────────────────────────────────┐
│ Client Request Received                 │
└────────────────┬───────────────────────┘
                 │
                 ▼
        ┌────────────────┐
        │ Valid JSON?    │
        └┬──────────────┬┘
         │ No           │ Yes
         │              │
         ▼              ▼
    ┌─────────┐  ┌─────────────────┐
    │InvalidReq│  │ Authorized?     │
    │uest      │  └┬────────────┬───┘
    │Response  │   │ No        │ Yes
    └─────────┘   │           │
                  ▼           ▼
              ┌─────────┐  ┌──────────────┐
              │Unauthor │  │ Command Valid?
              │ized     │  └┬──────────┬──┘
              │Response │   │ No       │ Yes
              └─────────┘   │          │
                            ▼          ▼
                        ┌────────┐  ┌──────────┐
                        │Command │  │ Execute  │
                        │NotFound│  │ Command  │
                        │Response│  └─┬────────┘
                        └────────┘    │
                                     ▼
                            ┌──────────────────┐
                            │ Timeout? Errors? │
                            └┬──────────────┬─┘
                             │ No           │ Yes
                             │              │
                             ▼              ▼
                        ┌──────────┐    ┌────────────┐
                        │Success   │    │InternalError
                        │Response  │    │Response
                        └──────────┘    └────────────┘
                             │               │
                             └───────┬───────┘
                                     │
                                     ▼
                        ┌──────────────────────┐
                        │ Send Response to Client
                        └──────────────────────┘
```

## File Organization

```
RedisConnector/
│
├── Solution & Project Files
│   ├── RedisConnector.slnx           [Solution]
│   ├── Directory.Packages.props      [Central NuGet versioning]
│   └── README.md                     [Detailed documentation]
│
├── Scripts
│   ├── Install-Service.ps1           [Install/manage service]
│   └── Build-And-Publish.ps1         [Build and publish]
│
├── Shared Library
│   └── SharedContracts/
│       ├── SharedContracts.csproj
│       ├── IpcProtocol.cs            [Request/Response types]
│       └── IpcUtilities.cs           [JSON serialization]
│
├── Windows Service
│   └── RedisConnector/               [MyAgentService]
│       ├── RedisConnector.csproj
│       ├── Program.cs                [Windows Service host]
│       ├── AgentService.cs           [Hosted service]
│       ├── PipeServer.cs             [Named Pipe server]
│       └── ServiceCommandHandler.cs  [Command executor]
│
├── User Interface
│   └── MyAgentUI/
│       ├── MyAgentUI.csproj
│       ├── Program.cs                [Entry point]
│       ├── PipeClient.cs             [Named Pipe client]
│       └── AgentUI.cs                [Interactive UI]
│
└── Documentation
    ├── README.md                     [Main documentation]
    ├── QUICKSTART.md                 [Quick reference]
    ├── DEPLOYMENT-CHECKLIST.md       [Deployment steps]
    └── ARCHITECTURE.md               [This file]
```

---

**Architecture Version**: 1.0
**Last Updated**: 2024
**Target Framework**: .NET 10.0
**OS Support**: Windows 10+, Windows Server 2019+
