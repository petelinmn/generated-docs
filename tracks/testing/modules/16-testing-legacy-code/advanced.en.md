---
title: "Testing legacy code: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Testing legacy code: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Refactoring under protection

```python
def old(total, vip):
    if vip:
        total = total * 0.9
    if total > 1000:
        total -= 50
    return round(total, 2)


def new(total, vip):
    if total > 1000:  # "harmless" reordering of the two rules
        total -= 50
    if vip:
        total = total * 0.9
    return round(total, 2)


def test_refactoring_keeps_behaviour():
    for total in (0, 100, 1000, 1001, 1200, 2000):
        for vip in (False, True):
            assert new(total, vip) == old(total, vip), (total, vip)
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
______________________ test_refactoring_keeps_behaviour _______________________
test_refactor.py:20: in test_refactoring_keeps_behaviour
    assert new(total, vip) == old(total, vip), (total, vip)
E   AssertionError: (1001, True)
E   assert 855.9 == 900.9
E    +  where 855.9 = new(1001, True)
E    +  and   900.9 = old(1001, True)
=========================== short test summary info ===========================
FAILED test_refactor.py::test_refactoring_keeps_behaviour - AssertionError: (...
1 failed in 0.68s
```

A "harmless" reordering of rules changed behaviour; the test named the concrete input.

## Seams

A seam is a place where behaviour can be changed without editing the code right there: a parameter, an import, a virtual method, an interface.

| Technique | Essence |
|---|---|
| sprout method | write new logic as a separate tested function |
| wrap method | wrap the old method with a new one |
| extract interface | pull out an interface for a dependency |
| parameterize constructor | pass the dependency from outside |
| subclass and override | replace a method in a test subclass |

```python
def price_after_discount(total: float, vip: bool) -> float:  # "sprout": new code, tested
    return total * 0.9 if vip else total


def test_vip_discount():
    assert price_after_discount(100, vip=True) == 90
```

```text
.                                                                        [100%]
1 passed in 0.71s
```

## Order of work

1. Find what to change and where to check it.
2. Pin behaviour with tests.
3. Break dependencies with minimal mechanical edits.
4. Change and refactor in small steps with commits.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Michael Feathers: Working Effectively with Legacy Code](https://www.oreilly.com/library/view/working-effectively-with/0131177052/)
- [Martin Fowler: Legacy Seam](https://martinfowler.com/bliki/LegacySeam.html)
- [ApprovalTests](https://approvaltests.com/)
