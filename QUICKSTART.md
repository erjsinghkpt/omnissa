# EUC Agent - Quick Start Guide

## One-Time Setup

### Prerequisites
- Windows 10/11 or Windows Server 2019+
- .NET 10.0 Runtime or SDK installed
- Administrator PowerShell session

### Build and Install (5 minutes)

```powershell
# 1. Navigate to the solution directory
cd c:\Users\jsingh\Documents\RedisConnector

# 2. Build and publish (Release mode)
.\Build-And-Publish.ps1 -Configuration Release

# 3. Install service (as Administrator)
.\Install-Service.ps1 -Action Install

# 4. Start the service
.\Install-Service.ps1 -Action Start
```

### Verify Installation

```powershell
# Check service status
.\Install-Service.ps1 -Action Status

# Expected output:
# Status    StartType
# Running   Automatic
```

## Running the Application

### Start the UI (Normal User - NO Admin Required)

```cmd
# Run from command prompt or terminal as normal user
.\publish\UI\MyAgentUI.exe
```

### Menu Options
1. **WhoAmI** - Display your identity and service account
2. **Device Info** - View hardware and OS information
3. **Service Status** - Check service health
4. **Reconnect** - Manually reconnect to service
5. **Exit** - Close the application

## Service Management

### Start Service
```powershell
.\Install-Service.ps1 -Action Start
# Or: net start MyAgentService
```

### Stop Service
```powershell
.\Install-Service.ps1 -Action Stop
# Or: net stop MyAgentService
```

### View Status
```powershell
.\Install-Service.ps1 -Action Status
Get-Service MyAgentService
```

### View Logs
```powershell
# Event Viewer (GUI)
eventvwr.msc
# Navigate: Windows Logs > Application > Filter Source: EucAgent

# PowerShell
Get-EventLog -LogName Application -Source EucAgent -Newest 20
```

### Uninstall Service
```powershell
# Stop service first (runs automatically)
.\Install-Service.ps1 -Action Uninstall
```

## Troubleshooting

### Service won't start
```powershell
# Check .NET installation
dotnet --version

# View errors in Event Log
Get-EventLog -LogName Application -Source EucAgent -Newest 5 | Format-List

# Reinstall if needed
.\Install-Service.ps1 -Action Uninstall
.\Install-Service.ps1 -Action Install
.\Install-Service.ps1 -Action Start
```

### UI can't connect
1. Verify service is running: `Get-Service MyAgentService`
2. Start service if stopped: `.\Install-Service.ps1 -Action Start`
3. Check Event Log for service errors
4. Ensure you're using authenticated Windows user account

### Permission denied
- Verify you're running UI as normal user (NOT as Administrator)
- Service runs as SYSTEM, UI runs as user
- ACLs are set up to allow authenticated user access

## Architecture Quick Reference

```
┌─────────────────────────────┐
│   User Session (Normal)     │
│  ┌───────────────────────┐  │
│  │   MyAgentUI.exe       │  │
│  │ PipeClient (IPC)      │  │
│  └─────────┬─────────────┘  │
└────────────┼────────────────┘
             │ Named Pipe
             │ "EucAgentPipe"
┌────────────┼────────────────┐
│   Session 0 (System)        │
│  ┌─────────▼─────────────┐  │
│  │ MyAgentService.exe    │  │
│  │ PipeServer            │  │
│  │ CommandHandler        │  │
│  │ (Runs as SYSTEM)      │  │
│  └───────────────────────┘  │
└─────────────────────────────┘
```

## Key Files

| File | Purpose |
|------|---------|
| `Install-Service.ps1` | Install/manage/uninstall service |
| `Build-And-Publish.ps1` | Compile and publish binaries |
| `README.md` | Full documentation |
| `publish/Service/MyAgentService.exe` | Service executable |
| `publish/UI/MyAgentUI.exe` | UI executable |

## Common Commands

```powershell
# Publish for deployment
.\Build-And-Publish.ps1 -Configuration Release

# Install service with auto-start
.\Install-Service.ps1 -Action Install

# Start/stop service
.\Install-Service.ps1 -Action Start
.\Install-Service.ps1 -Action Stop

# Check service status
.\Install-Service.ps1 -Action Status

# View recent logs
Get-EventLog -LogName Application -Source EucAgent -Newest 10

# Uninstall service
.\Install-Service.ps1 -Action Uninstall
```

## Support

For detailed information, see [README.md](README.md)

For configuration details, see architecture sections in README.md

For troubleshooting, see Troubleshooting section in README.md
