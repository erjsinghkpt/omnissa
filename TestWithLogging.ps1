#Requires -RunAsAdministrator

<#
.SYNOPSIS
    Installs, starts, and monitors the EUC Agent Service with logging
.DESCRIPTION
    This script performs a complete deployment and test cycle with debug logging
#>

param(
    [Parameter(Mandatory=$false)]
    [ValidateSet("Install", "Test", "Uninstall")]
    [string]$Action = "Test"
)

$ErrorActionPreference = "Stop"

function Write-Log {
    param([string]$Message, [ValidateSet("Info", "Error", "Success")]$Level = "Info")
    $timestamp = Get-Date -Format "HH:mm:ss"
    $color = @{ "Info" = "Cyan"; "Error" = "Red"; "Success" = "Green" }[$Level]
    Write-Host "[$timestamp] $Message" -ForegroundColor $color
}

function Install-ServiceCmd {
    Write-Log "Installing EUC Agent Service..."
    & powershell -ExecutionPolicy Bypass -File .\Install-Service.ps1 -Action Install
    if ($LASTEXITCODE -ne 0) {
        Write-Log "Installation failed" "Error"
        exit 1
    }
    Write-Log "Service installed successfully" "Success"
}

function Start-ServiceCmd {
    Write-Log "Starting EUC Agent Service..."
    & powershell -ExecutionPolicy Bypass -File .\Install-Service.ps1 -Action Start
    if ($LASTEXITCODE -ne 0) {
        Write-Log "Start failed" "Error"
        exit 1
    }
    Write-Log "Service started successfully" "Success"
    Start-Sleep -Seconds 2
}

function Get-ServiceStatus {
    Write-Log "Checking service status..."
    & powershell -ExecutionPolicy Bypass -File .\Install-Service.ps1 -Action Status
}

function Test-WithUI {
    Write-Log "Starting UI for manual testing..."
    Write-Log "The UI will show detailed [Client] and [Server] debug logs"
    Write-Log "Watch Event Viewer > Windows Logs > Application (source: EucAgent) for server-side logs"
    Write-Log ""
    
    Start-Sleep -Seconds 1
    & .\publish\UI\MyAgentUI.exe
}

function Show-EventLogs {
    Write-Log "Recent EUC Agent service logs:"
    $events = Get-EventLog -LogName Application -Source EucAgent -Newest 20 -ErrorAction SilentlyContinue
    if ($events) {
        $events | ForEach-Object {
            Write-Host "[$($_.TimeGenerated)] [$($_.EntryType)] $($_.Message)" -ForegroundColor Cyan
        }
    } else {
        Write-Log "No event logs found for EucAgent" "Error"
    }
}

# Main execution
try {
    switch ($Action) {
        "Install" {
            Install-ServiceCmd
            Start-ServiceCmd
            Get-ServiceStatus
            Write-Log "Installation complete! Run with -Action Test to test" "Success"
        }
        "Test" {
            Get-ServiceStatus
            Show-EventLogs
            Write-Log ""
            Write-Log "=== TESTING WITH DEBUG LOGGING ===" "Info"
            Write-Log "The console will show [Client] debug logs from PipeClient" "Info"
            Write-Log "Event Viewer will show [HandleClient], [ReadMessage], [WriteMessage] logs" "Info"
            Write-Log ""
            Test-WithUI
        }
        "Uninstall" {
            Write-Log "Stopping service..."
            & powershell -ExecutionPolicy Bypass -File .\Install-Service.ps1 -Action Stop -ErrorAction SilentlyContinue
            Start-Sleep -Seconds 1
            Write-Log "Uninstalling service..."
            & powershell -ExecutionPolicy Bypass -File .\Install-Service.ps1 -Action Uninstall
            Write-Log "Service uninstalled" "Success"
        }
    }
}
catch {
    Write-Log "Error: $_" "Error"
    exit 1
}
