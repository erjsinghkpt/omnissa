# EUC Agent Build and Publish Script
# Compiles and publishes the service and UI applications for deployment

param(
    [ValidateSet("Release", "Debug")]
    [string]$Configuration = "Release",

    [string]$Version = "",
    
    [string]$OutputPath = (Join-Path (Split-Path -Path $script:MyInvocation.MyCommand.Path -Parent) "publish")
)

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

function Test-DotNet {
    try {
        $version = dotnet --version
        Write-Status "Found .NET SDK: $version" "Success"
        return $true
    } catch {
        Write-Status ".NET SDK not found. Please install .NET 10.0 SDK or later" "Error"
        return $false
    }
}

function Stop-ServiceForPublish {
    $serviceName = "MyAgentService"
    $service = Get-Service -Name $serviceName -ErrorAction SilentlyContinue

    if (-not $service -or $service.Status -ne "Running") {
        return $false
    }

    Write-Status "Stopping $serviceName temporarily so published files can be replaced..." "Warning"
    try {
        Stop-Service -Name $serviceName -Force -ErrorAction Stop
        $service.WaitForStatus("Stopped", [TimeSpan]::FromSeconds(30))
        return $true
    }
    catch {
        Write-Status "Could not stop $serviceName. Run this script from an elevated PowerShell session: $($_.Exception.Message)" "Error"
        exit 1
    }
}

function Start-ServiceAfterPublish {
    param([bool]$WasRunning)

    if (-not $WasRunning) {
        return
    }

    Write-Status "Starting $ServiceName after publishing..." "Info"
    try {
        Start-Service -Name $ServiceName -ErrorAction Stop
    }
    catch {
        Write-Status "Published successfully, but could not restart ${ServiceName}: $($_.Exception.Message)" "Warning"
    }
}

function Get-AutoVersion {
    param(
        [string]$ExplicitVersion = ""
    )

    $scriptPath = Split-Path -Path $script:MyInvocation.MyCommand.Path -Parent
    $versionFile = Join-Path $scriptPath "build-version.json"

    if (-not (Test-Path $versionFile)) {
        $initialState = [ordered]@{
            Major = 1
            Minor = 0
            Patch = 0
            Build = 0
        }

        $initialState | ConvertTo-Json | Out-File -FilePath $versionFile -Encoding UTF8
    }

    if (-not [string]::IsNullOrWhiteSpace($ExplicitVersion)) {
        return $ExplicitVersion
    }

    try {
        $state = Get-Content -Path $versionFile -Raw | ConvertFrom-Json
    }
    catch {
        Write-Status "Could not read build-version.json. Resetting build counter." "Warning"
        $state = [pscustomobject]@{
            Major = 1
            Minor = 0
            Patch = 0
            Build = 0
        }
    }

    $newBuild = [int]$state.Build + 1
    $state.Major = [int]$state.Major
    $state.Minor = [int]$state.Minor
    $state.Patch = [int]$state.Patch
    $state.Build = $newBuild

    $state | ConvertTo-Json | Out-File -FilePath $versionFile -Encoding UTF8

    return "$($state.Major).$($state.Minor).$($state.Patch).$($state.Build)"
}

# Main build process
$scriptPath = Split-Path -Path $script:MyInvocation.MyCommand.Path -Parent
$ServiceName = "MyAgentService"
$slnPath = Join-Path $scriptPath "RedisConnector.slnx"
$Version = Get-AutoVersion -ExplicitVersion $Version

$versionInfoPath = Join-Path $scriptPath "VersionInfo.cs"
$versionInfoContent = @"
using System.Reflection;

[assembly: AssemblyVersion("$Version")]
[assembly: AssemblyFileVersion("$Version")]
[assembly: AssemblyInformationalVersion("$Version")]
"@
Set-Content -Path $versionInfoPath -Value $versionInfoContent -Encoding UTF8
Write-Status "Generated version metadata: $Version" "Success"

Write-Host @"
╔════════════════════════════════════════════════════════════════╗
║      EUC Agent - Build and Publish Script                      ║
║                                                                ║
║  Configuration: $Configuration`
║  Version:       $Version`
║  Output Path:   $OutputPath`
╚════════════════════════════════════════════════════════════════╝
"@

# Check .NET SDK availability
Write-Status "Checking .NET SDK..." "Info"
if (-not (Test-DotNet)) {
    exit 1
}

# Clean previous builds
Write-Status "Cleaning previous builds..." "Info"
try {
    dotnet clean $slnPath -c $Configuration --nologo --verbosity quiet 2>&1 | Out-Null
    Write-Status "Clean completed" "Success"
} catch {
    Write-Status "Warning during clean: $_" "Warning"
}

# Restore NuGet packages
Write-Status "Restoring NuGet packages..." "Info"
try {
    dotnet restore $slnPath --nologo 2>&1 | Out-Null
    Write-Status "Packages restored successfully" "Success"
} catch {
    Write-Status "Failed to restore packages: $_" "Error"
    exit 1
}

# Build solution
Write-Status "Building solution..." "Info"
try {
    $buildOutput = dotnet build $slnPath -c $Configuration --nologo
    if ($LASTEXITCODE -ne 0) {
        Write-Status "Build failed" "Error"
        Write-Host $buildOutput
        exit 1
    }
    Write-Status "Build completed successfully" "Success"
} catch {
    Write-Status "Build error: $_" "Error"
    exit 1
}

# Publish Service
Write-Status "Publishing MyAgentService..." "Info"
$serviceWasRunning = Stop-ServiceForPublish
try {
    $servicePubPath = Join-Path $OutputPath "Service"

    $publishOutput = dotnet publish (Join-Path $scriptPath "RedisConnector\RedisConnector.csproj") `
        -c $Configuration `
        -p:Version=$Version `
        -o $servicePubPath `
        --self-contained=false `
        --nologo 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Status "MyAgentService published to: $servicePubPath" "Success"
    } else {
        Write-Status "Failed to publish MyAgentService" "Error"
        Write-Host ($publishOutput | Out-String)
        Start-ServiceAfterPublish -WasRunning $serviceWasRunning
        exit 1
    }
} catch {
    Write-Status "Publish error: $_" "Error"
    Start-ServiceAfterPublish -WasRunning $serviceWasRunning
    exit 1
}

# Publish UI
Write-Status "Publishing MyAgentUI..." "Info"
try {
    $uiPubPath = Join-Path $OutputPath "UI"
    
    $publishOutput = dotnet publish (Join-Path $scriptPath "MyAgentUI\MyAgentUI.csproj") `
        -c $Configuration `
        -p:Version=$Version `
        -o $uiPubPath `
        --self-contained=false `
        --nologo 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Status "MyAgentUI published to: $uiPubPath" "Success"
    } else {
        Write-Status "Failed to publish MyAgentUI" "Error"
        Write-Host ($publishOutput | Out-String)
        Start-ServiceAfterPublish -WasRunning $serviceWasRunning
        exit 1
    }
} catch {
    Write-Status "Publish error: $_" "Error"
    Start-ServiceAfterPublish -WasRunning $serviceWasRunning
    exit 1
}

Start-ServiceAfterPublish -WasRunning $serviceWasRunning

# Create deployment package info
Write-Status "Creating deployment configuration..." "Info"
try {
    $deploymentInfo = @{
        Version = $Version
        BuildDate = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
        Configuration = $Configuration
        ServicePath = Join-Path $OutputPath "Service"
        UIPath = Join-Path $OutputPath "UI"
        DotNetRequirement = "10.0 or later"
        ServiceExecutable = Join-Path $OutputPath "Service\MyAgentService.exe"
        UIExecutable = Join-Path $OutputPath "UI\MyAgentUI.exe"
    }
    
    $deploymentInfo | ConvertTo-Json | Out-File -FilePath (Join-Path $OutputPath "deployment.json") -Encoding UTF8
    Write-Status "Deployment info saved" "Success"
} catch {
    Write-Status "Warning: Could not create deployment info" "Warning"
}

# Display summary
Write-Host "`n" + ("=" * 64)
Write-Host "BUILD SUMMARY" -ForegroundColor Green
Write-Host ("=" * 64)
Write-Host "Configuration:    $Configuration"
Write-Host "Version:          $Version"
Write-Host "Output Path:      $OutputPath"
Write-Host "Service Binary:   $(Join-Path $OutputPath "Service\MyAgentService.exe")"
Write-Host "UI Binary:        $(Join-Path $OutputPath "UI\MyAgentUI.exe")"
Write-Host ""
Write-Host "Next steps:"
Write-Host "  1. Install service: .\Install-Service.ps1 -Action Install"
Write-Host "  2. Start service:   .\Install-Service.ps1 -Action Start"
Write-Host "  3. Run UI:          .\publish\UI\MyAgentUI.exe"
Write-Host ""

Write-Status "Build and publish completed successfully!" "Success"
