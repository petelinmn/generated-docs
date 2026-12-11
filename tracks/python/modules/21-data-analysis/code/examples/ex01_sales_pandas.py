"""Example: read, filter, enrich and group sales data with pandas.

Module: python/21-data-analysis (basics)
Run:   uv run python examples/ex01_sales_pandas.py
Tests: uv run pytest -k sales_example
"""

from pathlib import Path

import pandas as pd

DATA = Path(__file__).with_name("sales.csv")


def load(path: Path = DATA) -> pd.DataFrame:
    # parse_dates turns the text column into datetime64, so .dt methods work.
    df = pd.read_csv(path, parse_dates=["date"])
    df["revenue"] = df["qty"] * df["price"]          # vectorized: no Python loop
    df["month"] = df["date"].dt.strftime("%Y-%m")
    return df


def big_orders(df: pd.DataFrame, min_qty: int = 8) -> pd.DataFrame:
    # Combine conditions with & | ~ and parentheses; "and"/"or" fail on a Series.
    return df.loc[df["qty"] >= min_qty, ["date", "region", "qty"]]


def revenue_by_product(df: pd.DataFrame) -> pd.Series:
    return df.groupby("product")["revenue"].sum()


def summary(df: pd.DataFrame) -> pd.DataFrame:
    # Named aggregations give readable column names.
    return df.groupby(["region", "product"]).agg(
        orders=("qty", "size"), qty=("qty", "sum"), avg_price=("price", "mean")
    )


if __name__ == "__main__":
    sales = load()
    print(sales.head(3))
    print(big_orders(sales))
    print(revenue_by_product(sales))
    print(summary(sales))
