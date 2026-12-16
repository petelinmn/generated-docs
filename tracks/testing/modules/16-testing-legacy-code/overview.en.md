---
title: "Testing legacy code"
lang: en
track: testing
kind: module
doc: overview
slug: 16-testing-legacy-code
part: 3
levels: [1, 2, 3, 4]
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Testing legacy code

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Legacy code is code without tests that one is afraid to change. First its behaviour is **pinned** (characterization tests, golden master), then **seams** are found to replace dependencies, and only then is it refactored.

## Key ideas

- Pin first
- Look for seams
- Small steps
- A bug is changed separately
- Read the reference diff

## Minimal example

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

## When you need this

- **Needed:** before changing code without tests.
- **Not needed:** rewriting what does not change.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | behaviour and golden master |
| [2. Advanced](advanced.en.md) | refactoring and seams |
| [3. Expert](expert.en.md) | references, bugs, limits of effort |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Testing strategy](../15-testing-strategy/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Git](../../../git/overview.en.md)
- [Track glossary](../../glossary.en.md)
