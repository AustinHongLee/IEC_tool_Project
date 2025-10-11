# IEC Tool Project — WPF (Material 3) + FastAPI

這是一個前後端分離的 Windows 桌面應用：
- 前端：C# WPF (.NET 8)、MaterialDesignThemes v5（使用 MD3）
- 後端：Python FastAPI（Uvicorn）

## 目錄結構

- `frontend/Kiosk.Wpf/` WPF 專案
	- `Assets/Images/` 放置圖片資產（logo.png、app.ico 等）
	- `tools/png_to_ico.py` PNG 轉多尺寸 ICO 的小工具
- `backend/app/` FastAPI 應用
- `.vscode/` 啟動/工作設定（可選）
- `scripts/` 啟動腳本（集中管理）

## 需求
- Windows 10/11
- .NET SDK 8+
- Python 3.10+

## 快速開始

【極速上手（電腦小白模式）】

- 直接雙擊 `scripts/beginner.bat`（或在 PowerShell 執行 `./scripts/beginner.ps1`）
	- 會自動：建立 `.venv` → 安裝後端套件 → 建置前端 → 啟動後端與前端
	- 可選參數：
		- `-Public` 後端綁 0.0.0.0（跨機連線），並嘗試加入防火牆規則
		- `-ForceBaseUrl http://127.0.0.1:8000` 在啟動前端前強制指定 BaseUrl（擁有最高優先序）
	- 停止：雙擊 `scripts/stop.bat` 或 PowerShell 執行 `./scripts/stop.ps1`

若要自行逐步操作，請依下方步驟：

1) 後端（首次）
```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -e ./backend
pip install fastapi uvicorn[standard]
```

2) 啟動後端
```powershell
uvicorn app.main:app --host 127.0.0.1 --port 8000 --reload
```

3) 前端建置與執行
```powershell
dotnet build .\frontend\Kiosk.Wpf\Kiosk.Wpf.csproj -c Debug
dotnet run --project .\frontend\Kiosk.Wpf\Kiosk.Wpf.csproj
```

## 前端主題與全域樣式（MD3 + iOS 風格）

App.xaml 已定義以下全域樣式鍵，供所有頁面共用：
- `AppFilledButton`：實心主色按鈕（藍底白字）
- `AppTonalButton`：淺藍底主題色文字
- `AppOutlinedButton`：透明底藍色描邊
- `AppTextField`：圓角文字框（MinHeight=40、Padding 已做右移、Hover 陰影、Focus 主色高亮、Tag 為 placeholder）
- `AppPasswordField`：圓角密碼框（同上，支援 Tag placeholder 與 PasswordBoxHelper 雙向綁定）

使用方式（XAML）：
```xml
<Button Style="{StaticResource AppFilledButton}" Content="登入" />
<TextBox Style="{StaticResource AppTextField}" Tag="輸入帳號" />
<PasswordBox Style="{StaticResource AppPasswordField}" Tag="輸入密碼"
						 utils:PasswordBoxHelper.BindPassword="True"
						 utils:PasswordBoxHelper.BoundPassword="{Binding Password, Mode=TwoWay}" />
```

提示：WPF 原生沒有 `PlaceholderText`，可使用 `Tag` 或 MaterialDesign 的 `HintAssist.Hint` 實現占位提示。

## 圖片與圖示

- 請將圖片放於：`frontend/Kiosk.Wpf/Assets/Images/`
- 應用程式與視窗 Icon：`Assets/Images/app.ico`（已在 csproj 與 MainWindow 指定）
- 介面左上角 Logo：`Assets/Images/logo.png`（已放於 MainShell 的頂部列）
- Pack URI 範例：
```xml
Source="pack://application:,,,/Kiosk.Wpf;component/Assets/Images/logo.png"
```

### PNG 轉 ICO（多尺寸）
```powershell
# 需要 Pillow（已於後端 venv 安裝）
& .\backend\.venv\Scripts\python.exe .\frontend\Kiosk.Wpf\tools\png_to_ico.py ^
	.\frontend\Kiosk.Wpf\Assets\Images\logo.png ^
	.\frontend\Kiosk.Wpf\Assets\Images\app.ico
```
工具會輸出 16〜256px 多尺寸 ICO，適合 Windows 標題列與工作列顯示。

## 後端 API（示例）
- GET `http://127.0.0.1:8000/menu`
- POST `http://127.0.0.1:8000/orders`
- POST `http://127.0.0.1:8000/auth/login`

## 設定（BaseUrl）

前端 API BaseUrl 解析順序：
1) 環境變數 `KIOSK_API_FORCE_BASE_URL`（最高優先序，用於強制覆寫）
2) 上次成功的 BaseUrl（自動記憶於 LocalAppData）
3) 自動發現（UDP 廣播多伺服器收集，取最佳）
4) 環境變數 `KIOSK_API_BASE_URL`
5) `appsettings.Development.json`（支援在輸出目錄或 AppBase 目錄）
6) 預設 `http://127.0.0.1:8000`

其他相關設定（於 `frontend/Kiosk.Wpf/appsettings.Development.json` 調整）：
- `Api.RetryCount`、`Api.RetryDelayMs`、`Api.DiscoveryTimeoutMs`
- `Api.LocalCandidates`：本機常見候選（例如 `http://127.0.0.1:8000`、`http://localhost:8000`）

前端提供「設定」頁：可查看/切換伺服器、重新掃描廣播、套用/清除覆寫、清除快取的最後已知 BaseUrl 等。

## 疑難排解

- 無法建置：如果 `Kiosk.Wpf.exe` 正在執行，請先關閉再建置（避免檔案鎖定）。
- 後端連線被拒：請確認 FastAPI 已啟動且 BaseUrl 指向正確位置；也可先設 `KIOSK_API_BASE_URL`。
- 文字框位移：本專案已全域統一 MinHeight 與 Padding；若個別頁面仍有位移，可局部覆寫 Padding。

---

如需 CI/CD（GitHub Actions）或安裝套件（MSIX/Setup）範本，我可以再幫你加上對應工作流程與指引。

## Fittings 字典與自動計算（新）

- GET `/fittings/dictionary`
	- 回傳可選清單（Std/EndType/DN/NPS/Sch、Materials/Ratings/Sites）以及類別選項：
		- `fittingCategories`: Elbow/Tee/Reducer/Flange…
		- `elbow_angles`、`elbow_radius`
		- `tee_types`、`reducer_types`、`flange_types`
	- 資料來源：`backend/app/config/fittings_config.json`（可自行維護或經由 API 更新）

- PUT `/fittings/dictionary`
	- 可部分更新任一區段（例如 materials、ratings、sites 或 thickness_table 等），變更會寫回 `backend/app/config/fittings_config.json`。

- POST `/fittings/compute`
	- 請求：`{ nps, sch }`（sch 支援別名 STD/XS/XXS）
	- 回應：`{ thickness, dn }`

前端流程：
- 啟動時先載入本地預設，接著呼叫 GET `/fittings/dictionary` 覆蓋為後端清單。
- 使用者變更 NPS 或 Sch 時，呼叫 POST `/fittings/compute` 取得 thickness（與 DN），若後端沒有對應或暫時不可用則退回本地查表。

CSV 匯出：
- 已加入類別相關欄位（例如 ElbowAngle/ElbowRadius、TeeType/ReducerType/FlangeType），以及 Tee/Reducer 的支線尺寸：OutletDN/OutletNPS/OutletSch/OutletThickness。

## Fittings 頁面 UI（新：精簡 3 步驟 + 購物車獨立視窗）

- 三步驟精簡流程（Wizard）：
	1) Step 1 選擇 Category（Elbow/Tee/Reducer/Flange…）
	2) Step 2 選擇對應的 Type（例如 Elbow 的 Angle/Radius、TeeType、ReducerType、FlangeType）
	3) Step 3 填寫詳細欄位（General/Size/Category/Other），含 DN↔NPS 連動、Sch→厚度自動計算、Tee/Reducer 的 Outlet 欄位

- 購物車移到獨立視窗：
	- 主頁面右下角提供「開啟購物車」按鈕，點擊後以新視窗顯示清單，主頁面不再被表格擠壓。
	- 視窗共用同一 ViewModel，清單與主頁面同步。
	- 後續可在該視窗擴充「匯出 CSV / 刪除 / 清空」等功能（已預留 `ExportCartCommand` 綁定位置）。

檔案對照：
- `frontend/Kiosk.Wpf/Pages/FittingsRequestPage.xaml`：步驟佈局與「開啟購物車」按鈕
- `frontend/Kiosk.Wpf/Windows/CartWindow.xaml`：購物車視窗（DataGrid）
- `frontend/Kiosk.Wpf/ViewModels/FittingsRequestViewModel.cs`：`OpenCartCommand`、Step 導覽與驗證、字典與厚度計算

## 一鍵啟動（給同事用，免 VS Code）

1) 啟動後端（首次會自動建立 .venv 並安裝套件）

```powershell
./scripts/backend.ps1
```

可選參數：
- 指定主機/埠：

```powershell
$env:API_HOST = "0.0.0.0"; $env:API_PORT = 9000; ./scripts/backend.ps1
```

- 關閉熱重載（更省資源）：

```powershell
./scripts/backend.ps1 -NoReload
```

2) 啟動前端

```powershell
./scripts/frontend.ps1
```

找不到 EXE 時會自動建置；或用 `-Rebuild` 強制重建：

```powershell
./scripts/frontend.ps1 -Rebuild
```

或 Windows 檔案總管直接雙擊（位於 scripts/）：
- `scripts/backend.bat`（啟動後端）
- `scripts/frontend.bat`（啟動前端）
- `scripts/all.bat`（同時開兩個視窗啟動後端+前端）

## 設定與相容性

- 前端 API BaseUrl：`frontend/Kiosk.Wpf/appsettings.Development.json`（預設 http://127.0.0.1:8000）。
- 後端環境變數：`API_HOST`、`API_PORT`、`API_RELOAD`（已支援以環境變數覆寫）。
- VS Code 使用工作區的 `.venv`（可攜），啟動前會自動安裝套件。
- 若電腦沒有 `python` 指令但有 `py` 啟動器，也可自動使用。

### 局域網自動發現（LAN Service Discovery）

- 後端在啟動時，會每 2 秒透過 UDP 廣播通告自身位址與埠（port 37020，payload 包含 service/host/port）。
- 前端在啟動時，會短暫（預設 2 秒）聆聽廣播，若收到 `service=iec-tool-api`，即自動把 BaseUrl 設為 `host:port`（僅限本次行程）。
- 建議多機使用時，後端以 `API_HOST=0.0.0.0` 方式啟動，並確認 Windows 防火牆允許 Python 的入站連線以及 UDP 廣播。
- 若網段禁止廣播或跨子網，前端會退回既有設定（環境變數或 appsettings）。

後端也提供輕量健康檢查：`GET /healthz`，前端在 Loading 畫面會進行健康檢查與自動重試，若失敗可在畫面上輸入 BaseUrl 手動覆寫。

## 常見問題（給電腦小白）

- 沒裝 Python：請安裝 Python 3.x 或從 Microsoft Store 啟用 Python/py；再執行腳本即可。
- 公司代理導致 pip 下載失敗：請先建立 `.venv`，再設定內部 PyPI 鏡像（IT 可提供）後重新執行。
- 8000 埠被占用：改 `API_PORT` 或把前端 BaseUrl 改成對應埠。
- 看到「權限」或「腳本執行被封鎖」：用系統管理員 PowerShell 執行 `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned` 後再試。

## 上傳到 GitHub（推送到遠端倉庫）

目標遠端：`https://github.com/AustinHongLee/IEC_tool_Project.git`

1) 安裝 Git（若尚未安裝）
	- 方式一：從官網安裝 https://git-scm.com/download/win
	- 方式二（可選）：使用 Windows 套件管理

```powershell
winget install --id Git.Git -e --source winget
```

2) 初始化並推送（首次）

```powershell
cd C:\Users\USER\Downloads\IEC_tool_Project-main
git init
git checkout -b main
git add .
git commit -m "chore: initial import (WPF+FastAPI) with scripts and beginner launcher"
git remote add origin https://github.com/AustinHongLee/IEC_tool_Project.git
git push -u origin main
```

若遠端非空（已有提交），可先嘗試：

```powershell
git fetch origin
git pull --rebase origin main
git push -u origin main
```

或由你確認後採用強制推送（請謹慎）：

```powershell
git push -u origin main --force-with-lease
```
