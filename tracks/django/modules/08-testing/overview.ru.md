---
title: "08 · Тестирование"
lang: ru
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

# 08 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Django создаёт отдельную тестовую базу, каждый тест выполняет в откатываемой транзакции, а клиент отправляет запросы прямо в приложение, без сервера.

## Коротко

Модуль показывает `TestCase`, клиент, проверку форм и писем, pytest-django, фабрики данных и контроль числа запросов.

## Ключевые идеи

- Правила без базы проверяют в `SimpleTestCase`: это мгновенно.
- `TestCase` откатывает изменения после каждого теста.
- Клиент проверяет адрес, middleware, представление и шаблон вместе.
- Письма складываются в `mail.outbox`, а не уходят.
- Число запросов — тоже поведение, его можно проверить.

## Минимальный пример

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

## Когда использовать и когда нет

| Что проверяется | Класс |
|---|---|
| расчёт, форма без базы | `SimpleTestCase` |
| представления и модели | `TestCase` |
| настоящие `commit` и блокировки | `TransactionTestCase` |
| JavaScript в браузере | `LiveServerTestCase` и Playwright |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `TestCase`, клиент, проверка страниц и форм |
| [2. Продвинутая теория](advanced.ru.md) | pytest-django, фабрики, почта, время, число запросов |
| [3. Экспертная теория](expert.ru.md) | виды тестовых классов, скорость, `on_commit`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 08-testing level 5` |
| 6. Тесты | пока не создан — `/learn django 08-testing level 6` |

## Связанные материалы

- [Django REST framework](../07-rest-framework/overview.ru.md)
- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [Интеграционные тесты ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md)
- [09 · Тестирование (FastAPI)](../../../fastapi/modules/09-testing/overview.ru.md)
- [10 · Тестирование (SQLAlchemy)](../../../sqlalchemy/modules/10-testing/overview.ru.md)
