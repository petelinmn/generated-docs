from collections.abc import Callable, Iterable

Rule = Callable[[int], int]


def build_rules(percents: Iterable[int]) -> list[Rule]:
    rules = []
    for percent in percents:
        rules.append(lambda price, percent=percent: price - price * percent // 100)
    return rules


def tier_for(spent: int) -> dict:
    name = "gold" if spent > 10_000 else "basic"
    return {"name": name, "perks": []}


def best_price(price: int, rules: Iterable[Rule] = ()) -> int:
    return min((rule(price) for rule in rules), default=price)
