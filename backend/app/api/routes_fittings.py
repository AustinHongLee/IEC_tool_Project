from fastapi import APIRouter, HTTPException
from pydantic import BaseModel
from typing import List, Optional, Dict
from datetime import datetime
from pathlib import Path
import csv
import json

router = APIRouter(prefix="/fittings")


class FittingRequest(BaseModel):
    Category: str
    Std: str
    EndType: str
    # Category-specific optional attributes
    ElbowAngle: Optional[str] = None
    ElbowRadius: Optional[str] = None
    TeeType: Optional[str] = None
    ReducerType: Optional[str] = None
    FlangeType: Optional[str] = None
    DN: str
    NPS: str
    Sch: str
    Thickness: str
    # For Tee/Reducer outlet branch
    OutletDN: Optional[str] = None
    OutletNPS: Optional[str] = None
    OutletSch: Optional[str] = None
    OutletThickness: Optional[str] = None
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


class FittingPair(BaseModel):
    dn: str
    nps: str


class ThicknessRow(BaseModel):
    nps: str
    sch: str
    thickness: str


class FittingDictionary(BaseModel):
    stdOptions: List[str]
    endTypeOptions: List[str]
    dn_nps_pairs: List[FittingPair]
    sch_aliases: Dict[str, str]
    thickness_table: List[ThicknessRow]
    materials: List[str]
    ratings: List[str]
    sites: List[str]
    fittingCategories: Optional[List[str]] = None
    elbow_angles: Optional[List[str]] = None
    elbow_radius: Optional[List[str]] = None
    tee_types: Optional[List[str]] = None
    reducer_types: Optional[List[str]] = None
    flange_types: Optional[List[str]] = None


CONFIG_PATH = (
    Path(__file__).resolve().parents[1]
    / "config"
    / "fittings_config.json"
)


def _load_config() -> dict:
    if CONFIG_PATH.exists():
        try:
            return json.loads(CONFIG_PATH.read_text(encoding="utf-8"))
        except Exception:
            pass
    # Fallback minimal defaults (should align with shipped config)
    return {
        "stdOptions": ["ASME", "JIS", "DIN"],
        "endTypeOptions": ["BW", "SW", "TH", "RF"],
        "dn_nps_pairs": [
            {"dn": "DN15", "nps": "1/2"},
            {"dn": "DN20", "nps": "3/4"},
            {"dn": "DN25", "nps": "1"},
            {"dn": "DN32", "nps": "1-1/4"},
            {"dn": "DN40", "nps": "1-1/2"},
            {"dn": "DN50", "nps": "2"},
        ],
        "sch_aliases": {"STD": "40", "XS": "80", "XXS": "160"},
        "thickness_table": [
            {"nps": "1/2", "sch": "40", "thickness": "2.77"},
            {"nps": "1/2", "sch": "80", "thickness": "3.73"},
        ],
        "materials": ["CS", "SS304"],
        "ratings": ["150", "300"],
        "sites": ["Site-1"],
        "fittingCategories": ["Elbow", "Tee", "Reducer", "Flange"],
        "elbow": {"angles": ["45", "90"], "radius": ["SR", "LR"]},
        "tee": {"types": ["Equal", "Reducing"]},
        "reducer": {"types": ["Concentric", "Eccentric"]},
        "flange": {"types": ["SO", "SW", "WN", "BL"]},
    }


def _pairs_from_cfg(cfg) -> List[FittingPair]:
    return [FittingPair(**p) for p in cfg.get("dn_nps_pairs", [])]


def _thickness_from_cfg(cfg) -> List[ThicknessRow]:
    return [ThicknessRow(**t) for t in cfg.get("thickness_table", [])]


_CFG = _load_config()
DN_NPS_PAIRS: List[FittingPair] = _pairs_from_cfg(_CFG)
SCH_ALIASES: Dict[str, str] = {**_CFG.get("sch_aliases", {})}
THICKNESS_TABLE: List[ThicknessRow] = _thickness_from_cfg(_CFG)
MATERIALS = _CFG.get("materials", [])
RATINGS = _CFG.get("ratings", [])
SITES = _CFG.get("sites", [])
FITTING_CATEGORIES = _CFG.get("fittingCategories", [])
ELBOW_ANGLES = _CFG.get("elbow", {}).get("angles", [])
ELBOW_RADIUS = _CFG.get("elbow", {}).get("radius", [])
TEE_TYPES = _CFG.get("tee", {}).get("types", [])
REDUCER_TYPES = _CFG.get("reducer", {}).get("types", [])
FLANGE_TYPES = _CFG.get("flange", {}).get("types", [])


@router.get("/catalog")
async def get_catalog():
    return {
        "stdOptions": _CFG.get("stdOptions", ["ASME", "JIS", "DIN"]),
        "endTypeOptions": _CFG.get("endTypeOptions", ["BW", "SW", "TH", "RF"]),
    }


@router.get("/dictionary", response_model=FittingDictionary)
async def get_dictionary():
    return FittingDictionary(
        stdOptions=_CFG.get("stdOptions", ["ASME", "JIS", "DIN"]),
        endTypeOptions=_CFG.get("endTypeOptions", ["BW", "SW", "TH", "RF"]),
        dn_nps_pairs=DN_NPS_PAIRS,
        sch_aliases=SCH_ALIASES,
        thickness_table=THICKNESS_TABLE,
        materials=MATERIALS,
        ratings=RATINGS,
        sites=SITES,
        fittingCategories=FITTING_CATEGORIES,
        elbow_angles=ELBOW_ANGLES,
        elbow_radius=ELBOW_RADIUS,
        tee_types=TEE_TYPES,
        reducer_types=REDUCER_TYPES,
        flange_types=FLANGE_TYPES,
    )


class FittingConfigPayload(BaseModel):
    stdOptions: Optional[List[str]] = None
    endTypeOptions: Optional[List[str]] = None
    dn_nps_pairs: Optional[List[FittingPair]] = None
    sch_aliases: Optional[Dict[str, str]] = None
    thickness_table: Optional[List[ThicknessRow]] = None
    materials: Optional[List[str]] = None
    ratings: Optional[List[str]] = None
    sites: Optional[List[str]] = None
    fittingCategories: Optional[List[str]] = None
    elbow_angles: Optional[List[str]] = None
    elbow_radius: Optional[List[str]] = None
    tee_types: Optional[List[str]] = None
    reducer_types: Optional[List[str]] = None
    flange_types: Optional[List[str]] = None


@router.put("/dictionary")
async def update_dictionary(payload: FittingConfigPayload):
    global _CFG, DN_NPS_PAIRS, SCH_ALIASES, THICKNESS_TABLE
    global MATERIALS, RATINGS, SITES
    global FITTING_CATEGORIES, ELBOW_ANGLES, ELBOW_RADIUS
    global TEE_TYPES, REDUCER_TYPES, FLANGE_TYPES

    # Map from payload fields to config keys/structures
    if payload.stdOptions is not None:
        _CFG["stdOptions"] = payload.stdOptions
    if payload.endTypeOptions is not None:
        _CFG["endTypeOptions"] = payload.endTypeOptions
    if payload.dn_nps_pairs is not None:
        _CFG["dn_nps_pairs"] = [p.dict() for p in payload.dn_nps_pairs]
    if payload.sch_aliases is not None:
        _CFG["sch_aliases"] = payload.sch_aliases
    if payload.thickness_table is not None:
        _CFG["thickness_table"] = [t.dict() for t in payload.thickness_table]
    if payload.materials is not None:
        _CFG["materials"] = payload.materials
    if payload.ratings is not None:
        _CFG["ratings"] = payload.ratings
    if payload.sites is not None:
        _CFG["sites"] = payload.sites
    if payload.fittingCategories is not None:
        _CFG["fittingCategories"] = payload.fittingCategories
    # Nested categories
    elbow = _CFG.setdefault("elbow", {})
    if payload.elbow_angles is not None:
        elbow["angles"] = payload.elbow_angles
    if payload.elbow_radius is not None:
        elbow["radius"] = payload.elbow_radius
    tee = _CFG.setdefault("tee", {})
    if payload.tee_types is not None:
        tee["types"] = payload.tee_types
    reducer = _CFG.setdefault("reducer", {})
    if payload.reducer_types is not None:
        reducer["types"] = payload.reducer_types
    flange = _CFG.setdefault("flange", {})
    if payload.flange_types is not None:
        flange["types"] = payload.flange_types

    # Persist to disk
    try:
        CONFIG_PATH.parent.mkdir(parents=True, exist_ok=True)
        CONFIG_PATH.write_text(
            json.dumps(_CFG, ensure_ascii=False, indent=2),
            encoding="utf-8",
        )
    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=f"Failed to write config: {e}",
        )

    # Reload in-memory structures
    DN_NPS_PAIRS = _pairs_from_cfg(_CFG)
    SCH_ALIASES = {**_CFG.get("sch_aliases", {})}
    THICKNESS_TABLE = _thickness_from_cfg(_CFG)
    MATERIALS = _CFG.get("materials", [])
    RATINGS = _CFG.get("ratings", [])
    SITES = _CFG.get("sites", [])
    FITTING_CATEGORIES = _CFG.get("fittingCategories", [])
    ELBOW_ANGLES = _CFG.get("elbow", {}).get("angles", [])
    ELBOW_RADIUS = _CFG.get("elbow", {}).get("radius", [])
    TEE_TYPES = _CFG.get("tee", {}).get("types", [])
    REDUCER_TYPES = _CFG.get("reducer", {}).get("types", [])
    FLANGE_TYPES = _CFG.get("flange", {}).get("types", [])

    return {"ok": True}


class ComputeRequest(BaseModel):
    nps: str
    sch: str


class ComputeResponse(BaseModel):
    thickness: Optional[str] = None
    dn: Optional[str] = None


@router.post("/compute", response_model=ComputeResponse)
async def compute(req: ComputeRequest):
    nps = (req.nps or "").strip()
    sch = (req.sch or "").strip().upper()
    sch = SCH_ALIASES.get(sch, sch)
    dn = next(
        (p.dn for p in DN_NPS_PAIRS if p.nps.lower() == nps.lower()),
        None,
    )
    thickness = next(
        (
            t.thickness
            for t in THICKNESS_TABLE
            if t.nps.lower() == nps.lower() and t.sch.upper() == sch
        ),
        None,
    )
    return ComputeResponse(thickness=thickness, dn=dn)


@router.post("/requests", response_model=SubmitResponse)
async def submit_requests(req: SubmitRequest):
    batch = datetime.now().strftime("%Y%m%d%H%M%S")
    out_dir = Path(__file__).resolve().parents[2] / "data"
    out_dir.mkdir(parents=True, exist_ok=True)
    csv_path = out_dir / f"fitting_requests_{batch}.csv"

    headers = [
        "Category", "Std", "EndType",
        "ElbowAngle", "ElbowRadius", "TeeType", "ReducerType", "FlangeType",
        "DN", "NPS", "Sch", "Thickness",
        "OutletDN", "OutletNPS", "OutletSch", "OutletThickness",
        "Material", "Rating", "Desc", "Qty", "Site", "LineNum",
        "DwgNo", "NeededDate", "Requester", "Priority"
    ]

    with csv_path.open("w", newline="", encoding="utf-8-sig") as f:
        writer = csv.DictWriter(f, fieldnames=headers)
        writer.writeheader()
        for it in req.items:
            # Recompute thickness if possible for correctness
            _sch = SCH_ALIASES.get(
                (it.Sch or "").upper(),
                (it.Sch or "").upper(),
            )
            _th = next(
                (
                    t.thickness
                    for t in THICKNESS_TABLE
                    if t.nps.lower() == (it.NPS or "").lower()
                    and t.sch.upper() == _sch
                ),
                it.Thickness,
            )
            # Outlet thickness (for Tee Reducer etc.)
            _out_sch = SCH_ALIASES.get(
                ((getattr(it, "OutletSch", None) or "").upper()),
                ((getattr(it, "OutletSch", None) or "").upper()),
            )
            _out_th = None
            if getattr(it, "OutletNPS", None):
                _out_th = next(
                    (
                        t.thickness
                        for t in THICKNESS_TABLE
                        if t.nps.lower()
                        == (getattr(it, "OutletNPS", "") or "").lower()
                        and t.sch.upper() == _out_sch
                    ),
                    getattr(it, "OutletThickness", None),
                )
            writer.writerow({
                "Category": it.Category,
                "Std": it.Std,
                "EndType": it.EndType,
                "ElbowAngle": getattr(it, "ElbowAngle", None) or "",
                "ElbowRadius": getattr(it, "ElbowRadius", None) or "",
                "TeeType": getattr(it, "TeeType", None) or "",
                "ReducerType": getattr(it, "ReducerType", None) or "",
                "FlangeType": getattr(it, "FlangeType", None) or "",
                "DN": it.DN,
                "NPS": it.NPS,
                "Sch": it.Sch,
                "Thickness": _th or "",
                "OutletDN": getattr(it, "OutletDN", None) or "",
                "OutletNPS": getattr(it, "OutletNPS", None) or "",
                "OutletSch": getattr(it, "OutletSch", None) or "",
                "OutletThickness": _out_th
                or (getattr(it, "OutletThickness", None) or ""),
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
