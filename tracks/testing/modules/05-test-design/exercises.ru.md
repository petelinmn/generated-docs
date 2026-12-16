---
title: "Упражнения: дизайн тестов"
lang: ru
track: testing
kind: module
doc: exercises
slug: 05-test-design
part: 1
tags: [test-design, boundary-value-analysis, equivalence-partitioning, decision-table]
status: draft
updated: 2026-12-16
---

# Упражнения: дизайн тестов

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Классы

Выпишите классы для возраста билета: 0–6 бесплатно, 7–17 половина, 18+ полная, отрицательный — ошибка.

<details><summary>Подсказка</summary>

Края: -1, 0, 6, 7, 17, 18.

</details>

<details><summary>Решение</summary>

```python
@pytest.mark.parametrize("age, price", [(0, 0), (6, 0), (7, 50), (17, 50), (18, 100)])
def test_price(age, price):
    assert ticket_price(age) == price
```

</details>

## 2. Рефакторинг теста

Перепишите `test_smell` на параметризацию.

<details><summary>Подсказка</summary>

Четыре строки таблицы.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. Переходы

Заказ: `new → paid → shipped`, отмена из `new` и `paid`. Какие тесты нужны?

<details><summary>Подсказка</summary>

Таблица состояние × событие.

</details>

<details><summary>Решение</summary>

```text
allowed: new-pay, new-cancel, paid-ship, paid-cancel
forbidden: new-ship, shipped-cancel, shipped-pay, cancelled-pay, paid-pay
```

</details>
