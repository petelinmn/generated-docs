"""Tests: normalization, cleaning and the pandas sales report.

Module: python/21-data-analysis (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_min_max_scales_to_unit_interval() -> None:
    min_max = load("solutions", "sol01_cleaning.py")["min_max"]
    assert min_max([1, 2, 3]) == [0.0, 0.5, 1.0]
    assert min_max([4, 4]) == [0.0, 0.0]


def test_clean_drops_bad_and_duplicate_rows() -> None:
    clean = load("solutions", "sol01_cleaning.py")["clean"]
    rows = [{"name": " Ann ", "score": "4,5"}, {"name": "ann", "score": "1"}, {"name": "", "score": "2"}, {"name": "Bob", "score": "x"}]
    assert clean(rows) == [{"name": "ann", "score": 4.5}]


def test_sales_report_orders_regions_by_revenue() -> None:
    report = load("solutions", "sol02_sales_report.py")["sales_report"](
        [
            {"region": "north", "qty": 2, "price": 10.0},
            {"region": "south", "qty": 1, "price": 50.0},
            {"region": "north", "qty": 1, "price": 5.0},
        ]
    )
    assert report["region"].tolist() == ["south", "north"]
    assert report["revenue"].tolist() == [50.0, 25.0]
