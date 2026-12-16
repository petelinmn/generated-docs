---
title: "Основы тестирования: продвинутая теория"
lang: ru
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

# Основы тестирования: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Тест, который ничего не проверяет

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

Оба теста зелёные, а функция теряет первый товар. Покрытие строк при этом 100%: выполнить строку ещё не значит проверить её.

## Зависимые тесты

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

Второй тест видит данные первого. Тесты обязаны проходить по одному и в любом порядке.

## Виды тестов

| Вид | Что проверяет | Скорость | Сколько |
|---|---|---|---|
| юнит | функция или класс без внешнего мира | миллисекунды | много |
| интеграционный | код вместе с БД, HTTP, файлами | секунды | меньше |
| E2E | система целиком, как пользователь | десятки секунд | мало |

Это **пирамида тестов**: чем выше уровень, тем дороже тест и тем меньше таких.

## Частые ошибки

- Один тест на всё: при падении непонятно, что сломано.
- Ожидаемое значение, вычисленное тем же алгоритмом, что и в коде.
- Тесты, зависящие от времени, сети и порядка запуска.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [pytest: Get started](https://docs.pytest.org/en/stable/getting-started.html)
- [xUnit.net v3: Getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
