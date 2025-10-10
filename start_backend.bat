@echo off
setlocal
REM Wrapper to run the PowerShell backend starter script
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0start_backend.ps1" %*
exit /b %ERRORLEVEL%
