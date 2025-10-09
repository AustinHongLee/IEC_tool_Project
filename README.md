# WPF + FastAPI 最小骨架

這個專案提供一個最小可跑的前後端架構：
- 前端：C# WPF (.NET 8)
- 後端：Python FastAPI (uvicorn)

## 資料夾結構

- `frontend/Kiosk.Wpf/` WPF 專案
- `backend/app/` FastAPI 應用
- `.vscode/launch.json` 一鍵同時啟動前後端（複合啟動）

## 需求
- Windows、.NET SDK 8 或以上
- Python 3.10+ 並可使用 venv

## 第一次安裝

```powershell
# 建立並啟用虛擬環境（建議）
$env:VIRTUAL_ENV=""; python -m venv .venv
.\.venv\Scripts\Activate.ps1

# 安裝後端依賴
pip install -e ./backend
pip install fastapi uvicorn[standard] pydantic

# 第一次建置前端
msbuild /t:restore
```

## 啟動

在 VS Code 的「執行與偵錯」選擇「Run Frontend + Backend」即可。
或手動：

```powershell
# 後端（在 backend 資料夾）
uvicorn app.main:app --host 127.0.0.1 --port 8000 --reload

# 前端（專案根目錄）
dotnet run --project ./frontend/Kiosk.Wpf/Kiosk.Wpf.csproj
```

## API
- GET `http://127.0.0.1:8000/menu` 取得三筆飲品
- POST `http://127.0.0.1:8000/orders` 建立訂單，回傳 `order_id` 與 `total`
