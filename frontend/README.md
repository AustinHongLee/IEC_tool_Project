# Frontend (WPF)

需要 .NET SDK 8+。

```powershell
# 還原與建置
msbuild /t:restore
msbuild /t:build

# 執行
.dotnet\dotnet run --project ./frontend/Kiosk.Wpf/Kiosk.Wpf.csproj
```
