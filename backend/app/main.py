import os
import json
import socket
import threading
import time
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from .api.routes_menu import router as menu_router
from .api.routes_orders import router as orders_router
from .api.routes_fittings import router as fittings_router
from .api.routes_auth import router as auth_router

app = FastAPI(title="Kiosk API")
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)
app.include_router(menu_router)
app.include_router(orders_router)
app.include_router(fittings_router)
app.include_router(auth_router)

@app.get("/healthz")
async def healthz():
    return {"status": "ok"}


def run():
    import uvicorn
    host = os.getenv("API_HOST", "127.0.0.1")
    port = int(os.getenv("API_PORT", "8000"))
    reload = os.getenv("API_RELOAD", "true").lower() in ("1", "true", "yes")

    # Start a lightweight UDP broadcast beacon
    # so frontends can auto-discover the API
    def _get_local_ip():
        try:
            s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
            s.connect(("8.8.8.8", 80))
            ip = s.getsockname()[0]
            s.close()
            return ip
        except Exception:
            return socket.gethostbyname(socket.gethostname())

    def _beacon_thread():
        addr = ("255.255.255.255", 37020)
        sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        sock.setsockopt(socket.SOL_SOCKET, socket.SO_BROADCAST, 1)
        sock.settimeout(1.0)
        # Resolve a friendly IP (if binding to 0.0.0.0)
        publish_ip = _get_local_ip() if host in ("0.0.0.0", "::") else host
        payload = {
            "service": "iec-tool-api",
            "host": publish_ip,
            "port": port,
            "url": f"http://{publish_ip}:{port}",
        }
        data = json.dumps(payload).encode("utf-8")
        while True:
            try:
                sock.sendto(data, addr)
                time.sleep(2.0)
            except Exception:
                time.sleep(2.0)

    t = threading.Thread(target=_beacon_thread, daemon=True)
    t.start()
    uvicorn.run("app.main:app", host=host, port=port, reload=reload)
