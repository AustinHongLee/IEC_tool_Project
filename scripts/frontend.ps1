param(
  [switch]$Rebuild,
  [string]$BaseUrl
)

Push-Location "$PSScriptRoot\.."
try {
  if ($Rebuild) {
    dotnet build .\frontend\Kiosk.Wpf\Kiosk.Wpf.csproj -c Debug
  }

  $exe = Join-Path (Resolve-Path .) "frontend\Kiosk.Wpf\bin\Debug\net8.0-windows\Kiosk.Wpf.exe"
  if (-not (Test-Path $exe)) {
    dotnet build .\frontend\Kiosk.Wpf\Kiosk.Wpf.csproj -c Debug
  }

  if ($BaseUrl) {
    Write-Host "[frontend.ps1] Using BaseUrl from parameter: $BaseUrl"
    $env:KIOSK_API_BASE_URL = $BaseUrl
  }

  & $exe
} finally {
  Pop-Location
}
