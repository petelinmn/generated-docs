---
title: "08 · Testing"
lang: en
track: django
kind: module
doc: overview
slug: 08-testing
part: 2
levels: [1, 2, 3, 4]
tags: [django, testing, pytest, test-data, integration-tests]
versions: "Django 6.1, pytest-django 4.14, factory_boy 3.3; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Testing

🌐 [Русский](overview.ru.md) · **English**

> Django creates a separate test database, runs every test in a rolled back transaction, and the client sends requests right into the application, without a server.

## In short

The module shows `TestCase`, the client, checking forms and letters, pytest-django, data factories and controlling the number of queries.

## Key ideas

- Rules without a database are checked in `SimpleTestCase`: it is instant.
- `TestCase` rolls the changes back after every test.
- The client checks the address, middleware, the view and the template together.
- Letters are put into `mail.outbox` and do not leave.
- The number of queries is behaviour too, it can be checked.

## Minimal example

```python
from django.core import mail
from django.test import SimpleTestCase, TestCase
from django.urls import reverse

from shop.models import Order


class DiscountTests(SimpleTestCase):  # no database at all
    def test_discount_starts_at_1000(self):
        for total, expected in [(999, 0), (1000, 100), (2500, 250)]:
            with self.subTest(total=total):
                self.assertEqual(Order(total=total).discount, expected)


class OrderPageTests(TestCase):
    @classmethod
    def setUpTestData(cls):
        cls.order = Order.objects.create(email="anna@example.com", total=2000)

    def test_shows_the_discounted_price(self):
        response = self.client.get(reverse("order", args=[self.order.pk]))
        self.assertContains(response, "to pay: 1800")

    def test_unknown_order_is_404(self):
        self.assertEqual(self.client.get("/orders/999/").status_code, 404)

    def test_creates_an_order_and_sends_a_letter(self):
        with self.captureOnCommitCallbacks(execute=True):
            response = self.client.post(reverse("create"), {"email": "boris@example.com", "total": 450})
        created = Order.objects.get(email="boris@example.com")
        self.assertRedirects(response, reverse("order", args=[created.pk]))
        self.assertEqual(mail.outbox[0].to, ["boris@example.com"])

    def test_wrong_email_changes_nothing(self):
        response = self.client.post(reverse("create"), {"email": "nonsense", "total": 450})
        self.assertEqual(response.status_code, 400)
        self.assertIn("email", response.json())
        self.assertEqual(Order.objects.count(), 1)
```

## When to use it and when not

| What is checked | Class |
|---|---|
| a computation, a form without a database | `SimpleTestCase` |
| views and models | `TestCase` |
| real `commit`s and locks | `TransactionTestCase` |
| JavaScript in a browser | `LiveServerTestCase` and Playwright |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `TestCase`, the client, checking pages and forms |
| [2. Advanced](advanced.en.md) | pytest-django, factories, mail, time, the number of queries |
| [3. Expert](expert.en.md) | kinds of test classes, speed, `on_commit`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 08-testing level 5` |
| 6. Tests | not created yet — `/learn django 08-testing level 6` |

## Related materials

- [Django REST framework](../07-rest-framework/overview.en.md)
- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [Integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md)
- [09 · Testing (FastAPI)](../../../fastapi/modules/09-testing/overview.en.md)
- [10 · Testing (SQLAlchemy)](../../../sqlalchemy/modules/10-testing/overview.en.md)
