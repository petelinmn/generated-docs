---
title: "04 · Importing prices from CSV"
lang: en
track: python
kind: code-review
doc: task
slug: 04-price-import
part: 1
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 04 · Importing prices from CSV 🟢

🌐 [Русский](04-price-import.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A supplier sends a UTF-8 CSV with the header `sku,name,price`. Requirements:

- The function returns a "SKU → price" dictionary (`Decimal`).
- Product names may contain commas; such names are quoted by CSV rules.
- A broken row must not vanish silently: the function reports the line number.
- A repeated SKU is an error in the file.

## Code

`price_import.py`:

```python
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
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 6 · important · no encoding and no `with`**

Without `encoding` the locale encoding is used: on Windows UTF-8 may be read as a legacy code page (before Python 3.15). If something raises before `close()`, the file stays open. Write `with open(path, encoding="utf-8-sig", newline="")`.

**PR comment:** "Set the encoding and use `with`"

</details>

<details><summary>Problem 2</summary>

**Line 11 · blocker · a home-made CSV parser**

`"Cable, 2 m"` splits into two columns, `parts[2]` is a piece of the name, the error goes into `except`, and the product disappears from the price list. Use the `csv` module.

**PR comment:** "Blocker: names with commas are lost. Use `csv.DictReader`"

</details>

<details><summary>Problem 3</summary>

**Line 13 · important · the price goes through `float`**

`Decimal(float("0.1"))` is `0.1000000000000000055511151231257827…`. Pass the string straight to `Decimal`.

**PR comment:** "`float` spoils the price: `Decimal(parts[2])`"

</details>

<details><summary>Problem 4</summary>

**Line 14 · important · a duplicate SKU silently overwrites**

The requirement says a repeat is an error. Now the last row wins and nobody finds out.

**PR comment:** "Check that the SKU is not there yet"

</details>

<details><summary>Problem 5</summary>

**Line 15 · blocker · errors are swallowed**

A bare `except:` catches everything, `KeyboardInterrupt` included, and `continue` silently drops the row. The shop gets an incomplete price list without a single message. Catch specific exceptions and report the line number.

**PR comment:** "Blocker: broken rows vanish silently"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 9.** Skipping the header with `lines[1:]` also works for an empty file: an out-of-range slice returns an empty list instead of raising `IndexError`.

</details>

<details><summary>Comments that do not count</summary>

`readlines()` loads the whole file into memory. `path` would be better as `str | Path`.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/price_import.py](code/fixed/price_import.py), [code/tests/test_price_import.py](code/tests/test_price_import.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_price_import.py
```

</details>

<details><summary>Related materials</summary>

- [Files and I/O](../modules/11-files-and-io/overview.en.md)
- [Exceptions and context managers](../modules/06-exceptions-and-context-managers/overview.en.md)

</details>

<details><summary>Sources</summary>

- [csv](https://docs.python.org/3/library/csv.html)
- [open](https://docs.python.org/3/library/functions.html#open)

</details>
