# EUC Agent - Deployment Checklist

## Pre-Deployment Verification

### System Requirements
- [ ] Windows 10 (Build 1909+), Windows 11, or Windows Server 2019+
- [ ] .NET 10.0 Runtime installed
- [ ] Administrator access available for installation
- [ ] Named Pipe service enabled (default on Windows)
- [ ] Windows Event Log writable

### Code Review
- [ ] Source code reviewed for security issues
- [ ] IPC protocol validated
- [ ] ACL configuration verified
- [ ] Error handling complete
- [ ] Logging configured
- [ ] No hardcoded credentials
- [ ] Input validation in place
- [ ] Timeout logic implemented

## Build Phase

### Compile and Test
```powershell
# Navigate to solution directory
cd C:\Users\jsingh\Documents\RedisConnector

# Build solution
.\Build-And-Publish.ps1 -Configuration Release

# Verify build output
Test-Path ".\publish\Service\MyAgentService.exe"
Test-Path ".\publish\UI\MyAgentUI.exe"
```

- [ ] Build completes successfully
- [ ] No compilation warnings
- [ ] Service executable created at `publish\Service\MyAgentService.exe`
- [ ] UI executable created at `publish\UI\MyAgentUI.exe`
- [ ] All dependencies included

## Installation Phase

### Service Registration

```powershell
# Run as Administrator
.\Install-Service.ps1 -Action Install
```

- [ ] Script runs without errors
- [ ] Service "MyAgentService" appears in Services.msc
- [ ] Service display name is "EUC Agent Service"
- [ ] Service account is "LocalSystem"
- [ ] Startup type is "Automatic"

### Verify Service Registration

```powershell
Get-Service MyAgentService
Get-ItemProperty -Path "HKLM:\SYSTEM\CurrentControlSet\Services\MyAgentService"
```

- [ ] Service status shows "Stopped"
- [ ] Service type shows "Own Process"
- [ ] ImagePath points to correct executable

## Startup Phase

### Start Service

```powershell
.\Install-Service.ps1 -Action Start
Start-Sleep -Seconds 2
.\Install-Service.ps1 -Action Status
```

- [ ] Service starts successfully
- [ ] Service status shows "Running"
- [ ] No errors in Event Log
- [ ] Named Pipe is listening

### Verify Named Pipe

```powershell
# Check if pipe is accessible
$pipe = [System.IO.Pipes.NamedPipeClientStream]::new(".", "EucAgentPipe")
$pipe.Connect(1000)  # 1 second timeout
```

- [ ] Named Pipe connection succeeds
- [ ] ACLs are correctly applied

## Testing Phase

### Basic Connectivity Test

```cmd
# Run UI as normal user
.\publish\UI\MyAgentUI.exe

# From menu, select option 1 (WhoAmI)
```

- [ ] UI starts successfully
- [ ] Connection message shows "Connected to EUC Agent Service"
- [ ] WhoAmI command returns user identity
- [ ] No errors displayed

### Full Command Test

In UI menu, test each command:
- [ ] 1. WhoAmI - Returns current user and service account
- [ ] 2. Device Info - Shows hardware and OS information
- [ ] 3. Service Status - Displays service health data
- [ ] 4. Reconnect - Successfully reconnects after disconnect

### Error Handling Test

- [ ] Stop service: `.\Install-Service.ps1 -Action Stop`
- [ ] Run UI and verify: "Connection timeout: Service may not be running"
- [ ] Start service: `.\Install-Service.ps1 -Action Start`
- [ ] Run UI and verify: Reconnect option successfully re-establishes connection

### Event Log Verification

```powershell
Get-EventLog -LogName Application -Source EucAgent -Newest 20 | Format-Table -AutoSize
```

- [ ] Service startup events logged
- [ ] Command execution events logged
- [ ] No error events present
- [ ] All events show proper timestamps

## Performance Testing

### Load Testing (Optional)

```powershell
# Run multiple UI instances
1..5 | ForEach-Object {
    Start-Process -FilePath ".\publish\UI\MyAgentUI.exe"
}
```

- [ ] Multiple UI instances connect successfully
- [ ] Responses remain within 1 second
- [ ] No connection failures
- [ ] Service remains stable
- [ ] Memory usage stable

### Stress Testing

Execute commands repeatedly:
- [ ] 100+ requests processed successfully
- [ ] No memory leaks detected
- [ ] Response times remain consistent
- [ ] Service remains responsive

## Security Verification

### ACL Check

```powershell
# Check Named Pipe permissions
icacls "\\.\pipe\EucAgentPipe"

# Expected: SYSTEM has full control, Authenticated Users have read/write
```

- [ ] SYSTEM has Full Control
- [ ] Authenticated Users have (RW)
- [ ] No Anonymous access
- [ ] No Guest access

### Service Account Verification

```powershell
Get-ItemProperty -Path "HKLM:\SYSTEM\CurrentControlSet\Services\MyAgentService" | Select-Object ObjectName
# Expected: NT AUTHORITY\SYSTEM
```

- [ ] Service runs as LocalSystem/SYSTEM
- [ ] Not running as current user
- [ ] Not running as LocalService
- [ ] Not running as NetworkService

### Input Validation Test

- [ ] Oversized requests rejected (>1 MB)
- [ ] Malformed JSON handled gracefully
- [ ] Invalid command IDs rejected
- [ ] Timeout enforcement verified

## Operational Readiness

### Monitoring Setup

- [ ] Event Log configured for long-term retention
- [ ] Alert notifications set up (if available)
- [ ] Backup of service configuration made
- [ ] Documentation accessible to operations team

### Runbook Preparation

- [ ] Start procedure documented
- [ ] Stop procedure documented
- [ ] Troubleshooting guide available
- [ ] Escalation process defined
- [ ] Contact information updated

### Backup and Recovery

- [ ] Service configuration backed up
- [ ] Deployment package archived
- [ ] Recovery procedure tested
- [ ] Rollback plan documented

## Maintenance Checks

### Daily Checks

```powershell
# Check service is running
Get-Service MyAgentService

# Check recent errors
Get-EventLog -LogName Application -Source EucAgent -EntryType Error -Newest 10
```

- [ ] Service status is Running
- [ ] No error events in Event Log
- [ ] UI connects successfully

### Weekly Checks

```powershell
# Full diagnostics
.\Install-Service.ps1 -Action Status

# Memory and resource usage
Get-Process -Name MyAgentService | Select-Object CPU, Memory, Handles
```

- [ ] Service has not been restarted unexpectedly
- [ ] Memory usage is within baseline
- [ ] No resource leaks detected

### Monthly Checks

- [ ] Review all Event Log entries
- [ ] Check for any performance degradation
- [ ] Verify backup currency
- [ ] Test disaster recovery procedures

## Sign-Off

- [ ] Developer: _________________ Date: _______
- [ ] QA/Tester: _________________ Date: _______
- [ ] Operations: _________________ Date: _______
- [ ] Security Review: _________________ Date: _______

## Deployment Completion

- [ ] Service deployed to production
- [ ] Users notified of availability
- [ ] Monitoring active
- [ ] Support team briefed
- [ ] Documentation updated

## Post-Deployment

### First 24 Hours
- [ ] Monitor Event Log hourly
- [ ] Check service uptime
- [ ] Verify user access
- [ ] Document any issues

### First Week
- [ ] Daily monitoring
- [ ] Performance baseline established
- [ ] User feedback collected
- [ ] Any issues documented and resolved

### Ongoing
- [ ] Weekly health checks
- [ ] Monthly performance review
- [ ] Security updates monitored
- [ ] User requests tracked

## Rollback Procedure (If Needed)

```powershell
# Stop the service
.\Install-Service.ps1 -Action Stop

# Uninstall the service
.\Install-Service.ps1 -Action Uninstall

# Restore previous version if available
# Deploy previous build

# Reinstall and restart
.\Install-Service.ps1 -Action Install
.\Install-Service.ps1 -Action Start
```

- [ ] Rollback procedure tested before deployment
- [ ] Previous version available
- [ ] Users notified of any issues
- [ ] Root cause analysis completed

---

## Notes and Issues

Use this section to document any issues discovered during deployment:

```
Date: ___________
Issue: ___________________________________________________________
Resolution: ___________________________________________________________
Status: ___________________________________________________________
```

---

**Document Version**: 1.0
**Last Updated**: 2024
**Next Review Date**: ___________
