from fastapi import FastAPI
from .api.routes_menu import router as menu_router
from .api.routes_orders import router as orders_router
from .api.routes_fittings import router as fittings_router
from .api.routes_auth import router as auth_router

app = FastAPI(title="Kiosk API")
app.include_router(menu_router)
app.include_router(orders_router)
app.include_router(fittings_router)
app.include_router(auth_router)


def run():
    import uvicorn
    uvicorn.run("app.main:app", host="127.0.0.1", port=8000, reload=True)
