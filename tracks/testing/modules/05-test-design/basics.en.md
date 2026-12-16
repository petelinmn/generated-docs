---
title: "Test design: basics"
lang: en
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

# Test design: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Unit tests](../02-unit-tests/overview.en.md) · **Time:** ~2 h

The module is about choosing few cases that catch many bugs. The output is copied from a run: pytest 9 on Python 3.15.

## A function with rules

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

## Classes and boundaries

Weight classes: invalid (≤0), light (0;1], heavy (1;30], invalid (>30). Bugs live at the edges:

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

## A decision table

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

`id` makes the report readable:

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

## What to remember

- Cases are chosen, not enumerated
- Bugs live at boundaries
- A test is a specification
- No logic in tests
- Break one rule at a time

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [ISTQB Glossary](https://glossary.istqb.org/)
