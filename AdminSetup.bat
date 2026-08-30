@echo off
REM Run PowerShell scripts with admin privileges
powershell -NoExit -ExecutionPolicy Bypass -File Install-Service.ps1 -Action Install
pause
powershell -NoExit -ExecutionPolicy Bypass -File Install-Service.ps1 -Action Start
pause
powershell -NoExit -ExecutionPolicy Bypass -File Install-Service.ps1 -Action Status
