---
title: "01 · Cart total with a promo code"
lang: en
track: python
kind: code-review
doc: task
slug: 01-cart-total
part: 1
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 01 · Cart total with a promo code 🟢

🌐 [Русский](01-cart-total.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An online shop is adding promo codes. Requirements:

- The total is the sum of "price × quantity" over all items. Prices are `Decimal`.
- The quantity is positive: a cart with any other value is invalid.
- A promo code gives a percentage discount and is valid through the given date **inclusive**.
- Customers type the code by hand, letter case does not matter.
- The result is rounded to cents, half a cent goes up.
- An unknown or expired code gives no discount; this is not an error.

## Code

`cart_total.py`:

```python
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
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 1 blocker and 4 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 13 · important · validation with `assert`**

`assert` is a debugging check: under `python -O` the statement is removed entirely, so a negative quantity passes. Validate input by raising: `raise ValueError(...)`.

**PR comment:** "`assert` disappears with `-O`. Replace it with `raise ValueError`"

</details>

<details><summary>Problem 2</summary>

**Line 16 · important · the code is case sensitive**

`sale10` is not found in the dictionary. The customer gets no discount and sees no error. Normalise the input to the case of the keys: `code.upper()`.

**PR comment:** "Codes are typed by hand, normalise the case"

</details>

<details><summary>Problem 3</summary>

**Line 18 · important · the code is dead on its last day**

The requirement says "through the date inclusive", and `<` excludes the date itself. It must be `<=`.

**PR comment:** "This needs `<=`: the last day is included"

</details>

<details><summary>Problem 4</summary>

**Line 21 · important · banker's rounding**

`round()` of a `Decimal` rounds half to even by default: `round(Decimal('0.125'), 2)` gives `0.12`. Use `total.quantize(Decimal('0.01'), rounding=ROUND_HALF_UP)`.

**PR comment:** "`round` goes to even, we need up: `quantize` with `ROUND_HALF_UP`"

</details>

<details><summary>Problem 5</summary>

**Line 22 · blocker · any error makes the order free**

`except Exception` catches the `AssertionError` and any data error and returns `0`. The caller cannot tell a failure from "nothing to pay". Remove the `try` entirely: the exception must reach someone who can handle it.

**PR comment:** "Blocker: any error turns into a total of 0. Drop the `try`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 14.** `Decimal * int` is exact, no explicit conversion is needed. `Decimal * float`, on the other hand, would raise `TypeError`.

</details>

<details><summary>Comments that do not count</summary>

`Decimal(percent / 100)` builds a `Decimal` from a `float` (`0.1` turns into a long binary tail); after rounding these totals do not change, but the habit is dangerous. `print` instead of `logging`, no tests.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/cart_total.py](code/fixed/cart_total.py), [code/tests/test_cart_total.py](code/tests/test_cart_total.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_cart_total.py
```

</details>

<details><summary>Related materials</summary>

- [Types and data structures](../modules/02-types-and-data-structures/overview.en.md)
- [Exceptions and context managers](../modules/06-exceptions-and-context-managers/overview.en.md)

</details>

<details><summary>Sources</summary>

- [decimal](https://docs.python.org/3/library/decimal.html)
- [assert](https://docs.python.org/3/reference/simple_stmts.html#the-assert-statement)

</details>
