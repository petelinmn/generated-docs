---
title: "Тестовые дублёры: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 03-test-doubles
part: 1
tags: [test-doubles, mocking, stub, fake, spy]
versions: "Python 3.15, pytest 9, .NET 11"
status: draft
updated: 2026-12-16
---

# Тестовые дублёры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Юнит-тесты](../02-unit-tests/overview.ru.md) · **Время:** ~2 ч

Модуль о том, как изолировать код от базы, почты и сети и не получить хрупкие тесты. Вывод скопирован из запуска: pytest 9 на Python 3.15. Фрагменты на C# в тексте не запускались.

## Код с зависимостями

`orders.py`:

```python
from dataclasses import dataclass
from typing import Protocol


@dataclass
class Order:
    id: int
    email: str
    total: int


class OrderRepository(Protocol):
    def get(self, order_id: int) -> Order | None: ...


class Mailer(Protocol):
    def send(self, to: str, subject: str) -> None: ...


def send_receipt(order_id: int, repository: OrderRepository, mailer: Mailer) -> bool:
    order = repository.get(order_id)
    if order is None:
        return False
    mailer.send(order.email, f"Receipt for order {order.id}: {order.total}")
    return True
```

Зависимости приходят параметрами — поэтому их можно заменить.

## Свои дублёры

```python
from orders import Order, send_receipt


class InMemoryOrders:  # fake: a real, simplified implementation
    def __init__(self, *orders):
        self.orders = {o.id: o for o in orders}

    def get(self, order_id):
        return self.orders.get(order_id)


class SpyMailer:  # spy: records calls
    def __init__(self):
        self.sent = []

    def send(self, to, subject):
        self.sent.append((to, subject))


def test_sends_receipt_to_the_customer():
    mailer = SpyMailer()
    assert send_receipt(1, InMemoryOrders(Order(1, "a@example.com", 30)), mailer)
    assert mailer.sent == [("a@example.com", "Receipt for order 1: 30")]


def test_unknown_order_sends_nothing():
    mailer = SpyMailer()
    assert not send_receipt(2, InMemoryOrders(), mailer)
    assert mailer.sent == []
```

```text
..                                                                       [100%]
2 passed in 0.56s
```

## Виды дублёров

| Вид | Что делает | Что проверяют |
|---|---|---|
| dummy | только занимает место | ничего |
| stub | возвращает заготовленное | результат кода |
| spy | запоминает вызовы | вызовы после действия |
| mock | проверяет ожидания | взаимодействие |
| fake | работает упрощённо (БД в памяти) | состояние |

## Что запомнить

- Зависимости приходят извне
- Stub управляет входом, mock проверяет выход
- Fake часто лучше мока
- Мокайте границы процесса
- Autospec ловит опечатки

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Python: unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
- [NSubstitute: Getting started](https://nsubstitute.github.io/help/getting-started/)
