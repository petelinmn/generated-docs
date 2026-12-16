---
title: "Testing fundamentals: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 01-testing-basics
part: 1
tags: [testing, unit-testing, test-pyramid, arrange-act-assert, first-principles]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Testing fundamentals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Python](../../../python/overview.en.md) · **Time:** ~2 h

The module is about why tests are needed, what kinds there are and how a good test differs from a useless one. The output is copied from a run: pytest 9 on Python 3.15, xUnit v3 on the .NET 11 SDK.

## The code under test

`cart.py`:

```python
from decimal import Decimal


def total(prices: list[Decimal], discount: Decimal = Decimal("0")) -> Decimal:
    if not Decimal("0") <= discount <= Decimal("1"):
        raise ValueError("discount must be between 0 and 1")
    return sum(prices, Decimal("0")) * (1 - discount)
```

## The first tests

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

Three parts: **Arrange** prepares data, **Act** calls the code, **Assert** checks the result. The usual case, a boundary (an empty cart) and an error are checked.

## The same in C#

```csharp
#:package xunit.v3@3.*
#:property OutputType=Exe

using Xunit;

public static class Cart
{
    public static decimal Total(decimal[] prices, decimal discount = 0m) =>
        discount is < 0 or > 1
            ? throw new ArgumentOutOfRangeException(nameof(discount))
            : prices.Sum() * (1 - discount);
}

public class CartTests
{
    [Fact]
    public void Total_applies_discount() =>
        Assert.Equal(27m, Cart.Total([10m, 20m], 0.1m));

    [Fact]
    public void Discount_above_one_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Cart.Total([10m], 1.5m));
}
```

```text
xUnit.net v3 In-Process Runner v3.2.2+728c1dce01 (64-bit .NET 11.0.0)
  Discovering: cart_tests
  Discovered:  cart_tests
  Starting:    cart_tests
  Finished:    cart_tests (ID = 'af2687bda88d263554d064841762ff6f47692fd3a0507bd5c646b64e6286a14a')
=== TEST EXECUTION SUMMARY ===
   cart_tests  Total: 2, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0, Time: 0,122s
```

The file is run with `dotnet run cart_tests.cs`: xUnit v3 is an executable project.

## What a failure looks like

```python
def total(prices):
    result = 0
    for price in prices[1:]:  # bug: skips the first item
        result += price
    return result


def test_total_of_two_items():
    assert total([10, 20]) == 30
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
___________________________ test_total_of_two_items ___________________________

    def test_total_of_two_items():
>       assert total([10, 20]) == 30
E       assert 20 == 30
E        +  where 20 = total([10, 20])

test_broken.py:9: AssertionError
=========================== short test summary info ===========================
FAILED test_broken.py::test_total_of_two_items - assert 20 == 30
1 failed in 0.72s
```

pytest shows the expected and actual values and the place of the error.

## What to remember

- A test compares fact with expectation
- Arrange — Act — Assert
- Tests are independent
- Coverage is not checking
- Pyramid: more fast ones
- A test must be able to fail

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [pytest: Get started](https://docs.pytest.org/en/stable/getting-started.html)
- [xUnit.net v3: Getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
