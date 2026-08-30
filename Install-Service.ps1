# EUC Agent Service Installation and Management Script
# This script installs, manages, and removes the EUC Agent Windows Service
# Must be run as Administrator

param(
    [ValidateSet("Install", "Uninstall", "Start", "Stop", "Status", "Help")]
    [string]$Action = "Help",
    
    [string]$ServicePath = (Split-Path -Path $script:MyInvocation.MyCommand.Path -Parent),
    [string]$PublishPath = "$ServicePath\publish"
)

# Service configuration
$ServiceName = "MyAgentService"
$ServiceDisplayName = "EUC Agent Service"
$ServiceDescription = "Windows End User Computing Agent Service running in Session 0 with elevated privileges"
$ExePath = "$PublishPath\Service\MyAgentService.exe"

# Color output helper
function Write-Status {
    param([string]$Message, [string]$Type = "Info")
    
    $Color = switch ($Type) {
        "Success" { "Green" }
        "Error" { "Red" }
        "Warning" { "Yellow" }
        default { "White" }
    }
    
    Write-Host "[$([DateTime]::Now.ToString('HH:mm:ss'))] " -NoNewline
    Write-Host $Message -ForegroundColor $Color
}

# Check if running as Administrator
function Test-Admin {
    $currentUser = [System.Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object System.Security.Principal.WindowsPrincipal($currentUser)
    return $principal.IsInRole([System.Security.Principal.WindowsBuiltInRole]::Administrator)
}

# Ensure we're running as admin
if (-not (Test-Admin)) {
    Write-Status "This script must be run as Administrator" "Error"
    exit 1
}

# Display help
function Show-Help {
    Write-Host @"
EUC Agent Service Installation Script

Usage: .\Install-Service.ps1 -Action <Action> [-ServicePath <path>]

Actions:
  Install    - Publish and register the service with Windows SCM
  Uninstall  - Remove the service from Windows SCM
  Start      - Start the running service
  Stop       - Stop the running service
  Status     - Display current service status
  Help       - Show this help message

Examples:
  .\Install-Service.ps1 -Action Install
  .\Install-Service.ps1 -Action Start
  .\Install-Service.ps1 -Action Status
  .\Install-Service.ps1 -Action Uninstall

Requirements:
  - Administrator privileges
  - .NET 10.0 Runtime or SDK
  - Windows 10 or later

Service Details:
  Name: $ServiceName
  Display Name: $ServiceDisplayName
  Description: $ServiceDescription
  Account: NT AUTHORITY\SYSTEM
  Start Type: Automatic
  Run Level: Session 0 (System)

"@
}

# Install the service
function Install-Service {
    Write-Status "Starting EUC Agent Service installation..." "Info"

    # Ensure the event source exists so service logs are written to the expected source name.
    if (-not [System.Diagnostics.EventLog]::SourceExists("EucAgent")) {
        Write-Status "Registering Windows Event Log source 'EucAgent'..." "Info"
        $null = New-EventLog -LogName Application -Source "EucAgent" -ErrorAction Stop
    }
    
    # Check if service already exists
    $existingService = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($existingService) {
        Write-Status "Service '$ServiceName' already exists. Removing old version..." "Warning"
        Stop-Service -Name $ServiceName -Force -ErrorAction SilentlyContinue
        $null = & sc.exe delete $ServiceName
        if ($LASTEXITCODE -ne 0) {
            Write-Status "Failed to remove stale service registration (exit code: $LASTEXITCODE)" "Error"
            exit 1
        }
        Start-Sleep -Seconds 2
    }
    
    # Verify publish path exists
    if (-not (Test-Path -Path $PublishPath)) {
        Write-Status "Publish directory not found: $PublishPath" "Error"
        Write-Status "Please run: dotnet publish -c Release -o publish" "Error"
        exit 1
    }
    
    # Verify executable exists
    if (-not (Test-Path -Path $ExePath)) {
        Write-Status "Service executable not found: $ExePath" "Error"
        Write-Status "Please ensure the service has been published" "Error"
        exit 1
    }
    
    Write-Status "Creating Windows Service registration..." "Info"
    
    try {
        # Register service with SCM using sc.exe (more reliable than .NET API)
        # Service will run as SYSTEM with automatic startup
        $null = & sc.exe create $ServiceName `
            binPath= $ExePath `
            displayName= $ServiceDisplayName `
            obj= "LocalSystem" `
            start= "auto" `
            type= "own" `
            error= "normal"
        
        if ($LASTEXITCODE -eq 0) {
            Write-Status "Service registered successfully" "Success"
        } else {
            Write-Status "Failed to create service (exit code: $LASTEXITCODE)" "Error"
            exit 1
        }
        
        # Set service description
        $null = & sc.exe description $ServiceName $ServiceDescription
        
        # Configure service to restart on failure
        Write-Status "Configuring service recovery settings..." "Info"
        $null = & sc.exe failure $ServiceName reset= 60 actions= restart/5000
        
        Write-Status "Service installed successfully!" "Success"
        Write-Status "Service can be started with: net start $ServiceName" "Info"
        
    } catch {
        Write-Status "Error installing service: $_" "Error"
        exit 1
    }
}

# Uninstall the service
function Uninstall-Service {
    Write-Status "Starting EUC Agent Service uninstallation..." "Info"
    
    # Check if service exists
    $existingService = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $existingService) {
        Write-Status "Service '$ServiceName' not found" "Warning"
        return
    }
    
    # Stop the service if running
    if ($existingService.Status -eq "Running") {
        Write-Status "Stopping service..." "Info"
        try {
            Stop-Service -Name $ServiceName -Force -ErrorAction Stop
            Start-Sleep -Seconds 2
            Write-Status "Service stopped" "Success"
        } catch {
            Write-Status "Failed to stop service: $_" "Warning"
        }
    }
    
    # Remove the service
    Write-Status "Removing service from registry..." "Info"
    try {
        $null = & sc.exe delete $ServiceName
        
        if ($LASTEXITCODE -eq 0) {
            Write-Status "Service uninstalled successfully" "Success"
        } else {
            Write-Status "Failed to delete service (exit code: $LASTEXITCODE)" "Error"
            exit 1
        }
    } catch {
        Write-Status "Error uninstalling service: $_" "Error"
        exit 1
    }
}

# Start the service
function Start-ServiceCmd {
    Write-Status "Starting service '$ServiceName'..." "Info"
    
    $service = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $service) {
        Write-Status "Service '$ServiceName' not found. Install it first." "Error"
        exit 1
    }
    
    if ($service.Status -eq "Running") {
        Write-Status "Service is already running" "Warning"
        return
    }
    
    try {
        Start-Service -Name $ServiceName -ErrorAction Stop
        Write-Status "Service started successfully" "Success"
        Start-Sleep -Seconds 2
        Get-ServiceStatus
    } catch {
        Write-Status "Failed to start service: $_" "Error"
        exit 1
    }
}

# Stop the service
function Stop-ServiceCmd {
    Write-Status "Stopping service '$ServiceName'..." "Info"
    
    $service = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $service) {
        Write-Status "Service '$ServiceName' not found" "Error"
        exit 1
    }
    
    if ($service.Status -eq "Stopped") {
        Write-Status "Service is already stopped" "Warning"
        return
    }
    
    try {
        Stop-Service -Name $ServiceName -Force -ErrorAction Stop
        Write-Status "Service stopped successfully" "Success"
        Start-Sleep -Seconds 2
        Get-ServiceStatus
    } catch {
        Write-Status "Failed to stop service: $_" "Error"
        exit 1
    }
}

# Get service status
function Get-ServiceStatus {
    $service = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    
    if (-not $service) {
        Write-Status "Service '$ServiceName' not installed" "Warning"
        return
    }
    
    Write-Host "`nService Status:`n" -ForegroundColor Cyan
    Write-Host "Name: $($service.Name)"
    Write-Host "Display Name: $($service.DisplayName)"
    Write-Host "Status: $($service.Status)" -ForegroundColor $(if ($service.Status -eq "Running") { "Green" } else { "Yellow" })
    Write-Host "Startup Type: $($service.StartType)"

    try {
        $svcInfo = Get-CimInstance Win32_Service -Filter "Name = '$ServiceName'" -ErrorAction Stop
        if ($svcInfo) {
            Write-Host "Process ID: $($svcInfo.ProcessId)"
            Write-Host "Start Mode: $($svcInfo.StartMode)"
            Write-Host "Start Name: $($svcInfo.StartName)"
            Write-Host "Path Name: $($svcInfo.PathName)"
            Write-Host "State: $($svcInfo.State)"
        }
    } catch {
        Write-Status "Could not query Win32_Service details: $($_.Exception.Message)" "Warning"
    }

    try {
        $process = Get-Process -Name $ServiceName -ErrorAction SilentlyContinue
        if ($process) {
            Write-Host "Process Handle: $($process.Id)"
            Write-Host "Process Start Time: $($process.StartTime)"
            Write-Host "Process CPU Time: $($process.TotalProcessorTime)"
        } else {
            Write-Host "Process: not running"
        }
    } catch { }
    
    # Try to get additional info from registry
    try {
        $regPath = "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName"
        $regProps = Get-ItemProperty -Path $regPath -ErrorAction SilentlyContinue
        
        if ($regProps) {
            Write-Host "Image Path: $($regProps.ImagePath)"
            Write-Host "Object Name: $($regProps.ObjectName)"
        }
    } catch { }

    # Show the most recent application logs for the service source
    try {
        $logs = Get-EventLog -LogName Application -Newest 20 -ErrorAction SilentlyContinue | Where-Object { $_.Source -in @("EucAgent", "MyAgentService") }
        if ($logs) {
            Write-Host "`nRecent EuC Agent / Service Event Log entries:`n" -ForegroundColor Cyan
            foreach ($logEntry in $logs) {
                Write-Host "[$($logEntry.TimeGenerated)] [$($logEntry.EntryType)] $($logEntry.Message.Trim())"
            }
        } else {
            Write-Host "No recent 'EucAgent' or 'MyAgentService' event log entries found."
        }
    } catch {
        Write-Status "Unable to read Application event log for EuC Agent" "Warning"
    }
    
    Write-Host ""
}

# Main script execution
switch ($Action) {
    "Install" { Install-Service }
    "Uninstall" { Uninstall-Service }
    "Start" { Start-ServiceCmd }
    "Stop" { Stop-ServiceCmd }
    "Status" { Get-ServiceStatus }
    "Help" { Show-Help }
    default { Show-Help }
}
