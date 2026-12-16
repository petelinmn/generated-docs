---
title: "Test organisation: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 11-test-organisation
part: 2
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
versions: "Python 3.15, pytest 9, pytest-xdist 3.9"
status: draft
updated: 2026-12-16
---

# Test organisation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Unit tests](../02-unit-tests/overview.en.md) · **Time:** ~2 h

The module is about the structure, test data and speed of a large suite. The output is copied from a run: pytest 9 and pytest-xdist 3.9 on Python 3.15; timings depend on the machine.

## A test data builder

`builders.py`:

```python
from dataclasses import dataclass, field, replace


@dataclass(frozen=True)
class Order:
    id: int = 1
    email: str = "a@example.com"
    lines: tuple[int, ...] = (10,)
    paid: bool = False

    @property
    def total(self) -> int:
        return sum(self.lines)


def an_order(**overrides) -> Order:
    return replace(Order(), **overrides)
```

```python
from builders import an_order


def test_total_is_the_sum_of_lines():
    assert an_order(lines=(10, 5)).total == 15  # only what matters is written


def test_new_order_is_not_paid():
    assert not an_order().paid
```

```text
..                                                                       [100%]
2 passed in 0.54s
```

If `Order` gets a field, only the builder changes, not hundreds of tests.

## Where tests live

```text
project/
├── src/shop/orders.py
└── tests/
    ├── conftest.py          shared fixtures
    ├── unit/test_orders.py
    └── integration/test_orders_db.py
```

In .NET these are separate `Shop.Tests` and `Shop.IntegrationTests` projects.

## What to remember

- Tests are maintained like code
- Builders remove noise
- Marks split the suite
- Fast feedback
- Parallelism demands isolation

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [pytest: Good integration practices](https://docs.pytest.org/en/stable/explanation/goodpractices.html)
- [pytest: Marks](https://docs.pytest.org/en/stable/how-to/mark.html)
- [pytest-xdist](https://pytest-xdist.readthedocs.io/en/stable/)
- [.NET: Unit testing best practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
