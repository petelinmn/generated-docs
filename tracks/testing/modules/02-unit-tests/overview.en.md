---
title: "Unit tests"
lang: en
track: testing
kind: module
doc: overview
slug: 02-unit-tests
part: 1
levels: [1, 2, 3, 4]
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Unit tests

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A unit test checks one function or class without the outside world. **Parametrization** runs one check on many inputs, **fixtures** prepare the environment and clean up after the test. In xUnit the constructor and `IClassFixture<T>` play the role of a fixture.

## Key ideas

- One test — one behaviour
- Parametrize instead of copying
- A fixture: setup and cleanup
- The wider the scope, the more care
- xUnit: a new instance per test

## Minimal example

```python
import pytest

from account import Account, InsufficientFunds


@pytest.fixture
def account():
    return Account(balance=100)


@pytest.mark.parametrize("amount, left", [(1, 99), (50, 50), (100, 0)])
def test_withdraw_reduces_balance(account, amount, left):
    account.withdraw(amount)
    assert account.balance == left


@pytest.mark.parametrize("amount", [0, -5])
def test_non_positive_amount_is_rejected(account, amount):
    with pytest.raises(ValueError):
        account.withdraw(amount)


def test_overdraft_keeps_balance(account):
    with pytest.raises(InsufficientFunds, match="balance is 100"):
        account.withdraw(101)
    assert account.balance == 100
```

```text
......                                                                   [100%]
6 passed in 0.57s
```

## When you need this

- **Needed:** logic with branches and boundaries.
- **Not enough:** to check that the parts of a system fit together, integration tests are needed.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | parametrization and fixtures |
| [2. Advanced](advanced.en.md) | scope, built-in fixtures, shared context |
| [3. Expert](expert.en.md) | the fixture graph, parallelism |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: test doubles](../03-test-doubles/overview.en.md)
- [Python](../../../python/overview.en.md)
- [C#](../../../csharp/overview.en.md)
- [Track glossary](../../glossary.en.md)
