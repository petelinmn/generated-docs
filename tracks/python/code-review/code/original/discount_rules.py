from collections.abc import Callable, Iterable
from functools import lru_cache

Rule = Callable[[int], int]


def build_rules(percents: Iterable[int]) -> list[Rule]:
    rules = []
    for percent in percents:
        rules.append(lambda price: price - price * percent // 100)
    return rules


@lru_cache
def tier_for(spent: int) -> dict:
    name = "gold" if spent > 10_000 else "basic"
    return {"name": name, "perks": []}


def best_price(price: int, rules: Iterable[Rule] = None) -> int:
    best = None
    for rule in rules:
        result = rule(price)
        if not best or result < best:
            best = result
    return best or price
