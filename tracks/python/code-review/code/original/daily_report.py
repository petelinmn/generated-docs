from datetime import date, datetime
from itertools import groupby

Order = tuple[datetime, int]


def daily_report(orders: list[Order], start: date, end: date) -> dict[date, int]:
    selected = filter(
        lambda o: o[0].date() >= start and o[0].date() < end,
        orders,
    )

    if not selected:
        return {}

    report = {}
    for day, group in groupby(selected, key=lambda o: o[0].date()):
        report[day] = sum(amount for _, amount in group)

    print(f"Orders in report: {len(list(selected))}")
    return report
