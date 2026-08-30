# Getting Started with EUC Agent

Welcome! This guide will help you get the EUC Agent service up and running in 5 minutes.

## What You're Getting

A production-ready Windows service that:
- Runs securely as SYSTEM (elevated privileges)
- Communicates with a user-facing UI via secure Named Pipes
- Provides system information: user identity, device inventory, service status
- Handles everything with error recovery, logging, and audit trails

## Prerequisites Check

```powershell
# 1. Check if .NET 10.0 is installed
dotnet --version

# Expected: 10.0.0 or higher
# If not found, download from https://dotnet.microsoft.com/download/dotnet

# 2. Verify PowerShell version
$PSVersionTable.PSVersion

# Expected: 5.0 or higher
```

## 5-Minute Setup

### Step 1: Build the Code (2 minutes)

```powershell
# Open PowerShell (any user)
cd C:\Users\jsingh\Documents\RedisConnector

# Build and publish
.\Build-And-Publish.ps1 -Configuration Release
```

Expected output:
```
BUILD SUMMARY
✓ Build and publish completed successfully!
```

### Step 2: Install the Service (1 minute)

```powershell
# IMPORTANT: Open PowerShell as Administrator
# Right-click PowerShell > Run as Administrator

cd C:\Users\jsingh\Documents\RedisConnector

# Install and start the service
.\Install-Service.ps1 -Action Install
.\Install-Service.ps1 -Action Start

# Verify it's running
.\Install-Service.ps1 -Action Status
```

Expected output:
```
Status    StartType
Running   Automatic
```

### Step 3: Run the UI (1 minute)

```cmd
# Open Command Prompt as normal user (NO admin needed)
cd C:\Users\jsingh\Documents\RedisConnector

# Run the UI
.\publish\UI\MyAgentUI.exe
```

You should see:
```
✓ Connected to EUC Agent Service

EUC AGENT - Main Menu
==================================================
Status: ✓ Connected

  1. WhoAmI          - Display current user identity
  2. Device Info     - Display device hardware information
  3. Service Status  - Display service health
  4. Reconnect       - Reconnect to service
  5. Exit            - Exit the application
==================================================
Select option (1-5):
```

### Step 4: Test the Commands (1 minute)

Try each menu option:

```
Select option (1-5): 1

[WhoAmI] Retrieving user identity information...
✓ User identity retrieved successfully

Your Identity:
  userName: jsingh
  domain: MYCOMPUTER
  isAdmin: No
  sid: S-1-5-21-...

Your Service Runs As:
  userName: SYSTEM
  domain: NT AUTHORITY
  isAdmin: Yes
  sid: S-1-5-18
```

## Understanding the Architecture

```
┌─────────────────────────────┐
│   Your Computer (Windows)   │
│                             │
│  Session 1 (Your Login)     │
│  ┌─────────────────────┐    │
│  │  MyAgentUI.exe      │    │
│  │  (runs as you)      │    │
│  │  No admin needed    │◄───┼─ Run this!
│  └──────────┬──────────┘    │
│             │ IPC Pipe      │
│             │ (Secure)      │
│  Session 0 (System Level)   │
│  ┌──────────▼──────────┐    │
│  │ MyAgentService.exe  │    │
│  │ (runs as SYSTEM)    │    │
│  │ Admin privileges    │    │
│  └─────────────────────┘    │
│                             │
└─────────────────────────────┘
```

**Key Point**: Service runs once (with admin privileges), UI runs as many times as you want (no admin needed).

## Common Tasks

### Check Service is Running

```powershell
Get-Service MyAgentService
```

### View Recent Logs

```powershell
Get-EventLog -LogName Application -Source EucAgent -Newest 5
```

### Stop the Service

```powershell
net stop MyAgentService
```

### Start the Service

```powershell
net start MyAgentService
```

### Uninstall the Service

```powershell
# Must be run as Administrator
.\Install-Service.ps1 -Action Uninstall
```

## Troubleshooting

### "Connection refused" when running UI

**Problem**: The service isn't running

```powershell
# Check if service is running
Get-Service MyAgentService

# Start it
net start MyAgentService

# Try UI again
.\publish\UI\MyAgentUI.exe
```

### ".NET SDK not found"

**Problem**: .NET isn't installed

```
Solution:
1. Download .NET 10.0 from https://dotnet.microsoft.com/download/dotnet
2. Install it
3. Restart PowerShell
4. Try again
```

### "Access Denied" error

**Problem**: Build script wasn't run as Administrator

```powershell
# Right-click PowerShell > Run as Administrator
.\Build-And-Publish.ps1 -Configuration Release
```

### Service won't start

```powershell
# Check the event log for errors
Get-EventLog -LogName Application -Source EucAgent -EntryType Error | Format-List

# If stuck, uninstall and reinstall
.\Install-Service.ps1 -Action Uninstall
.\Install-Service.ps1 -Action Install
.\Install-Service.ps1 -Action Start
```

## Next Steps

### For Daily Use
1. Service runs automatically on Windows startup
2. Run UI whenever you need: `.\publish\UI\MyAgentUI.exe`
3. No administration needed for UI

### To Extend
- Add new commands by editing `ServiceCommandHandler.cs`
- See [README.md](README.md) for Extensibility Guide

### For Production
- Follow [DEPLOYMENT-CHECKLIST.md](DEPLOYMENT-CHECKLIST.md)
- Review [ARCHITECTURE.md](ARCHITECTURE.md) for security details
- Configure monitoring and alerting

## Command Reference

```powershell
# Development/Testing
.\Build-And-Publish.ps1                    # Build everything
.\Build-And-Publish.ps1 -Configuration Debug  # Debug build

# Service Management (require Administrator)
.\Install-Service.ps1 -Action Install      # Install service
.\Install-Service.ps1 -Action Start        # Start service
.\Install-Service.ps1 -Action Stop         # Stop service
.\Install-Service.ps1 -Action Status       # Check status
.\Install-Service.ps1 -Action Uninstall    # Remove service

# Running UI (any user)
.\publish\UI\MyAgentUI.exe                 # Run user interface

# Manual service commands
net start MyAgentService                   # Start service
net stop MyAgentService                    # Stop service
Get-Service MyAgentService                 # View status
```

## Key Features

✓ **Secure**: Service runs with SYSTEM privileges, separated from UI  
✓ **Efficient**: One service handles multiple UI connections  
✓ **Reliable**: Automatic reconnection, error recovery, logging  
✓ **Extensible**: Easy to add new commands  
✓ **Auditable**: All operations logged to Windows Event Log  

## Documentation

| Document | For Whom | Content |
|----------|----------|---------|
| [README.md](README.md) | Developers | Complete reference |
| [QUICKSTART.md](QUICKSTART.md) | Users | Quick commands |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Architects | Technical design |
| [DEPLOYMENT-CHECKLIST.md](DEPLOYMENT-CHECKLIST.md) | DevOps | Production steps |

## Example Session

```
PS C:\RedisConnector> .\Build-And-Publish.ps1 -Configuration Release
✓ Build and publish completed successfully!

PS C:\RedisConnector> .\Install-Service.ps1 -Action Install
✓ Service registered successfully

PS C:\RedisConnector> .\Install-Service.ps1 -Action Start
✓ Service started successfully

PS C:\RedisConnector> .\install-Service.ps1 -Action Status
Status: Running
Startup: Automatic

C:\RedisConnector> .\publish\UI\MyAgentUI.exe
✓ Connected to EUC Agent Service

[User selects option 1: WhoAmI]
✓ User identity retrieved successfully
  userName: jsingh
  domain: MYCOMPUTER
```

## Support

- **Quick Help**: See [QUICKSTART.md](QUICKSTART.md)
- **Detailed Help**: See [README.md](README.md)
- **Technical Details**: See [ARCHITECTURE.md](ARCHITECTURE.md)
- **Deployment Help**: See [DEPLOYMENT-CHECKLIST.md](DEPLOYMENT-CHECKLIST.md)

---

**You're ready to go! Start with Step 1 above and you'll be up and running in 5 minutes.**

Questions? Check the relevant documentation section above.

Need to extend it? See the Extensibility Guide in [README.md](README.md).

---

*Last Updated: 2024*  
*Version: 1.0*  
*Status: Production Ready*
