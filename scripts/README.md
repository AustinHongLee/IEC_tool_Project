# Scripts

- backend.ps1 / backend.bat: 啟動或準備後端
- frontend.ps1 / frontend.bat: 啟動前端
- all.bat: 一次啟動前後端（開兩個視窗）

## 電腦小白一鍵啟動

- beginner.ps1：一鍵啟動，會自動建立 venv、安裝後端依賴、建置前端、啟動後端與前端。
	- 參數：
		- `-Public`：後端綁定 0.0.0.0 並嘗試新增防火牆規則（跨機連線）
		- `-ForceBaseUrl <url>`：在啟動前端前強制指定 BaseUrl（可選）
- stop.ps1：停止由 beginner.ps1 啟動的後端與前端。

放在 scripts/ 以保持專案根目錄乾淨。
