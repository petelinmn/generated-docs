---
title: "Exercises: test doubles"
lang: en
track: testing
kind: module
doc: exercises
slug: 03-test-doubles
part: 1
tags: [test-doubles, mocking, stub, fake, spy]
status: draft
updated: 2026-12-16
---

# Exercises: test doubles

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Your own stub

Write a repository that always raises `TimeoutError` and check that the error reaches the caller.

<details><summary>Hint</summary>

`pytest.raises`.

</details>

<details><summary>Solution</summary>

```python
class BrokenOrders:
    def get(self, order_id):
        raise TimeoutError("db")


def test_timeout_is_not_swallowed():
    with pytest.raises(TimeoutError):
        send_receipt(1, BrokenOrders(), SpyMailer())
```

</details>

## 2. Autospec

Replace `Mock` in the brittle test and remove the extra check.

<details><summary>Hint</summary>

Check the message.

</details>

<details><summary>Solution</summary>

```python
from unittest.mock import Mock, create_autospec

from orders import Mailer, Order, OrderRepository, send_receipt


def test_with_mocks():
    repository = create_autospec(OrderRepository, instance=True)
    repository.get.return_value = Order(1, "a@example.com", 30)  # stub
    mailer = create_autospec(Mailer, instance=True)              # mock

    send_receipt(1, repository, mailer)

    mailer.send.assert_called_once_with("a@example.com", "Receipt for order 1: 30")


def test_plain_mock_accepts_a_typo():
    mailer = Mock()
    mailer.sned("x", "y")  # no such method, but no error
    assert mailer.sned.called
```

</details>

## 3. A clock

A function checks whether an invoice is overdue. Make the time replaceable.

<details><summary>Hint</summary>

A `today` parameter.

</details>

<details><summary>Solution</summary>

```python
def is_overdue(due, today):
    return today > due


def test_due_day_is_not_overdue():
    day = date(2026, 1, 1)
    assert not is_overdue(day, today=day)
```

</details>
