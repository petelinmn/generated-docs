---
title: "05 · Discount rules"
lang: en
track: python
kind: code-review
doc: task
slug: 05-discount-rules
part: 2
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 05 · Discount rules 🟡

🌐 [Русский](05-discount-rules.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A service builds discount functions from configuration. Requirements:

- `build_rules` returns a list of "price → price" functions, one per percentage.
- `tier_for` returns the settings of a customer tier. Changes the caller makes to the result must not affect other calls.
- `best_price` returns the lowest price over all rules; with no rules, the original price.
- The rules are applied many times and from different places.

## Code

`discount_rules.py`:

```python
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
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 10 · blocker · late binding in a closure**

The lambda captures the variable `percent`, not its value, and reads it at call time. After the loop it holds the last percentage, so all rules are the same. Freeze the value with a default parameter `percent=percent` or a factory function.

**PR comment:** "Blocker: every discount equals the last one"

</details>

<details><summary>Problem 2</summary>

**Line 14 · important · a mutable object is cached**

`lru_cache` hands everyone the same dictionary. Someone adds a perk and it appears for everyone with the same amount spent. Besides, a cache keyed by the exact amount rarely hits. The computation is cheap: drop the cache (or cache an immutable object keyed by tier name).

**PR comment:** "The cache returns a shared mutable dictionary"

</details>

<details><summary>Problem 3</summary>

**Line 20 · important · calling without rules crashes**

`for rule in None` raises `TypeError`, while the requirement says no rules means the original price. Default to an empty tuple; the annotation `Iterable[Rule] = None` is also wrong.

**PR comment:** "`rules=()` instead of `None`"

</details>

<details><summary>Problem 4</summary>

**Lines 24 and 26 · important · a zero price counts as missing**

`0` is falsy. A free item (100% discount) is overwritten by the next rule or replaced with the original price. Compare with `None` or write `min(..., default=price)`.

**PR comment:** "0 is a valid price, the code treats it as no value"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 10.** Prices in cents and integer division `//` are intentional: the discount is rounded down, in the shop's favour, and no `float` appears.

</details>

<details><summary>Comments that do not count</summary>

`-> dict` has no type parameters; a `TypedDict` or a frozen dataclass would be clearer.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/discount_rules.py](code/fixed/discount_rules.py), [code/tests/test_discount_rules.py](code/tests/test_discount_rules.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_discount_rules.py
```

</details>

<details><summary>Related materials</summary>

- [Decorators and closures](../modules/10-decorators-and-closures/overview.en.md)
- [Comprehensions and functional style](../modules/08-comprehensions-and-functional/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Late binding in closures (FAQ)](https://docs.python.org/3/faq/programming.html#why-do-lambdas-defined-in-a-loop-with-different-values-all-return-the-same-result)
- [functools.lru_cache](https://docs.python.org/3/library/functools.html#functools.lru_cache)

</details>
