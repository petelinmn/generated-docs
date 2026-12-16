---
title: "Test design: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 05-test-design
part: 1
tags: [test-design, boundary-value-analysis, equivalence-partitioning, decision-table]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Test design: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Anti-pattern: logic in a test

```python
from shipping import shipping_cost


def test_shipping():  # many behaviours, logic in the test
    for total in (0, 100):
        for express in (False, True):
            expected = 0 if total >= 100 and not express else (10 if express else 5)
            assert shipping_cost(1, express, total) == expected
```

```text
.                                                                        [100%]
1 passed in 0.54s
```

The test is green, but the expected value is computed with a copy of the rule, and the first failure hides the other cases. An explicit table as above is needed.

## Readable failures

```python
def test_diff_is_readable():
    actual = {"id": 7, "items": ["pen", "ink"], "paid": False}
    assert actual == {"id": 7, "items": ["pen", "paper"], "paid": False}
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
____________________________ test_diff_is_readable ____________________________

    def test_diff_is_readable():
        actual = {"id": 7, "items": ["pen", "ink"], "paid": False}
>       assert actual == {"id": 7, "items": ["pen", "paper"], "paid": False}
E       AssertionError: assert {'id': 7, 'it...'paid': False} == {'id': 7, 'it...'paid': False}
E
E         Omitting 2 identical items, use -vv to show
E         Differing items:
E         {'items': ['pen', 'ink']} != {'items': ['pen', 'paper']}
E         Use -v to get more diff

test_message.py:3: AssertionError
=========================== short test summary info ===========================
FAILED test_message.py::test_diff_is_readable - AssertionError: assert {'id':...
1 failed in 0.61s
```

pytest shows where structures differ, so compare whole objects.

## Test smells

| Smell | What to do |
|---|---|
| long setup | a builder or object factory |
| `if`, loops, calculations | parametrization with explicit values |
| a name like `test_1` | a name about behaviour |
| unexplained numbers | named values |
| one test for everything | a test per behaviour |

## What else to check

Empty, one, many; `None`; zeros and negatives; duplicates; Unicode and spaces; state transitions (paying a cancelled order); errors of dependencies.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [ISTQB Glossary](https://glossary.istqb.org/)
