from fastapi import APIRouter

router = APIRouter()


@router.get("/menu")
async def get_menu():
    return [
        {"name": "美式咖啡", "price": 60, "quantity": 0},
        {"name": "拿鐵", "price": 80, "quantity": 0},
        {"name": "抹茶拿鐵", "price": 90, "quantity": 0},
    ]
