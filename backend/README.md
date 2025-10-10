# Backend (FastAPI)

開發方式：

```powershell
# 建立虛擬環境
python -m venv .venv
.\.venv\Scripts\Activate.ps1

# 安裝依賴
pip install fastapi uvicorn[standard] pydantic

# 啟動服務
uvicorn app.main:app --reload --host 127.0.0.1 --port 8000
```
