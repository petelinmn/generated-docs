---
title: "08 · Тестирование: продвинутая теория"
lang: ru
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

# 08 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## pytest-django

Те же проверки короче на pytest. `pytest.ini`:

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

Разбор:

- Фикстура `db` разрешает базу и откатывает изменения. Без неё обращение к базе — ошибка: последний тест это показывает. Так видно, какие тесты действительно зависят от базы.
- `client`, `mailoutbox`, `django_assert_num_queries` — готовые фикстуры пакета. `transactional_db` соответствует `TransactionTestCase`.
- **Фабрика** (factory) создаёт объект с разумными значениями; тест называет только важное. `Sequence` делает адреса уникальными.
- Проверка числа запросов ловит [N+1](../04-querysets/advanced.ru.md) раньше пользователей.

## Подмена окружения

| Что | Как |
|---|---|
| настройки | `@override_settings(DEBUG=False)`, фикстура `settings` |
| вход | `client.force_login(user)`: без хеширования пароля |
| файлы | `SimpleUploadedFile`, `MEDIA_ROOT` во временной папке |
| внешний HTTP | заглушка (`responses`, `respx`), а не настоящий сервис |
| время | передавать момент параметром или `time-machine` |
| команда управления | `call_command("clean", stdout=buffer)` |

## Связанные материалы

- [Django REST framework](../07-rest-framework/overview.ru.md)
- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [Интеграционные тесты ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md)

## Источники

- [pytest-django: helpers](https://pytest-django.readthedocs.io/en/latest/helpers.html)
- [factory_boy: Django](https://factoryboy.readthedocs.io/en/stable/orms.html)
