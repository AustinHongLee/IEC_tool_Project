<#!
.SYNOPSIS
  一鍵啟動（電腦小白模式）：自動檢查 Python/.NET、建立 venv、安裝依賴、啟動後端與前端。
.PARAMETER Public
  讓後端綁 0.0.0.0 並嘗試加入防火牆規則（跨機連線）。
.PARAMETER ForceBaseUrl
  啟動前端前強制指定 BaseUrl（可略）。
#>
param(
  [switch]$Public,
  [string]$ForceBaseUrl
)

$ErrorActionPreference = 'Stop'
function Write-Info($msg){ Write-Host "[INFO] $msg" -ForegroundColor Cyan }
function Write-Warn($msg){ Write-Host "[WARN] $msg" -ForegroundColor Yellow }
function Write-Err($msg){ Write-Host "[ERROR] $msg" -ForegroundColor Red }

Push-Location "$PSScriptRoot\.."
try {
  Write-Info "檢查 .NET SDK…"
  try { dotnet --version | Out-Null } catch { Write-Err ".NET SDK 未安裝，請安裝 https://dotnet.microsoft.com/download/dotnet/8.0"; exit 1 }

  Write-Info "檢查 Python…"
  $py = (Get-Command python -ErrorAction SilentlyContinue)
  if (-not $py) { $py = (Get-Command py -ErrorAction SilentlyContinue) }
  if (-not $py) { Write-Err "未找到 Python，請安裝 Python 3.x 或安裝 py 啟動器"; exit 1 }
  $exe = $py.Source

  Write-Info "建立/更新虛擬環境…"
  if (-not (Test-Path ".venv")) { & $exe -m venv .venv }
  .\.venv\Scripts\python -m pip install --upgrade pip setuptools wheel | Out-Null
  .\.venv\Scripts\python -m pip install -e backend | Out-Null

  Write-Info "建置前端…"
  $env:KIOSK_KILL_BEFORE_BUILD = "true"
  dotnet build .\frontend\Kiosk.Wpf\Kiosk.Wpf.csproj -c Debug | Out-Null

  Write-Info "啟動後端…"
  $backendArgs = @('-NoProfile','-ExecutionPolicy','Bypass','-File',"$PSScriptRoot\backend.ps1")
  if ($Public) { $backendArgs += '-Public' }
  $backendProc = Start-Process -PassThru powershell -ArgumentList $backendArgs
  # 記錄 Backend PID 以便 stop.ps1 使用
  Set-Content -Path ".kiosk_backend.pid" -Value $backendProc.Id

  Start-Sleep -Seconds 2

  Write-Info "啟動前端…"
  if ($ForceBaseUrl) { $env:KIOSK_API_FORCE_BASE_URL = $ForceBaseUrl }
  $exe = Join-Path (Resolve-Path .) "frontend\Kiosk.Wpf\bin\Debug\net8.0-windows\Kiosk.Wpf.exe"
  if (-not (Test-Path $exe)) { throw "找不到前端執行檔：$exe（請確認建置是否成功）" }
  $frontendProc = Start-Process -PassThru -FilePath $exe
  # 記錄 Frontend PID 以便 stop.ps1 使用
  Set-Content -Path ".kiosk_frontend.pid" -Value $frontendProc.Id

  Write-Host "\n已啟動。若前端找不到後端，請在 Loading 畫面輸入正確 BaseUrl 後按「套用並重試」。" -ForegroundColor Green
}
catch {
  Write-Err $_
  exit 1
}
finally {
  Pop-Location
}
