---
title: "Юнит-тесты"
lang: ru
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

# Юнит-тесты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Юнит-тест проверяет одну функцию или класс без внешнего мира. **Параметризация** прогоняет одну проверку на многих входах, **фикстуры** готовят окружение и убирают за тестом. В xUnit роль фикстуры играет конструктор и `IClassFixture<T>`.

## Ключевые идеи

- Один тест — одно поведение
- Параметризация вместо копий
- Фикстура: подготовка и уборка
- Чем шире scope, тем осторожнее
- xUnit: новый экземпляр на тест

## Минимальный пример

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

## Когда это нужно

- **Нужно:** логика с ветвлениями и границами.
- **Мало:** проверить, что части системы соединяются, — нужны интеграционные тесты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | параметризация и фикстуры |
| [2. Продвинутая](advanced.ru.md) | scope, встроенные фикстуры, общий контекст |
| [3. Экспертная](expert.ru.md) | граф фикстур, параллельность |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: тестовые дублёры](../03-test-doubles/overview.ru.md)
- [Python](../../../python/overview.ru.md)
- [C#](../../../csharp/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
