from fastapi import APIRouter
from pydantic import BaseModel
from typing import List

router = APIRouter()


class OrderItem(BaseModel):
    name: str
    quantity: int


class CreateOrderRequest(BaseModel):
    items: List[OrderItem]


class CreateOrderResponse(BaseModel):
    order_id: str
    total: float


@router.post("/orders", response_model=CreateOrderResponse)
async def create_order(req: CreateOrderRequest):
    PRICE_TABLE = {
        "美式咖啡": 60.0,
        "拿鐵": 80.0,
        "抹茶拿鐵": 90.0,
    }
    total = 0.0
    for item in req.items:
        price = PRICE_TABLE.get(item.name, 0.0)
        total += price * item.quantity
    return CreateOrderResponse(order_id="ORD-0001", total=total)
