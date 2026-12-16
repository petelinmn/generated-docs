from datetime import date
from decimal import ROUND_HALF_UP, Decimal

PROMO_CODES = {
    "SALE10": (10, date(2026, 12, 31)),
}


def cart_total(items: list[tuple[Decimal, int]], code: str | None, today: date) -> Decimal:
    total = Decimal("0")
    for price, quantity in items:
        if quantity <= 0:
            raise ValueError(f"invalid quantity: {quantity}")
        total += price * quantity

    if code is not None and code.upper() in PROMO_CODES:
        percent, valid_until = PROMO_CODES[code.upper()]
        if today <= valid_until:
            total -= total * percent / 100

    return total.quantize(Decimal("0.01"), rounding=ROUND_HALF_UP)
