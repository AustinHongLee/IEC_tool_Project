@echo off
setlocal
set PSARGS=
if not "%~1"=="" set PSARGS=%*
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0\beginner.ps1" %PSARGS%
