@echo off
setlocal
REM Start backend and frontend in separate PowerShell windows
start "IEC Backend" powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0start_backend.ps1"
REM Give backend a head start
timeout /t 2 >nul
start "IEC Frontend" powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0start_frontend.ps1"
exit /b 0
