---
title: "Testing legacy code: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Testing legacy code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Test doubles](../03-test-doubles/overview.en.md), [TDD](../04-tdd/overview.en.md) · **Time:** ~3 h

The module is about safely changing code that nobody fully understands. The output is copied from a run: pytest 9 on Python 3.15.

## Code that has to change

`invoice.py`:

```python
import datetime


def make_invoice(c, items):
    t = 0
    for i in items:
        t += i[1] * i[2]
    if c[1] == "vip":
        t = t * 0.9
    if t > 1000:
        t -= 50
    d = datetime.date.today()
    return "%s|%s|%.2f|%s" % (c[0], len(items), t, d.isoformat())
```

What it should do is unknown, and the date changes every day.

## Pinning the current behaviour

```python
import datetime
import itertools

import invoice


class FixedDate(datetime.date):
    @classmethod
    def today(cls):
        return cls(2026, 1, 1)


invoice.datetime.date = FixedDate  # a seam: replace the clock without editing the code

customers = [("Ada", "vip"), ("Bob", "std")]
carts = [[], [("pen", 1, 2)], [("pc", 1, 1200)], [("pc", 1, 1111.12)]]
for customer, items in itertools.product(customers, carts):
    print(invoice.make_invoice(customer, items))
```

```text
Ada|0|0.00|2026-01-01
Ada|1|1.80|2026-01-01
Ada|1|1030.00|2026-01-01
Ada|1|950.01|2026-01-01
Bob|0|0.00|2026-01-01
Bob|1|2.00|2026-01-01
Bob|1|1150.00|2026-01-01
Bob|1|1061.12|2026-01-01
```

The test describes **what the code does now**, not what it should. Replacing `date` is a seam.

## Golden master

```python
import subprocess
import sys
from pathlib import Path


def test_behaviour_is_unchanged():
    actual = subprocess.run([sys.executable, "record.py"], capture_output=True,
                            text=True, check=True).stdout
    master = Path("golden.txt")
    if not master.exists():
        master.write_text(actual)  # the first run records the current behaviour
    assert actual == master.read_text()
```

```text
.                                                                        [100%]
1 passed in 0.66s
```

The first run records the reference `golden.txt`, later runs compare with it. The reference is read by eye and committed.

## What to remember

- Pin first
- Look for seams
- Small steps
- A bug is changed separately
- Read the reference diff

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Michael Feathers: Working Effectively with Legacy Code](https://www.oreilly.com/library/view/working-effectively-with/0131177052/)
- [Martin Fowler: Legacy Seam](https://martinfowler.com/bliki/LegacySeam.html)
- [ApprovalTests](https://approvaltests.com/)
