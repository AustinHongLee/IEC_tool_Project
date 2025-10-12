@echo off
setlocal
start "IEC Backend" powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0backend.ps1"
timeout /t 2 >nul
start "IEC Frontend" powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0frontend.ps1"
exit /b 0
