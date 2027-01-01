---
title: "11 · ORM performance: basics"
lang: en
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

# 11 · ORM performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [QuerySet and N+1](../04-querysets/advanced.en.md), [models](../03-models-and-migrations/basics.en.md) · **Time:** ~1 h

## What this module is about

The list of orders of the "Tea Stall" opened instantly while there were a hundred orders. Now there are two hundred thousand. By the end of the module the reader can:

- find extra queries and remove them;
- load only what is needed;
- give computations to the database.

## Model: trips to a warehouse

Every query is a trip to a warehouse. A bad storekeeper travels for every box separately (N+1), brings a whole rack for the sake of one label (extra columns) and counts the goods at home instead of asking for the total at the warehouse. A good one makes one list and takes only what is needed.

```mermaid
flowchart LR
  P[slow page] --> C{many queries?}
  C -->|yes| J["select_related / prefetch_related / FETCH_PEERS"]
  C -->|no| S{one slow query?}
  S -->|yes| E["explain() → index"]
  S -->|no| L["less data, less Python"]
```

## Setup

```bash
docker run -d --name learn-postgres -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:17-alpine
python -m pip install django "psycopg[binary]"
```

`shop/models.py` (with an empty `__init__.py` next to it):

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

`project.py` creates its own schema and fills it with data:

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

## How many queries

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

Walkthrough:

- "As is": one query for the orders and twenty more for the customers.
- `select_related` takes everything with one query through a `JOIN`. But the fields must be listed in advance.
- **`FETCH_PEERS`** (Django 6.1) at the first access loads the customers for all orders of the same selection at once. No list of fields is needed: handy when a template changes often.
- **`FETCH_RAISE`** forbids hidden queries: the error is visible during development and not on a production server.

## Less data and less Python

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

- For a sum in Python two hundred thousand rows had to be carried and turned into objects. The database returned one number.
- `values_list` creates no objects and does not read the long `about`. `defer` keeps the objects but without the heavy field.
- The time depends on the computer, the ratio matters.

## When to use

| Criterion | `select_related` | `prefetch_related` | `FETCH_PEERS` |
|---|---|---|---|
| queries | 1 | 2 | 2, only if the field was needed |
| reverse relations and M2M | no | yes | no |
| listing fields | yes | yes | no |

Django Debug Toolbar shows queries right on the page; in tests `assertNumQueries` counts them ([module 08](../08-testing/advanced.en.md)).

## Try it yourself

<details>
<summary>Remove the access to `order.customer.name`. How many queries does `FETCH_PEERS` make?</summary>


One: customers are loaded only on demand. `select_related` runs the `JOIN` anyway.


</details>

<details>
<summary>Replace `defer("about")` with `only("name")`. What changes?</summary>


Nothing noticeable: `only` lists what is needed, `defer` what is not. Access to a skipped field makes a separate query.


</details>

## Beginner mistakes

- ❌ Optimizing by eye → ✅ count queries and time first.
- ❌ `len(queryset)` for a number → ✅ `count()`.
- ❌ `if queryset:` for a check → ✅ `exists()`.

## Summary

- The number of queries is constant with any number of rows.
- The needed columns and ready sums instead of whole objects.
- The new fetch mode removes N+1 without listing fields.

**Next:** what to do with work that cannot be made faster: [module 12](../12-async-and-tasks/overview.en.md).

## Related materials

- [QuerySet and queries](../04-querysets/overview.en.md)
- [Testing](../08-testing/overview.en.md)
- [SQLAlchemy loading strategies](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)

## Sources

- [Django: database access optimization](https://docs.djangoproject.com/en/6.1/topics/db/optimization/)
- [Django: fetch modes](https://docs.djangoproject.com/en/6.1/topics/db/fetch-modes/)
