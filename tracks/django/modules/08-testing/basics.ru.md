---
title: "08 · Тестирование: базовая теория"
lang: ru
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

# 08 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [представления](../02-views-urls-templates/basics.ru.md), [формы](../05-forms-and-admin/basics.ru.md), [тестирование в Python](../../../python/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

После правки скидок в «Лавке чая» перестали приходить письма о заказах, и заметили это через неделю. Проверять руками каждую страницу после каждой правки невозможно. К концу модуля читатель умеет:

- проверять правила, страницы и формы;
- готовить данные один раз на класс;
- убеждаться, что письмо отправлено, не отправляя его.

## Модель: репетиция в пустом театре

Перед премьерой пьесу проигрывают на настоящей сцене, но без публики. Декорации настоящие, а после каждой сцены всё возвращают на место, чтобы следующая начиналась с того же. Так работает `TestCase`: настоящие адреса, представления и база, но база отдельная, а изменения откатываются.

```mermaid
flowchart LR
  T[test method] --> C[client]
  C --> A["URL → middleware → view → template"]
  A --> D[(test database)]
  A --> M[mail.outbox]
  T -->|after each test| R[ROLLBACK]
```

## Подготовка

Маленький проект: папка `shop` с пустым `__init__.py` (без него Django не найдёт тесты), модели, адреса и настройки.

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

`shop/urls.py` (для краткости вместе с представлениями):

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

`MAILERS` описывает способы отправки почты и появился в Django 6.1; прежняя настройка `EMAIL_BACKEND` устарела. На время тестов Django сам подменяет отправку хранением в памяти.

## Тесты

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

Разбор:

- **`SimpleTestCase`** запрещает базу. Скидка считается по объекту в памяти, поэтому тест мгновенный. `subTest` покажет, какой именно случай сломался.
- **`setUpTestData`** создаёт заказ один раз на класс. Каждый тест работает в своей транзакции, поэтому исходный заказ всегда цел.
- **`self.client`** — «браузер» без сети. `assertContains` проверяет и статус 200, и текст; `assertRedirects` — перенаправление и доступность новой страницы.
- Письмо отправляется после фиксации (`on_commit`). В `TestCase` фиксации нет, поэтому `captureOnCommitCallbacks` выполняет отложенное сам.
- Последний тест проверяет отказ: ответ 400, и новый заказ **не** появился.

Django находит тесты в файлах `test*.py`, создаёт базу `test_<имя>`, накатывает миграции и удаляет её в конце.

## Когда использовать

| Критерий | `SimpleTestCase` | `TestCase` | `TransactionTestCase` |
|---|---|---|---|
| база | нет | откат | настоящие `commit`, очистка таблиц |
| скорость | мгновенно | быстро | медленно |
| `on_commit` | — | через `captureOnCommitCallbacks` | сам |
| проверка блокировок | нет | нет | да |

## Попробуйте сами

<details>
<summary>Уберите `captureOnCommitCallbacks`. Что скажет тест?</summary>


`IndexError`: `mail.outbox` пуст, отложенная отправка не выполнилась.


</details>

<details>
<summary>Измените `self.order.total` в одном тесте и сохраните. Увидит ли это другой?</summary>


Нет: база откатится, а `setUpTestData` отдаёт каждому тесту копию объекта.


</details>

## Ошибки новичка

- ❌ Проверять только статус 200 → ✅ текст и состояние базы.
- ❌ Адреса строками повсюду → ✅ `reverse`.
- ❌ Один тест на всё → ✅ одно поведение — один тест.

## Итоги

- Тестовая база создаётся и откатывается сама.
- Клиент проверяет весь путь запроса.
- Отказы проверяют так же, как успех.

**Дальше:** что происходит с запросом до представления — [модуль 09](../09-middleware-signals-cache/overview.ru.md).

## Связанные материалы

- [Django REST framework](../07-rest-framework/overview.ru.md)
- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [Интеграционные тесты ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md)

## Источники

- [Django: writing and running tests](https://docs.djangoproject.com/en/6.1/topics/testing/overview/)
- [Django: testing tools](https://docs.djangoproject.com/en/6.1/topics/testing/tools/)
