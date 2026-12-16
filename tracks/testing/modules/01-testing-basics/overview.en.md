---
title: "Testing fundamentals"
lang: en
track: testing
kind: module
doc: overview
slug: 01-testing-basics
part: 1
levels: [1, 2, 3, 4]
tags: [testing, unit-testing, test-pyramid, arrange-act-assert, first-principles]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Testing fundamentals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A test runs code with known data and compares the result with the expected one. It catches mistakes at once and protects against breakage on changes. A good test follows **Arrange — Act — Assert**, is fast, does not depend on other tests and fails when the behaviour is broken.

## Key ideas

- A test compares fact with expectation
- Arrange — Act — Assert
- Tests are independent
- Coverage is not checking
- Pyramid: more fast ones
- A test must be able to fail

## Minimal example

```python
from decimal import Decimal


def total(prices: list[Decimal], discount: Decimal = Decimal("0")) -> Decimal:
    if not Decimal("0") <= discount <= Decimal("1"):
        raise ValueError("discount must be between 0 and 1")
    return sum(prices, Decimal("0")) * (1 - discount)
```

```python
from decimal import Decimal

import pytest

from cart import total


def test_total_applies_discount():
    # Arrange
    prices = [Decimal("10"), Decimal("20")]
    # Act
    result = total(prices, discount=Decimal("0.1"))
    # Assert
    assert result == Decimal("27")


def test_empty_cart_costs_nothing():
    assert total([]) == 0


def test_discount_above_one_is_rejected():
    with pytest.raises(ValueError, match="between 0 and 1"):
        total([Decimal("10")], discount=Decimal("1.5"))
```

```text
...                                                                      [100%]
3 passed in 0.57s
```

## When you need this

- **Needed:** any code that will be changed.
- **Does not pay off:** one-off scripts.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | AAA, first tests, a failure |
| [2. Advanced](advanced.en.md) | weak and dependent tests, the pyramid |
| [3. Expert](expert.en.md) | FIRST, how a runner works, limits |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: unit tests](../02-unit-tests/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Track glossary](../../glossary.en.md)
