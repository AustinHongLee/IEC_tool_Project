param(
  [switch]$Rebuild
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

  & $exe
} finally {
  Pop-Location
}
