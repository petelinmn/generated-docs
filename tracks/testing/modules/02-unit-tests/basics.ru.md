---
title: "Юнит-тесты: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 02-unit-tests
part: 1
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Юнит-тесты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы тестирования](../01-testing-basics/overview.ru.md) · **Время:** ~3 ч

Модуль о повседневных инструментах юнит-тестов в pytest и xUnit v3. Вывод скопирован из запуска: pytest 9 на Python 3.15, xUnit v3 на .NET 11 SDK.

## Проверяемый код

`account.py`:

```python
class InsufficientFunds(Exception):
    pass


class Account:
    def __init__(self, balance: int = 0) -> None:
        self.balance = balance

    def withdraw(self, amount: int) -> None:
        if amount <= 0:
            raise ValueError("amount must be positive")
        if amount > self.balance:
            raise InsufficientFunds(f"balance is {self.balance}")
        self.balance -= amount
```

## Параметризация и фикстуры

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

Одна функция с `parametrize` даёт отдельный тест на каждый набор: в отчёте 6 тестов из 3 функций. Фикстура `account` вызывается заново для каждого теста.

## То же в xUnit v3

```csharp
#:package xunit.v3@3.*
#:property OutputType=Exe

using Xunit;

public sealed class Account(int balance)
{
    public int Balance { get; private set; } = balance;

    public void Withdraw(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > Balance) throw new InvalidOperationException($"balance is {Balance}");
        Balance -= amount;
    }
}

public class AccountTests
{
    private readonly Account _account = new(100); // a new instance for every test

    [Theory]
    [InlineData(1, 99)]
    [InlineData(100, 0)]
    public void Withdraw_reduces_balance(int amount, int left)
    {
        _account.Withdraw(amount);
        Assert.Equal(left, _account.Balance);
    }

    public static TheoryData<int> Invalid => [0, -5];

    [Theory]
    [MemberData(nameof(Invalid))]
    public void Non_positive_amount_is_rejected(int amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _account.Withdraw(amount));
}
```

```text
xUnit.net v3 In-Process Runner v3.2.2+728c1dce01 (64-bit .NET 11.0.0)
  Discovering: account_tests
  Discovered:  account_tests
  Starting:    account_tests
  Finished:    account_tests (ID = 'b340e5359ae13eeb5b1b3f50cb661c02c77427bf11b168c0dad38a20decc8e3d')
=== TEST EXECUTION SUMMARY ===
   account_tests  Total: 4, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0, Time: 0,128s
```

`[Theory]` с `[InlineData]` или `[MemberData]` — аналог `parametrize`. Конструктор и поля выполняются для каждого теста заново.

## Что запомнить

- Один тест — одно поведение
- Параметризация вместо копий
- Фикстура: подготовка и уборка
- Чем шире scope, тем осторожнее
- xUnit: новый экземпляр на тест

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [pytest: How to use fixtures](https://docs.pytest.org/en/stable/how-to/fixtures.html)
- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [xUnit.net: Shared context between tests](https://xunit.net/docs/shared-context)
- [xUnit.net: What is new in v3](https://xunit.net/docs/getting-started/v3/whats-new)
