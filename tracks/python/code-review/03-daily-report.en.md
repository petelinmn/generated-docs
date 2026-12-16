---
title: "03 · Daily sales report"
lang: en
track: python
kind: code-review
doc: task
slug: 03-daily-report
part: 1
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 03 · Daily sales report 🟢

🌐 [Русский](03-daily-report.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A report function is needed. Requirements:

- Input: orders with creation time (a UTC-aware `datetime`) and an amount in cents.
- The report covers the period from `start` to `end`, **both dates inclusive**.
- Days are counted in UTC.
- The result is a "date → total for the day" dictionary, days in order. Orders arrive in any order.

## Code

`daily_report.py`:

```python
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
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker, 2 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 9 · important · the last day is missing**

Both dates are inclusive, and `< end` drops `end`. It must be `start <= o[0].date() <= end`.

**PR comment:** "`end` must be part of the period"

</details>

<details><summary>Problem 2</summary>

**Line 13 · important · the emptiness check does nothing**

`filter` returns a lazy object, not a list. An object without `__bool__` and `__len__` is truthy, so the condition never holds. If the check is needed, build a list first.

**PR comment:** "A `filter` object is always truthy, this branch is dead"

</details>

<details><summary>Problem 3</summary>

**Line 17 · blocker · `groupby` without sorting loses money**

`itertools.groupby` merges only adjacent elements with the same key. Orders come unordered, one day forms several groups, and each one **overwrites** the previous in the dictionary. Sort by the key or accumulate in a `defaultdict(int)`.

**PR comment:** "Blocker: totals are lost, `groupby` needs sorted input"

</details>

<details><summary>Problem 4</summary>

**Line 20 · minor · the iterator is already exhausted**

A `filter` object can be walked once. After the loop `list(selected)` is empty, so the log always says `0`.

**PR comment:** "This is always 0: the iterator was already consumed"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 9.** `.date()` of an aware `datetime` returns the date in that zone. The input is UTC by the requirements, so the days are right. With local time you would need `astimezone(UTC)` first.

</details>

<details><summary>Comments that do not count</summary>

`print` instead of `logging`; `Order` would read better as a `NamedTuple` than `o[0]`.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/daily_report.py](code/fixed/daily_report.py), [code/tests/test_daily_report.py](code/tests/test_daily_report.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_daily_report.py
```

</details>

<details><summary>Related materials</summary>

- [Iterators and generators](../modules/07-iterators-and-generators/overview.en.md)
- [Comprehensions and functional style](../modules/08-comprehensions-and-functional/overview.en.md)

</details>

<details><summary>Sources</summary>

- [itertools.groupby](https://docs.python.org/3/library/itertools.html#itertools.groupby)
- [filter](https://docs.python.org/3/library/functions.html#filter)

</details>
