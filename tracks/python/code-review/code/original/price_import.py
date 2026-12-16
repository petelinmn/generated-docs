from decimal import Decimal


def import_prices(path: str) -> dict[str, Decimal]:
    prices = {}
    file = open(path)
    lines = file.readlines()

    for line in lines[1:]:
        try:
            parts = line.strip().split(",")
            sku = parts[0]
            price = Decimal(float(parts[2]))
            prices[sku] = price
        except:
            continue

    file.close()
    return prices
