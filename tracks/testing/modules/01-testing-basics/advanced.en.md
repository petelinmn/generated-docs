---
title: "Testing fundamentals: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 01-testing-basics
part: 1
tags: [testing, unit-testing, test-pyramid, arrange-act-assert, first-principles]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Testing fundamentals: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A test that checks nothing

```python
def total(prices):
    return sum(prices[1:])  # bug: skips the first item


def test_total_runs():
    total([10, 20])  # no assertion: passes with any result


def test_total_is_positive():
    assert total([10, 20]) > 0  # too weak to notice the bug
```

```text
..                                                                       [100%]
2 passed in 0.68s
```

Both tests are green while the function loses the first item. Line coverage is 100%: executing a line is not checking it.

## Dependent tests

```python
ITEMS = []


def add(item):
    ITEMS.append(item)
    return len(ITEMS)


def test_first_item():
    assert add("pen") == 1


def test_another_first_item():
    assert add("book") == 1
```

```text
.F                                                                       [100%]
================================== FAILURES ===================================
___________________________ test_another_first_item ___________________________

    def test_another_first_item():
>       assert add("book") == 1
E       AssertionError: assert 2 == 1
E        +  where 2 = add('book')

test_shared.py:14: AssertionError
=========================== short test summary info ===========================
FAILED test_shared.py::test_another_first_item - AssertionError: assert 2 == 1
1 failed, 1 passed in 0.62s
```

The second test sees the data of the first. Tests must pass one by one and in any order.

## Kinds of tests

| Kind | What it checks | Speed | How many |
|---|---|---|---|
| unit | a function or class without the outside world | milliseconds | many |
| integration | code together with a database, HTTP, files | seconds | fewer |
| E2E | the whole system, as a user | tens of seconds | few |

This is the **test pyramid**: the higher the level, the more expensive the test and the fewer there are.

## Common mistakes

- One test for everything: on failure it is unclear what broke.
- An expected value computed with the same algorithm as in the code.
- Tests that depend on time, network and run order.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [pytest: Get started](https://docs.pytest.org/en/stable/getting-started.html)
- [xUnit.net v3: Getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
