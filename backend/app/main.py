import os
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


def run():
    import uvicorn
    host = os.getenv("API_HOST", "127.0.0.1")
    port = int(os.getenv("API_PORT", "8000"))
    reload = os.getenv("API_RELOAD", "true").lower() in ("1", "true", "yes")
    uvicorn.run("app.main:app", host=host, port=port, reload=reload)
