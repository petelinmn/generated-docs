import csv
from decimal import Decimal, InvalidOperation


def import_prices(path: str) -> dict[str, Decimal]:
    prices: dict[str, Decimal] = {}
    with open(path, encoding="utf-8-sig", newline="") as file:
        reader = csv.DictReader(file)
        for row in reader:
            sku = row["sku"]
            if sku in prices:
                raise ValueError(f"line {reader.line_num}: duplicate sku {sku}")
            try:
                prices[sku] = Decimal(row["price"])
            except (InvalidOperation, TypeError) as error:
                raise ValueError(f"line {reader.line_num}: bad price {row['price']!r}") from error

    return prices
