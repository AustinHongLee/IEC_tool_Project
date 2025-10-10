@echo off
setlocal
REM Wrapper to run the PowerShell frontend starter script
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0start_frontend.ps1" %*
exit /b %ERRORLEVEL%
