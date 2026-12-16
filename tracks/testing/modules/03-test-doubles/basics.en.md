---
title: "Test doubles: basics"
lang: en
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

# Test doubles: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Unit tests](../02-unit-tests/overview.en.md) · **Time:** ~2 h

The module is about isolating code from the database, mail and network without getting brittle tests. The output is copied from a run: pytest 9 on Python 3.15. The C# fragments in the text were not run.

## Code with dependencies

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

Dependencies come as parameters, so they can be replaced.

## Hand-written doubles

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

## Kinds of doubles

| Kind | What it does | What is checked |
|---|---|---|
| dummy | only takes a place | nothing |
| stub | returns prepared values | the result of the code |
| spy | remembers calls | calls after the action |
| mock | verifies expectations | the interaction |
| fake | works in a simplified way (in-memory database) | state |

## What to remember

- Dependencies come from outside
- A stub controls input, a mock checks output
- A fake is often better than a mock
- Mock process boundaries
- Autospec catches typos

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Python: unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
- [NSubstitute: Getting started](https://nsubstitute.github.io/help/getting-started/)
