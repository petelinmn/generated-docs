---
title: "Тестовые дублёры"
lang: ru
track: testing
kind: module
doc: overview
slug: 03-test-doubles
part: 1
levels: [1, 2, 3, 4]
tags: [test-doubles, mocking, stub, fake, spy]
versions: "Python 3.15, pytest 9, .NET 11"
status: draft
updated: 2026-12-16
---

# Тестовые дублёры

🌐 **Русский** · [English](overview.en.md)

## Коротко

Дублёр заменяет медленную или неудобную зависимость в тесте. **Stub** отдаёт заготовленные ответы, **spy** записывает вызовы, **mock** заранее знает ожидаемые вызовы, **fake** — упрощённая рабочая реализация, **dummy** просто заполняет параметр. Чем больше моков проверяют внутренние вызовы, тем более хрупкий тест.

## Ключевые идеи

- Зависимости приходят извне
- Stub управляет входом, mock проверяет выход
- Fake часто лучше мока
- Мокайте границы процесса
- Autospec ловит опечатки

## Минимальный пример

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

## Когда это нужно

- **Нужно:** сеть, почта, платежи, время.
- **Не нужно:** чистые функции и простые объекты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | свои stub, spy и fake |
| [2. Продвинутая](advanced.ru.md) | `unittest.mock`, autospec, хрупкие тесты |
| [3. Экспертная](expert.ru.md) | как устроены моки, школы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: TDD](../04-tdd/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
