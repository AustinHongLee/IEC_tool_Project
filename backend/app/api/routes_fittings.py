from fastapi import APIRouter
from pydantic import BaseModel
from typing import List, Optional
from datetime import datetime
from pathlib import Path
import csv

router = APIRouter(prefix="/fittings")


class FittingRequest(BaseModel):
    Category: str
    Std: str
    EndType: str
    DN: str
    NPS: str
    Sch: str
    Thickness: str
    Material: str
    Rating: str
    Desc: str
    Qty: int
    Site: str
    LineNum: str
    DwgNo: str
    NeededDate: Optional[datetime] = None
    Requester: str
    Priority: str


class SubmitRequest(BaseModel):
    items: List[FittingRequest]


class SubmitResponse(BaseModel):
    batch_id: str
    count: int
    export_csv: str


@router.get("/catalog")
async def get_catalog():
    return {
        "stdOptions": ["ASME", "JIS", "DIN"],
        "endTypeOptions": ["BW", "SW", "TH", "RF"]
    }


@router.post("/requests", response_model=SubmitResponse)
async def submit_requests(req: SubmitRequest):
    batch = datetime.now().strftime("%Y%m%d%H%M%S")
    out_dir = Path(__file__).resolve().parents[2] / "data"
    out_dir.mkdir(parents=True, exist_ok=True)
    csv_path = out_dir / f"fitting_requests_{batch}.csv"

    headers = [
        "Category", "Std", "EndType", "DN", "NPS", "Sch", "Thickness",
        "Material", "Rating", "Desc", "Qty", "Site", "LineNum",
        "DwgNo", "NeededDate", "Requester", "Priority"
    ]

    with csv_path.open("w", newline="", encoding="utf-8-sig") as f:
        writer = csv.DictWriter(f, fieldnames=headers)
        writer.writeheader()
        for it in req.items:
            writer.writerow({
                "Category": it.Category,
                "Std": it.Std,
                "EndType": it.EndType,
                "DN": it.DN,
                "NPS": it.NPS,
                "Sch": it.Sch,
                "Thickness": it.Thickness,
                "Material": it.Material,
                "Rating": it.Rating,
                "Desc": it.Desc,
                "Qty": it.Qty,
                "Site": it.Site,
                "LineNum": it.LineNum,
                "DwgNo": it.DwgNo,
                "NeededDate": (
                    it.NeededDate.isoformat() if it.NeededDate else ""
                ),
                "Requester": it.Requester,
                "Priority": it.Priority,
            })

    return SubmitResponse(
        batch_id=batch,
        count=len(req.items),
        export_csv=str(csv_path),
    )
