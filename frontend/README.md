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
			 utils:PasswordBoxHelper.BoundPassword="{Binding Password, Mode=TwoWay}" />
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

解析順序（已支援自動化）：
-1) `KIOSK_API_FORCE_BASE_URL`（UI 覆寫，Loading 畫面可直接輸入）
-0.5) 上次成功的 BaseUrl（儲存在使用者目錄 LocalApplicationData/Kiosk.Wpf/config.json）
0) 自動發現（UDP 廣播，由後端定期送出 beacon，約 0.8s 內嘗試一次）
1) 環境變數 `KIOSK_API_BASE_URL`
2) `appsettings.Development.json`（執行目錄或 AppBase）
3) 預設 `http://127.0.0.1:8000`

覆寫方式：
- 直接用 PowerShell 設定（當前視窗有效）：
	```powershell
	$env:KIOSK_API_BASE_URL = "http://127.0.0.1:8000"
	```
- 使用 scripts/frontend.ps1 啟動並指定：
	```powershell
	.\scripts\frontend.ps1 -BaseUrl "http://127.0.0.1:8000"
	```

檢查目前生效的設定：
- 執行輸出資料夾中是否有 `appsettings.Development.json`：`frontend/Kiosk.Wpf/bin/Debug/net8.0-windows/`
- 環境變數是否設定：`[Environment]::GetEnvironmentVariable("KIOSK_API_BASE_URL", "Process")`

## 疑難排解

- 編譯中出現檔案鎖定：請關閉正在執行的 `Kiosk.Wpf.exe`。
- 無法連線後端：
	- 先啟動 FastAPI（預設 127.0.0.1:8000）。
	- 若要啟用自動發現，請確保後端已啟動（它會廣播 37020 埠的 beacon）。
	- 若後端綁在 0.0.0.0 或其他主機，請用實際 IP（例如 `http://192.168.0.10:8000`）。
	- 用 `-BaseUrl` 或環境變數覆寫，避免改動檔案。
	- 也可以在 Loading 畫面直接輸入 BaseUrl 並「套用並重試」。
- 輸入框對齊：可在個別頁面覆寫 Padding 或 MinHeight，以符合視覺需求。

## Fittings 畫面拆分（Step 1/2/3）

- 新頁面：
	- `Pages/Fittings/FittingsShellPage.xaml`：流程殼層（Frame 依 Step 導向）
	- `Pages/Fittings/FittingsCategoryPage.xaml`：Step 1 類別
	- `Pages/Fittings/FittingsTypePage.xaml`：Step 2 型式
	- `Pages/Fittings/FittingsDetailsPage.xaml`：Step 3 明細（含唯讀型式摘要 + Other 區塊 + 底部指令列）
- 進入方式：於 `MainShell` 左側選單點「管配件需求」，導向殼層頁。
- 狀態共享：三個步驟共用同一個 `FittingsRequestViewModel` 實例，購物車與欄位狀態不會丟失。
