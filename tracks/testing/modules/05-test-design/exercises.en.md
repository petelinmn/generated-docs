---
title: "Exercises: test design"
lang: en
track: testing
kind: module
doc: exercises
slug: 05-test-design
part: 1
tags: [test-design, boundary-value-analysis, equivalence-partitioning, decision-table]
status: draft
updated: 2026-12-16
---

# Exercises: test design

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Classes

List the classes for a ticket by age: 0–6 free, 7–17 half, 18+ full, negative is an error.

<details><summary>Hint</summary>

Edges: -1, 0, 6, 7, 17, 18.

</details>

<details><summary>Solution</summary>

```python
@pytest.mark.parametrize("age, price", [(0, 0), (6, 0), (7, 50), (17, 50), (18, 100)])
def test_price(age, price):
    assert ticket_price(age) == price
```

</details>

## 2. Refactor a test

Rewrite `test_smell` with parametrization.

<details><summary>Hint</summary>

Four rows of a table.

</details>

<details><summary>Solution</summary>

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

## 3. Transitions

An order: `new → paid → shipped`, cancel from `new` and `paid`. Which tests are needed?

<details><summary>Hint</summary>

A state × event table.

</details>

<details><summary>Solution</summary>

```text
allowed: new-pay, new-cancel, paid-ship, paid-cancel
forbidden: new-ship, shipped-cancel, shipped-pay, cancelled-pay, paid-pay
```

</details>
