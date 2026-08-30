# Root Cause and Fix Summary

## Problem 1: Auto-stop after service start

The Windows service was starting but exiting almost immediately after launch. The immediate symptom was a zero-byte or empty response read on the Named Pipe client, which meant the pipe was being closed before the server finished writing the response.

The root cause was the server lifecycle: the service was creating and replacing the server pipe in a way that could invalidate the active connection while a client was still processing the request. Replacing the active server pipe mid-request caused the service process to lose its live IPC channel, which made the client see an empty or broken response and eventually caused the host to stop.

### Fix

The pipe server now handles one client per pipe instance and disposes the pipe only after the request has been processed and the response has been written successfully. The connection is not replaced until the current client flow finishes.

This logic lives in:
- [RedisConnector/PipeServer.cs](../RedisConnector/PipeServer.cs)
- [RedisConnector/AgentService.cs](../RedisConnector/AgentService.cs)

## Problem 2: Duplicate assembly version attributes

The build system generated assembly version metadata in a file named `VersionInfo.cs`, but the SDK also auto-generated assembly metadata from project properties. This produced duplicate `AssemblyVersion`, `AssemblyFileVersion`, and `AssemblyInformationalVersion` attributes and caused the build to fail with `CS0579`.

### Fix

The project files disable the SDK's automatic assembly metadata generation and rely on the generated `VersionInfo.cs` as the single source of truth:

- [RedisConnector/RedisConnector.csproj](../RedisConnector/RedisConnector.csproj)
- [MyAgentUI/MyAgentUI.csproj](../MyAgentUI/MyAgentUI.csproj)
- [VersionInfo.cs](../VersionInfo.cs)

## Auto-incrementing build number

The build script reads and updates `build-version.json` on every run, then emits a new version string such as `1.0.0.6` before producing the service and UI binaries.

The build pipeline is in:
- [Build-And-Publish.ps1](../Build-And-Publish.ps1)
- [build-version.json](../build-version.json)

## Verification status

The build path is verified to succeed after the fix. The service lifecycle validation itself requires Windows administrator privileges, which this terminal session does not currently have. This script exits with the message:

> This script must be run as Administrator

The installation/status workflow is defined in:
- [Install-Service.ps1](../Install-Service.ps1)

To validate on a Windows machine with administrative rights, run:

```powershell
powershell -ExecutionPolicy Bypass -File .\Build-And-Publish.ps1 -Configuration Release
powershell -ExecutionPolicy Bypass -File .\Install-Service.ps1 -Action Install
powershell -ExecutionPolicy Bypass -File .\Install-Service.ps1 -Action Start
powershell -ExecutionPolicy Bypass -File .\Install-Service.ps1 -Action Status
```
