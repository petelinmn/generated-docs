"""Solution: exercise 2, a sales report with pandas (needs pandas).

Module: python/21-data-analysis (exercises)
Tests: uv run pytest -k sales_report
"""

import pandas as pd


def sales_report(rows: list[dict]) -> pd.DataFrame:
    frame = pd.DataFrame(rows)
    frame["revenue"] = frame["qty"] * frame["price"]
    report = frame.groupby("region", as_index=False)["revenue"].sum()
    return report.sort_values("revenue", ascending=False, ignore_index=True)


if __name__ == "__main__":
    data = [
        {"region": "north", "qty": 2, "price": 10.0},
        {"region": "south", "qty": 1, "price": 50.0},
        {"region": "north", "qty": 1, "price": 5.0},
    ]
    print(sales_report(data))
