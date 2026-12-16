---
title: "Упражнения: основы тестирования"
lang: ru
track: testing
kind: module
doc: exercises
slug: 01-testing-basics
part: 1
tags: [testing, unit-testing, test-pyramid, arrange-act-assert, first-principles]
status: draft
updated: 2026-12-16
---

# Упражнения: основы тестирования

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Границы

Напишите тесты для `total`: пустая корзина и недопустимая скидка.

<details><summary>Подсказка</summary>

`pytest.raises`.

</details>

<details><summary>Решение</summary>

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

## 2. Найдите слабый тест

Объясните, почему тесты из `test_weak.py` не замечают ошибку, и исправьте.

<details><summary>Подсказка</summary>

Сравните с точным значением.

</details>

<details><summary>Решение</summary>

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

## 3. Изоляция

Перепишите пример с общим списком так, чтобы тесты не зависели друг от друга.

<details><summary>Подсказка</summary>

Создавайте список внутри теста или фикстуры.

</details>

<details><summary>Решение</summary>

```python
def add(items, item):
    items.append(item)
    return len(items)


def test_first_item():
    assert add([], "pen") == 1
```

</details>
