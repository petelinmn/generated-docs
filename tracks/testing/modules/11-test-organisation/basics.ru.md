---
title: "Организация тестов: базовая теория"
lang: ru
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

# Организация тестов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Юнит-тесты](../02-unit-tests/overview.ru.md) · **Время:** ~2 ч

Модуль о структуре, тестовых данных и скорости большого набора. Вывод скопирован из запуска: pytest 9 и pytest-xdist 3.9 на Python 3.15; время зависит от машины.

## Билдер тестовых данных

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

Если у `Order` появится поле, изменится только билдер, а не сотни тестов.

## Где лежат тесты

```text
project/
├── src/shop/orders.py
└── tests/
    ├── conftest.py          общие фикстуры
    ├── unit/test_orders.py
    └── integration/test_orders_db.py
```

В .NET — отдельные проекты `Shop.Tests` и `Shop.IntegrationTests`.

## Что запомнить

- Тесты поддерживают как код
- Билдеры убирают шум
- Маркеры делят набор
- Быстрая обратная связь
- Параллельность требует изоляции

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [pytest: Good integration practices](https://docs.pytest.org/en/stable/explanation/goodpractices.html)
- [pytest: Marks](https://docs.pytest.org/en/stable/how-to/mark.html)
- [pytest-xdist](https://pytest-xdist.readthedocs.io/en/stable/)
- [.NET: Unit testing best practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
