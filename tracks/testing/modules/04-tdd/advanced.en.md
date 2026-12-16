---
title: "TDD: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 04-tdd
part: 1
tags: [tdd, red-green-refactor, unit-testing, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# TDD: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A bug first becomes a test

```python
def initials(name: str) -> str:
    return "".join(part[0].upper() for part in name.split(" "))


def test_double_space_bug():  # written before the fix, reproduces the report
    assert initials("ada  lovelace") == "AL"
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
____________________________ test_double_space_bug ____________________________
test_bug.py:6: in test_double_space_bug
    assert initials("ada  lovelace") == "AL"
           ^^^^^^^^^^^^^^^^^^^^^^^^^
test_bug.py:2: in initials
    return "".join(part[0].upper() for part in name.split(" "))
           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
test_bug.py:2: in <genexpr>
    return "".join(part[0].upper() for part in name.split(" "))
                   ^^^^^^^
E   IndexError: string index out of range
=========================== short test summary info ===========================
FAILED test_bug.py::test_double_space_bug - IndexError: string index out of r...
1 failed in 0.65s
```

After the fix (`split()` without an argument):

```python
def initials(name: str) -> str:
    return "".join(part[0].upper() for part in name.split())


def test_double_space_bug():
    assert initials("ada  lovelace") == "AL"
```

```text
.                                                                        [100%]
1 passed in 0.56s
```

Such a test stays and keeps the bug from coming back.

## Tactics

| Tactic | When |
|---|---|
| fake it: return a constant | it is unclear how to generalise |
| triangulation: a second example | the constant stops passing |
| obvious implementation | the solution is obvious |
| test list | write down the cases in advance and go one by one |

## Step size

A cycle takes minutes. If a test stays red for long the step is too big: roll back and take a simpler case.

## Limits

- Exploratory code and UI prototypes: first understand the task, tests later.
- TDD does not design the architecture for you.
- A test per method hampers refactoring: check behaviour.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Martin Fowler: Test Driven Development](https://martinfowler.com/bliki/TestDrivenDevelopment.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
