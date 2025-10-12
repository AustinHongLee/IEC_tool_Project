param(
  [string]$Host = $env:API_HOST,
  [int]$Port = [int]($env:API_PORT),
  [switch]$NoReload,
  [switch]$Public
)

if (-not $Host) { $Host = "127.0.0.1" }
if (-not $Port) { $Port = 8000 }

$py = (Get-Command python -ErrorAction SilentlyContinue)
if (-not $py) { $py = (Get-Command py -ErrorAction SilentlyContinue) }
if (-not $py) { Write-Error "Python not found. Please install Python 3.x or the 'py' launcher."; exit 1 }
$exe = $py.Source

Push-Location "$PSScriptRoot\.."
try {
  if (-not (Test-Path ".venv")) { & $exe -m venv .venv }
  .\.venv\Scripts\python -m pip install --upgrade pip setuptools wheel | Out-Null
  .\.venv\Scripts\python -m pip install -e backend | Out-Null

  $env:API_HOST = $Host
  $env:API_PORT = $Port
  if ($NoReload) { $env:API_RELOAD = "false" } else { $env:API_RELOAD = "true" }

  if ($Public) {
    $env:API_HOST = "0.0.0.0"
    try {
      # 開啟 Windows 防火牆埠（管理員權限才有效，失敗則忽略）
      $ruleName = "Kiosk API ($Port)"
      if (-not (Get-NetFirewallRule -DisplayName $ruleName -ErrorAction SilentlyContinue)) {
        New-NetFirewallRule -DisplayName $ruleName -Direction Inbound -Action Allow -Protocol TCP -LocalPort $Port -ErrorAction SilentlyContinue | Out-Null
      }
    } catch {}
  }

  Push-Location backend
  try {
    ..\.venv\Scripts\python -m uvicorn app.main:app --host $env:API_HOST --port $env:API_PORT $(if($env:API_RELOAD -eq "true"){"--reload"})
  } finally {
    Pop-Location
  }
} finally {
  Pop-Location
}
