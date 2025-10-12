<#!
.SYNOPSIS
  停止 beginner.ps1 啟動的後端與前端（透過 PID 檔）。
#>

$ErrorActionPreference = 'SilentlyContinue'

Push-Location "$PSScriptRoot\.."
try {
  function Stop-ByPidFile($file, $name) {
    if (Test-Path $file) {
      $procId = Get-Content $file | Select-Object -First 1
      if ($procId) {
        Write-Host "Stopping $name (PID=$procId)…"
        Stop-Process -Id $procId -Force -ErrorAction SilentlyContinue
      }
      Remove-Item $file -Force -ErrorAction SilentlyContinue
    }
  }

  Stop-ByPidFile ".kiosk_frontend.pid" "Frontend"
  Stop-ByPidFile ".kiosk_backend.pid" "Backend"
}
finally {
  Pop-Location
}
