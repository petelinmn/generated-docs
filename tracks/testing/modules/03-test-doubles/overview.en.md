---
title: "Test doubles"
lang: en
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

# Test doubles

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A double replaces a slow or awkward dependency in a test. A **stub** gives canned answers, a **spy** records calls, a **mock** knows the expected calls, a **fake** is a simplified working implementation, a **dummy** only fills a parameter. The more mocks check internal calls, the more brittle the test.

## Key ideas

- Dependencies come from outside
- A stub controls input, a mock checks output
- A fake is often better than a mock
- Mock process boundaries
- Autospec catches typos

## Minimal example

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

## When you need this

- **Needed:** network, mail, payments, time.
- **Not needed:** pure functions and simple objects.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | hand-written stub, spy and fake |
| [2. Advanced](advanced.en.md) | `unittest.mock`, autospec, brittle tests |
| [3. Expert](expert.en.md) | how mocks work, the schools |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: TDD](../04-tdd/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
