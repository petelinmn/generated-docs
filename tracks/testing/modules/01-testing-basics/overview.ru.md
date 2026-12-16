---
title: "Основы тестирования"
lang: ru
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

# Основы тестирования

🌐 **Русский** · [English](overview.en.md)

## Коротко

Тест запускает код с известными данными и сравнивает результат с ожидаемым. Он ловит ошибки сразу и защищает от поломок при изменениях. Хороший тест построен по схеме **Arrange — Act — Assert**, быстр, не зависит от других тестов и падает, когда поведение сломано.

## Ключевые идеи

- Тест сравнивает факт с ожиданием
- Arrange — Act — Assert
- Тесты независимы
- Покрытие не равно проверке
- Пирамида: больше быстрых
- Тест должен уметь падать

## Минимальный пример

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

## Когда это нужно

- **Нужно:** любой код, который будут менять.
- **Не окупается:** одноразовые скрипты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | AAA, первые тесты, падение |
| [2. Продвинутая](advanced.ru.md) | слабые и зависимые тесты, пирамида |
| [3. Экспертная](expert.ru.md) | FIRST, работа раннера, ограничения |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: юнит-тесты](../02-unit-tests/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
