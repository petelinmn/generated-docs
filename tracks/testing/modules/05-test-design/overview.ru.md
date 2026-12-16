---
title: "Дизайн тестов"
lang: ru
track: testing
kind: module
doc: overview
slug: 05-test-design
part: 1
levels: [1, 2, 3, 4]
tags: [test-design, boundary-value-analysis, equivalence-partitioning, decision-table]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Дизайн тестов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Проверить все входы нельзя, поэтому случаи выбирают. **Классы эквивалентности** делят входы на группы с одинаковым поведением, **граничные значения** проверяют края групп, **таблица решений** перечисляет сочетания условий. Хороший тест читается как спецификация.

## Ключевые идеи

- Случаи выбирают, а не перебирают
- Ошибки живут на границах
- Тест — это спецификация
- Без логики в тестах
- Нарушайте по одному правилу

## Минимальный пример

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

## Когда это нужно

- **Нужно:** правила с порогами и сочетаниями.
- **Избыточно:** перебирать все сочетания тривиального кода.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | классы, границы, таблица решений |
| [2. Продвинутая](advanced.ru.md) | антипаттерны и читаемость |
| [3. Экспертная](expert.ru.md) | pairwise, состояния, покрытие |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: интеграционные тесты](../06-integration-tests/overview.ru.md)
- [TDD](../04-tdd/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
