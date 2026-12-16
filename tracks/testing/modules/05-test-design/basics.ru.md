---
title: "Дизайн тестов: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 05-test-design
part: 1
tags: [test-design, boundary-value-analysis, equivalence-partitioning, decision-table]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Дизайн тестов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Юнит-тесты](../02-unit-tests/overview.ru.md) · **Время:** ~2 ч

Модуль о том, как выбирать мало случаев, ловящих много ошибок. Вывод скопирован из запуска: pytest 9 на Python 3.15.

## Функция с правилами

`shipping.py`:

```python
def shipping_cost(weight_kg: float, express: bool, total: int) -> int:
    if weight_kg <= 0 or weight_kg > 30:
        raise ValueError("weight must be in (0, 30]")
    cost = 5 if weight_kg <= 1 else 10
    if total >= 100 and not express:
        return 0
    return cost * 2 if express else cost
```

## Классы и границы

Классы веса: недопустимо (≤0), лёгкий (0;1], тяжёлый (1;30], недопустимо (>30). Ошибки живут на краях:

```python
import pytest

from shipping import shipping_cost


@pytest.mark.parametrize("weight, cost", [(0.001, 5), (1, 5), (1.001, 10), (30, 10)])
def test_weight_boundaries(weight, cost):
    assert shipping_cost(weight, express=False, total=0) == cost


@pytest.mark.parametrize("weight", [0, -1, 30.001])
def test_invalid_weight(weight):
    with pytest.raises(ValueError):
        shipping_cost(weight, express=False, total=0)
```

```text
.......                                                                  [100%]
7 passed in 0.58s
```

## Таблица решений

```python
import pytest

from shipping import shipping_cost

CASES = [
    # express, total, expected
    pytest.param(False, 99, 5, id="regular-below-threshold"),
    pytest.param(False, 100, 0, id="regular-free"),
    pytest.param(True, 99, 10, id="express-below-threshold"),
    pytest.param(True, 100, 10, id="express-is-never-free"),
]


@pytest.mark.parametrize("express, total, expected", CASES)
def test_decision_table(express, total, expected):
    assert shipping_cost(1, express, total) == expected
```

```text
....                                                                     [100%]
4 passed in 0.57s
```

`id` делает отчёт читаемым:

```bash
python -m pytest --collect-only -q -p no:cacheprovider test_table.py
```

```text
test_table.py::test_decision_table[regular-below-threshold]
test_table.py::test_decision_table[regular-free]
test_table.py::test_decision_table[express-below-threshold]
test_table.py::test_decision_table[express-is-never-free]

4 tests collected in 0.56s
```

## Что запомнить

- Случаи выбирают, а не перебирают
- Ошибки живут на границах
- Тест — это спецификация
- Без логики в тестах
- Нарушайте по одному правилу

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [ISTQB Glossary](https://glossary.istqb.org/)
