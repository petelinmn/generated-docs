from datetime import date
from decimal import Decimal

PROMO_CODES = {
    "SALE10": (10, date(2026, 12, 31)),
}


def cart_total(items: list[tuple[Decimal, int]], code: str | None, today: date) -> Decimal:
    try:
        total = Decimal("0")
        for price, quantity in items:
            assert quantity > 0, "invalid quantity"
            total += price * quantity

        if code in PROMO_CODES:
            percent, valid_until = PROMO_CODES[code]
            if today < valid_until:
                total -= total * Decimal(percent / 100)

        return round(total, 2)
    except Exception as error:
        print(f"Failed to calculate total: {error}")
        return Decimal("0")
