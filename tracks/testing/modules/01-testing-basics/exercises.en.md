---
title: "Exercises: testing fundamentals"
lang: en
track: testing
kind: module
doc: exercises
slug: 01-testing-basics
part: 1
tags: [testing, unit-testing, test-pyramid, arrange-act-assert, first-principles]
status: draft
updated: 2026-12-16
---

# Exercises: testing fundamentals

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Boundaries

Write tests for `total`: an empty cart and an invalid discount.

<details><summary>Hint</summary>

`pytest.raises`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. Find the weak test

Explain why the tests in `test_weak.py` miss the bug and fix them.

<details><summary>Hint</summary>

Compare with an exact value.

</details>

<details><summary>Solution</summary>

```python
def total(prices):
    result = 0
    for price in prices[1:]:  # bug: skips the first item
        result += price
    return result


def test_total_of_two_items():
    assert total([10, 20]) == 30
```

</details>

## 3. Isolation

Rewrite the shared list example so that the tests do not depend on each other.

<details><summary>Hint</summary>

Create the list inside the test or a fixture.

</details>

<details><summary>Solution</summary>

```python
def add(items, item):
    items.append(item)
    return len(items)


def test_first_item():
    assert add([], "pen") == 1
```

</details>
