---
title: "Test design"
lang: en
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

# Test design

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

All inputs cannot be checked, so cases are chosen. **Equivalence classes** split inputs into groups with the same behaviour, **boundary values** check the edges of the groups, a **decision table** lists combinations of conditions. A good test reads like a specification.

## Key ideas

- Cases are chosen, not enumerated
- Bugs live at boundaries
- A test is a specification
- No logic in tests
- Break one rule at a time

## Minimal example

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

## When you need this

- **Needed:** rules with thresholds and combinations.
- **Excessive:** enumerating all combinations of trivial code.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | classes, boundaries, decision table |
| [2. Advanced](advanced.en.md) | anti-patterns and readability |
| [3. Expert](expert.en.md) | pairwise, states, coverage |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: integration tests](../06-integration-tests/overview.en.md)
- [TDD](../04-tdd/overview.en.md)
- [Track glossary](../../glossary.en.md)
