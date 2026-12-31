---
title: "08 · Testing: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 08-testing
part: 2
tags: [django, testing, pytest, test-data, integration-tests]
versions: "Django 6.1, pytest-django 4.14, factory_boy 3.3; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## pytest-django

The same checks are shorter with pytest. `pytest.ini`:

```ini
[pytest]
DJANGO_SETTINGS_MODULE = settings
python_files = test_*.py
pythonpath = .
```

`test_orders.py`:

```python
import factory
import pytest

from shop.models import Order


class OrderFactory(factory.django.DjangoModelFactory):
    class Meta:
        model = Order

    email = factory.Sequence(lambda n: f"customer{n}@example.com")
    total = 500


@pytest.mark.parametrize(("total", "to_pay"), [(500, 500), (1000, 900)])
def test_price(client, db, total, to_pay):
    order = OrderFactory(total=total)
    assert client.get(f"/orders/{order.pk}/").content.decode() == f"to pay: {to_pay}"


def test_letter(client, db, mailoutbox, django_capture_on_commit_callbacks):
    with django_capture_on_commit_callbacks(execute=True):
        client.post("/orders/", {"email": "anna@example.com", "total": 450})
    assert [letter.subject for letter in mailoutbox] == ["Order"]


def test_page_uses_one_query(client, db, django_assert_num_queries):
    order = OrderFactory()
    with django_assert_num_queries(1):
        client.get(f"/orders/{order.pk}/")


def test_forgot_the_database():
    with pytest.raises(RuntimeError, match="Database access not allowed"):
        Order.objects.count()
```

```bash
python -m pytest -q
```

```text
.....                                                                    [100%]
5 passed in 0.62s
```

Walkthrough:

- The fixture `db` allows the database and rolls the changes back. Without it touching the database is an error: the last test shows that. This way it is visible which tests really depend on the database.
- `client`, `mailoutbox`, `django_assert_num_queries` are ready fixtures of the package. `transactional_db` corresponds to `TransactionTestCase`.
- A **factory** creates an object with sensible values; a test names only what matters. `Sequence` makes addresses unique.
- Checking the number of queries catches [N+1](../04-querysets/advanced.en.md) before users do.

## Replacing the environment

| What | How |
|---|---|
| settings | `@override_settings(DEBUG=False)`, the `settings` fixture |
| login | `client.force_login(user)`: without hashing a password |
| files | `SimpleUploadedFile`, `MEDIA_ROOT` in a temporary folder |
| external HTTP | a stub (`responses`, `respx`) and not the real service |
| time | pass the moment as a parameter, or `time-machine` |
| a management command | `call_command("clean", stdout=buffer)` |

## Related materials

- [Django REST framework](../07-rest-framework/overview.en.md)
- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [Integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md)

## Sources

- [pytest-django: helpers](https://pytest-django.readthedocs.io/en/latest/helpers.html)
- [factory_boy: Django](https://factoryboy.readthedocs.io/en/stable/orms.html)
