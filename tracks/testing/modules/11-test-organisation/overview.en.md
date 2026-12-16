---
title: "Test organisation"
lang: en
track: testing
kind: module
doc: overview
slug: 11-test-organisation
part: 2
levels: [1, 2, 3, 4]
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
versions: "Python 3.15, pytest 9, pytest-xdist 3.9"
status: draft
updated: 2026-12-16
---

# Test organisation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A test suite is code that needs maintenance too. Test data **builders** remove noise, the structure mirrors the structure of the code, **markers** split tests by speed, **parallel runs** keep feedback fast.

## Key ideas

- Tests are maintained like code
- Builders remove noise
- Marks split the suite
- Fast feedback
- Parallelism demands isolation

## Minimal example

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

## When you need this

- **Needed:** a suite of hundreds of tests and several people.
- **Too early:** five tests need no architecture.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | builders and structure |
| [2. Advanced](advanced.en.md) | markers, parallelism, slow tests |
| [3. Expert](expert.en.md) | xdist and CI stages |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: E2E and UI tests](../12-e2e-and-ui-tests/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Test design](../05-test-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
