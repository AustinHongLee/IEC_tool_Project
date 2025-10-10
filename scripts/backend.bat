@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0backend.ps1" %*
exit /b %ERRORLEVEL%
