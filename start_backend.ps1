param(
    [string]$Host = $env:API_HOST, 
    [int]$Port = [int]($env:API_PORT),
    [switch]$NoReload
)

if (-not $Host) { $Host = "127.0.0.1" }
if (-not $Port) { $Port = 8000 }

# Ensure Python exists (python or py)
$py = (Get-Command python -ErrorAction SilentlyContinue)
if (-not $py) { $py = (Get-Command py -ErrorAction SilentlyContinue) }
if (-not $py) { Write-Error "Python not found. Please install Python 3.x or the 'py' launcher."; exit 1 }
$exe = $py.Source

# Create venv if missing
if (-not (Test-Path ".venv")) {
  & $exe -m venv .venv
}

# Install/upgrade backend deps
.\.venv\Scripts\python -m pip install --upgrade pip setuptools wheel | Out-Null
.\.venv\Scripts\python -m pip install -e backend | Out-Null

# Run uvicorn with env-controlled host/port/reload
$env:API_HOST = $Host
$env:API_PORT = $Port
if ($NoReload) { $env:API_RELOAD = "false" } else { $env:API_RELOAD = "true" }

Push-Location backend
try {
  .\..\.venv\Scripts\python -m uvicorn app.main:app --host $env:API_HOST --port $env:API_PORT $(if($env:API_RELOAD -eq "true"){"--reload"})
} finally {
  Pop-Location
}
