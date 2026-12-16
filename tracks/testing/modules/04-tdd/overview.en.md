---
title: "TDD"
lang: en
track: testing
kind: module
doc: overview
slug: 04-tdd
part: 1
levels: [1, 2, 3, 4]
tags: [tdd, red-green-refactor, unit-testing, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# TDD

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

TDD (test-driven development) means writing the test before the code, in short **red → green → refactor** cycles. The test fixes the desired behaviour, the code is made as simple as possible and then improved under the protection of tests.

## Key ideas

- Test before code
- Small steps
- Red proves the test works
- Refactoring is part of the cycle
- A bug starts with a test

## Minimal example

```python
def to_roman(number):
    return ""  # nothing implemented yet


def test_one():
    assert to_roman(1) == "I"
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
__________________________________ test_one ___________________________________

    def test_one():
>       assert to_roman(1) == "I"
E       AssertionError: assert '' == 'I'
E
E         - I

test_red.py:6: AssertionError
=========================== short test summary info ===========================
FAILED test_red.py::test_one - AssertionError: assert '' == 'I'
1 failed in 0.60s
```

```python
def to_roman(number):
    return "I"  # the simplest thing that passes


def test_one():
    assert to_roman(1) == "I"
```

```text
.                                                                        [100%]
1 passed in 0.54s
```

## When you need this

- **Useful:** clear rules, algorithms, bug fixing.
- **Awkward:** exploration and visual prototypes.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the cycle step by step |
| [2. Advanced](advanced.en.md) | bugs through tests, tactics, limits |
| [3. Expert](expert.en.md) | refactoring, strategies |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: test design](../05-test-design/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
