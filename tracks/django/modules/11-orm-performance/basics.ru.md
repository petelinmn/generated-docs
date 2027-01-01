---
title: "11 · Производительность ORM: базовая теория"
lang: ru
track: django
kind: module
doc: basics
slug: 11-orm-performance
part: 3
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Производительность ORM: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [QuerySet и N+1](../04-querysets/advanced.ru.md), [модели](../03-models-and-migrations/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Список заказов «Лавки чая» открывался мгновенно, пока заказов было сто. Теперь их двести тысяч. К концу модуля читатель умеет:

- находить лишние запросы и убирать их;
- загружать только нужное;
- отдавать расчёты базе.

## Модель: поездки на склад

Каждый запрос — поездка на склад. Плохой кладовщик едет за каждой коробкой отдельно (N+1), привозит весь стеллаж ради одной этикетки (лишние столбцы) и пересчитывает товар дома вместо того, чтобы спросить итог на складе. Хороший составляет один список и берёт только нужное.

```mermaid
flowchart LR
  P[slow page] --> C{many queries?}
  C -->|yes| J["select_related / prefetch_related / FETCH_PEERS"]
  C -->|no| S{one slow query?}
  S -->|yes| E["explain() → index"]
  S -->|no| L["less data, less Python"]
```

## Подготовка

```bash
docker run -d --name learn-postgres -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:17-alpine
python -m pip install django "psycopg[binary]"
```

`shop/models.py` (рядом пустой `__init__.py`):

```python
from django.db import models


class Customer(models.Model):
    name = models.CharField(max_length=50)
    about = models.TextField(default="")


class Order(models.Model):
    customer = models.ForeignKey(Customer, related_name="orders", on_delete=models.CASCADE)
    status = models.CharField(max_length=10, default="new")
    total = models.PositiveIntegerField()
    created_at = models.DateTimeField()
```

`project.py` создаёт свою схему и наполняет её данными:

```python
import django
from django.conf import settings

settings.configure(
    DEBUG=True,  # Django records queries only in this mode
    USE_TZ=True,
    INSTALLED_APPS=["shop"],
    DATABASES={
        "default": {
            "ENGINE": "django.db.backends.postgresql",
            "HOST": "127.0.0.1", "PORT": 5432,
            "NAME": "postgres", "USER": "postgres", "PASSWORD": "postgres",
            "OPTIONS": {"options": "-c search_path=django_perf"},
        }
    },
)
django.setup()

from django.core.management import call_command
from django.db import connection

with connection.cursor() as cursor:
    cursor.execute("DROP SCHEMA IF EXISTS django_perf CASCADE")
    cursor.execute("CREATE SCHEMA django_perf")
call_command("migrate", run_syncdb=True, verbosity=0)
with connection.cursor() as cursor:
    cursor.execute("""
        INSERT INTO shop_customer (name, about)
        SELECT 'customer ' || n, repeat('long story ', 200) FROM generate_series(1, 1000) n""")
    cursor.execute("""
        INSERT INTO shop_order (customer_id, status, total, created_at)
        SELECT 1 + n % 1000, CASE WHEN n % 100 = 0 THEN 'new' ELSE 'done' END,
               100 + n % 900, timestamptz '2026-01-01' + n * interval '1 minute'
        FROM generate_series(1, 200000) n""")
    cursor.execute("ANALYZE")
```

## Сколько запросов

```python
import project  # noqa: F401

from django.core.exceptions import FieldFetchBlocked
from django.db import connection, models
from django.test.utils import CaptureQueriesContext

from shop.models import Order


def show(title, orders):
    with CaptureQueriesContext(connection) as queries:
        for order in orders:
            order.customer.name
    print(f"{title}: {len(queries)} queries")


latest = Order.objects.order_by("-id")
show("as is", latest[:20])
show("select_related", latest.select_related("customer")[:20])
show("FETCH_PEERS", latest.fetch_mode(models.FETCH_PEERS)[:20])
try:
    show("FETCH_RAISE", latest.fetch_mode(models.FETCH_RAISE)[:20])
except FieldFetchBlocked as error:
    print("FETCH_RAISE:", error)
```

Разбор:

- «Как есть»: один запрос за заказами и ещё двадцать за покупателями.
- `select_related` берёт всё одним запросом через `JOIN`. Но поля нужно перечислить заранее.
- **`FETCH_PEERS`** (Django 6.1) при первом обращении загружает покупателей сразу для всех заказов из той же выборки. Списка полей не нужно: удобно, когда шаблон меняют часто.
- **`FETCH_RAISE`** запрещает скрытые запросы: ошибка видна при разработке, а не на рабочем сервере.

## Меньше данных и меньше Python

```python
import time

import project  # noqa: F401

from django.db.models import Count, Sum

from shop.models import Customer, Order


def timed(title, function):
    started = time.perf_counter()
    result = function()
    print(f"{title}: {result}, {(time.perf_counter() - started) * 1000:.0f} ms")


timed("sum in Python", lambda: sum(order.total for order in Order.objects.all()))
timed("sum in the database", lambda: Order.objects.aggregate(Sum("total"))["total__sum"])

timed("whole customers", lambda: sum(len(c.name) for c in Customer.objects.all()))
timed("only names", lambda: sum(len(n) for n in Customer.objects.values_list("name", flat=True)))

best = Customer.objects.annotate(count=Count("orders"), spent=Sum("orders__total")).order_by("-spent", "id")
print([(c.name, c.count, c.spent) for c in best.defer("about")[:2]])
```

- Для суммы в Python пришлось перевезти и превратить в объекты двести тысяч строк. База вернула одно число.
- `values_list` не создаёт объекты и не читает длинный `about`. `defer` оставляет объекты, но без тяжёлого поля.
- Время зависит от компьютера, важно соотношение.

## Когда использовать

| Критерий | `select_related` | `prefetch_related` | `FETCH_PEERS` |
|---|---|---|---|
| запросов | 1 | 2 | 2, только если поле понадобилось |
| обратные связи и M2M | нет | да | нет |
| перечислять поля | да | да | нет |

Django Debug Toolbar показывает запросы прямо на странице; в тестах их считает `assertNumQueries` ([модуль 08](../08-testing/advanced.ru.md)).

## Попробуйте сами

<details>
<summary>Уберите обращение к `order.customer.name`. Сколько запросов сделает `FETCH_PEERS`?</summary>


Один: покупатели загружаются только по требованию. `select_related` всё равно выполнит `JOIN`.


</details>

<details>
<summary>Замените `defer("about")` на `only("name")`. Что изменится?</summary>


Ничего заметного: `only` перечисляет нужное, `defer` — ненужное. Обращение к пропущенному полю сделает отдельный запрос.


</details>

## Ошибки новичка

- ❌ Оптимизировать на глаз → ✅ сначала посчитать запросы и время.
- ❌ `len(queryset)` ради числа → ✅ `count()`.
- ❌ `if queryset:` ради проверки → ✅ `exists()`.

## Итоги

- Число запросов постоянно при любом числе строк.
- Нужные столбцы и готовые суммы вместо целых объектов.
- Новый режим загрузки убирает N+1 без перечисления полей.

**Дальше:** что делать с работой, которую нельзя ускорить, — [модуль 12](../12-async-and-tasks/overview.ru.md).

## Связанные материалы

- [QuerySet и запросы](../04-querysets/overview.ru.md)
- [Тестирование](../08-testing/overview.ru.md)
- [Стратегии загрузки SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)

## Источники

- [Django: database access optimization](https://docs.djangoproject.com/en/6.1/topics/db/optimization/)
- [Django: fetch modes](https://docs.djangoproject.com/en/6.1/topics/db/fetch-modes/)
