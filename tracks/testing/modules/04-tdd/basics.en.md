---
title: "TDD: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 04-tdd
part: 1
tags: [tdd, red-green-refactor, unit-testing, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# TDD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Unit tests](../02-unit-tests/overview.en.md) · **Time:** ~2 h

The module shows the TDD cycle step by step on converting numbers to Roman notation. The output is copied from a run: pytest 9 on Python 3.15.

## Red: the test before the code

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

Seeing the failure matters: it means the test checks what is needed.

## Green: the simplest solution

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

Returning a constant is a legal step: the next test will force generalisation.

## Generalising

```python
def to_roman(number):
    return "I" * number


def test_small_numbers():
    assert [to_roman(n) for n in (1, 2, 3)] == ["I", "II", "III"]


def test_five():
    assert to_roman(5) == "V"
```

```text
.F                                                                       [100%]
================================== FAILURES ===================================
__________________________________ test_five __________________________________

    def test_five():
>       assert to_roman(5) == "V"
E       AssertionError: assert 'IIIII' == 'V'
E
E         - V
E         + IIIII

test_repeat.py:10: AssertionError
=========================== short test summary info ===========================
FAILED test_repeat.py::test_five - AssertionError: assert 'IIIII' == 'V'
1 failed, 1 passed in 0.58s
```

Numbers 1–3 already work, `5` demands a new rule.

## The result after several cycles

```python
import pytest

SYMBOLS = [(1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"), (90, "XC"),
           (50, "L"), (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")]


def to_roman(number: int) -> str:
    if not 1 <= number <= 3999:
        raise ValueError("number must be in 1..3999")
    result = ""
    for value, symbol in SYMBOLS:
        count, number = divmod(number, value)
        result += symbol * count
    return result


@pytest.mark.parametrize("number, roman", [
    (1, "I"), (3, "III"), (4, "IV"), (5, "V"), (9, "IX"),
    (40, "XL"), (1987, "MCMLXXXVII"), (3999, "MMMCMXCIX"),
])
def test_to_roman(number, roman):
    assert to_roman(number) == roman


@pytest.mark.parametrize("number", [0, 4000])
def test_out_of_range(number):
    with pytest.raises(ValueError):
        to_roman(number)
```

```text
..........                                                               [100%]
10 passed in 0.58s
```

The rules appeared as data, not as a ladder of `if`s: that is the result of refactoring.

## What to remember

- Test before code
- Small steps
- Red proves the test works
- Refactoring is part of the cycle
- A bug starts with a test

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Martin Fowler: Test Driven Development](https://martinfowler.com/bliki/TestDrivenDevelopment.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
