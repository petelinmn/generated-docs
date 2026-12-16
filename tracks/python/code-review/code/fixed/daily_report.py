from collections import defaultdict
from datetime import date, datetime

Order = tuple[datetime, int]


def daily_report(orders: list[Order], start: date, end: date) -> dict[date, int]:
    totals: defaultdict[date, int] = defaultdict(int)
    for created, amount in orders:
        if start <= created.date() <= end:
            totals[created.date()] += amount

    return dict(sorted(totals.items()))
