---
title: "08 · Testing: basics"
lang: en
track: django
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [django, testing, pytest, test-data, integration-tests]
versions: "Django 6.1, pytest-django 4.14, factory_boy 3.3; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [views](../02-views-urls-templates/basics.en.md), [forms](../05-forms-and-admin/basics.en.md), [testing in Python](../../../python/overview.en.md) · **Time:** ~1 h

## What this module is about

After an edit of the discounts in the "Tea Stall", letters about orders stopped arriving, which was noticed a week later. Checking every page by hand after every edit is impossible. By the end of the module the reader can:

- check rules, pages and forms;
- prepare data once per class;
- make sure that a letter is sent without sending it.

## Model: a rehearsal in an empty theatre

Before a premiere a play is run through on the real stage but without an audience. The scenery is real, and after every scene everything is put back so that the next one starts from the same state. This is how `TestCase` works: real addresses, views and a database, but the database is separate and the changes are rolled back.

```mermaid
flowchart LR
  T[test method] --> C[client]
  C --> A["URL → middleware → view → template"]
  A --> D[(test database)]
  A --> M[mail.outbox]
  T -->|after each test| R[ROLLBACK]
```

## Setup

A small project: the folder `shop` with an empty `__init__.py` (without it Django does not find the tests), models, addresses and settings.

`shop/models.py`:

```python
from django.db import models


class Order(models.Model):
    email = models.EmailField()
    total = models.PositiveIntegerField()
    paid = models.BooleanField(default=False)

    @property
    def discount(self):
        return self.total // 10 if self.total >= 1000 else 0
```

`shop/urls.py` (together with the views for brevity):

```python
from django.core.mail import send_mail
from django.db import transaction
from django.forms import ModelForm
from django.http import HttpResponse, JsonResponse
from django.shortcuts import get_object_or_404, redirect
from django.urls import path

from shop.models import Order


class OrderForm(ModelForm):
    class Meta:
        model = Order
        fields = ["email", "total"]


def create(request):
    form = OrderForm(request.POST)
    if not form.is_valid():
        return JsonResponse(form.errors, status=400)
    with transaction.atomic():
        order = form.save()
        transaction.on_commit(lambda: send_mail("Order", f"Number {order.pk}", None, [order.email]))
    return redirect("order", pk=order.pk)


def detail(request, pk):
    order = get_object_or_404(Order, pk=pk)
    return HttpResponse(f"to pay: {order.total - order.discount}")


urlpatterns = [
    path("orders/", create, name="create"),
    path("orders/<int:pk>/", detail, name="order"),
]
```

`settings.py`:

```python
SECRET_KEY = "only-for-experiments"
ROOT_URLCONF = "shop.urls"
INSTALLED_APPS = ["shop"]
DATABASES = {"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}}
MAILERS = {"default": {"BACKEND": "django.core.mail.backends.console.EmailBackend"}}
DEFAULT_FROM_EMAIL = "shop@example.com"
MIDDLEWARE = []
```

`MAILERS` describes the ways of sending mail and appeared in Django 6.1; the former setting `EMAIL_BACKEND` is deprecated. For the duration of tests Django itself replaces sending with keeping letters in memory.

## Tests

`shop/tests.py`:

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

```bash
python -m django test --settings=settings
```

```text
Creating test database for alias 'default'...
.....
----------------------------------------------------------------------
Ran 5 tests in 12.439s

OK
Destroying test database for alias 'default'...
Found 5 test(s).
System check identified no issues (0 silenced).
```

Walkthrough:

- **`SimpleTestCase`** forbids the database. The discount is computed on an object in memory, so the test is instant. `subTest` shows which case exactly broke.
- **`setUpTestData`** creates an order once per class. Every test works in its own transaction, so the original order is always intact.
- **`self.client`** is a "browser" without a network. `assertContains` checks both the status 200 and the text; `assertRedirects` the redirect and the availability of the new page.
- The letter is sent after the commit (`on_commit`). There is no commit in `TestCase`, so `captureOnCommitCallbacks` runs what was postponed.
- The last test checks a refusal: a 400 response, and a new order did **not** appear.

Django finds tests in `test*.py` files, creates the database `test_<name>`, applies the migrations and removes it at the end.

## When to use

| Criterion | `SimpleTestCase` | `TestCase` | `TransactionTestCase` |
|---|---|---|---|
| database | no | rollback | real `commit`s, clearing tables |
| speed | instant | fast | slow |
| `on_commit` | — | through `captureOnCommitCallbacks` | by itself |
| checking locks | no | no | yes |

## Try it yourself

<details>
<summary>Remove `captureOnCommitCallbacks`. What does the test say?</summary>


`IndexError`: `mail.outbox` is empty, the postponed sending did not run.


</details>

<details>
<summary>Change `self.order.total` in one test and save it. Does another one see it?</summary>


No: the database is rolled back, and `setUpTestData` gives every test a copy of the object.


</details>

## Beginner mistakes

- ❌ Checking only the status 200 → ✅ the text and the state of the database.
- ❌ Addresses as strings everywhere → ✅ `reverse`.
- ❌ One test for everything → ✅ one behaviour, one test.

## Summary

- The test database is created and rolled back by itself.
- The client checks the whole path of a request.
- Refusals are checked just like success.

**Next:** what happens to a request before the view: [module 09](../09-middleware-signals-cache/overview.en.md).

## Related materials

- [Django REST framework](../07-rest-framework/overview.en.md)
- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [Integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md)

## Sources

- [Django: writing and running tests](https://docs.djangoproject.com/en/6.1/topics/testing/overview/)
- [Django: testing tools](https://docs.djangoproject.com/en/6.1/topics/testing/tools/)
