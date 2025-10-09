# Frontend — Kiosk.Wpf (Material 3)

WPF (.NET 8) 應用，採用 MaterialDesignThemes v5（MD3）。已整合全域 iOS 風格按鈕與輸入框樣式，並將圖片資產（logo 與 app.ico）打包為 WPF 資源。

## 建置與執行

```powershell
dotnet build .\Kiosk.Wpf\Kiosk.Wpf.csproj -c Debug
dotnet run --project .\Kiosk.Wpf\Kiosk.Wpf.csproj
```

或在 VS Code 使用工作：dotnet-build-wpf（建置）。

## 主題與全域樣式

`App.xaml` 已設定：
- BundledTheme：Light + Primary=Blue（MD3）
- 全域 `TextBlock` 前景改為主題藍（PrimaryHueMidBrush）
- 輸入元件統一高度、Padding、對齊
- 自訂樣式鍵：`AppFilledButton`、`AppTonalButton`、`AppOutlinedButton`、`AppTextField`、`AppPasswordField`

用法：
```xml
<Button Style="{StaticResource AppFilledButton}" Content="送出" />
<TextBox Style="{StaticResource AppTextField}" Tag="輸入內容" />
<PasswordBox Style="{StaticResource AppPasswordField}" Tag="輸入密碼"
						 utils:PasswordBoxHelper.BindPassword="True"
						 utils:PasswordBoxHelper.BoundPassword="{Binding Password, Mode=TwoWay}}" />
```

注意：WPF 無內建 PlaceholderText，請使用 `Tag` 或 `HintAssist.Hint`。

## 圖片與圖示

- 放置路徑：`Kiosk.Wpf/Assets/Images/`
- 應用程式/視窗 Icon：`Assets/Images/app.ico`（已在 csproj 與 MainWindow 指定）
- 介面 Logo：`Assets/Images/logo.png`（已在 MainShell 使用）
- Pack URI：`pack://application:,,,/Kiosk.Wpf;component/Assets/Images/logo.png`

### 由 PNG 產生 ICO

工具：`Kiosk.Wpf/tools/png_to_ico.py`

```powershell
& ..\backend\.venv\Scripts\python.exe .\Kiosk.Wpf\tools\png_to_ico.py ^
	.\Kiosk.Wpf\Assets\Images\logo.png ^
	.\Kiosk.Wpf\Assets\Images\app.ico
```

輸出為 16〜256px 多尺寸 ICO，適用於標題列與工作列。

## API BaseUrl 設定

解析順序：
1) 環境變數 `KIOSK_API_BASE_URL`
2) `appsettings.Development.json`（執行目錄或 AppBase）
3) 預設 `http://127.0.0.1:8000`

## 疑難排解

- 編譯中出現檔案鎖定：請關閉正在執行的 `Kiosk.Wpf.exe`。
- 無法連線後端：先啟動 FastAPI，或設定 `KIOSK_API_BASE_URL` 指向正確位址。
- 輸入框對齊：可在個別頁面覆寫 Padding 或 MinHeight，以符合視覺需求。
