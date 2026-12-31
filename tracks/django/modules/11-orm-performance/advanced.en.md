---
title: "11 · ORM performance: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 11-orm-performance
part: 3
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · ORM performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [PostgreSQL indexes](../../../postgresql/modules/05-indexes/basics.en.md) · **Time:** ~1.5 h

## An index for a query

A seller looks at the ten latest new orders all day:

```python
import project  # noqa: F401

from django.db import connection, models

from shop.models import Order


def plan(title, queryset):
    lines = queryset.explain(analyze=True, costs=False, timing=False, summary=False, buffers=False).splitlines()
    print(title)
    for line in lines:
        print("   ", line)


new_orders = Order.objects.filter(status="new").order_by("-created_at")[:10]
plan("without an index:", new_orders)

index = models.Index(fields=["-created_at"], name="new_orders", condition=models.Q(status="new"))
with connection.schema_editor() as editor:  # in a project: Meta.indexes and a migration
    editor.add_index(Order, index)
plan("a partial index:", new_orders)
```

Walkthrough:

- Without an index the database read all orders and sorted the matching ones (`Seq Scan`, `Sort`).
- A **partial index** contains only new orders in the needed order. The database takes the first ten and stops: the sorting is gone.
- A small table does not show the difference: the planner chooses a full scan even with an index. Check on data of a production size.

| Query | Index |
|---|---|
| `filter(customer=c).order_by("-created_at")` | `fields=["customer", "-created_at"]` |
| `filter(email__iexact=…)` | `Index(Upper("email"), name=…)` |
| `name__icontains` | trigrams: `GinIndex` with `gin_trgm_ops` |
| a rare value of a status | `condition=Q(...)` |

A `ForeignKey` gets an index by itself. Every index slows writing down, so unused ones are removed. On a production database `AddIndexConcurrently` is used in a migration with `atomic = False`.

## Pages

```python
import time

import project  # noqa: F401

from shop.models import Order

orders = Order.objects.order_by("id")

for title, make in (
    ("offset 0", lambda: list(orders[:20])),
    ("offset 199000", lambda: list(orders[199_000:199_020])),
    ("after id 199000", lambda: list(orders.filter(id__gt=199_000)[:20])),
):
    make()  # warm up
    started = time.perf_counter()
    page = make()
    print(f"{title}: starts with {page[0].id}, {(time.perf_counter() - started) * 1000:.1f} ms")
```

`OFFSET` reads and throws away all skipped rows. The filter "after the last shown" goes through the index right to the place. The price: one cannot jump to page 500, and the order must be unambiguous.

## A lost change

Two threads add 100 each to one total of 1000:

```python
from threading import Barrier, Thread

import project  # noqa: F401

from django.db import connection, transaction
from django.db.models import F

from shop.models import Order

start = Barrier(2)


def careless(pk):
    order = Order.objects.get(pk=pk)
    start.wait()  # both threads have read the same value
    order.total += 100
    order.save()


def in_database(pk):
    start.wait()
    Order.objects.filter(pk=pk).update(total=F("total") + 100)


def locked(pk):
    start.wait()
    with transaction.atomic():
        order = Order.objects.select_for_update().get(pk=pk)
        order.total += 100
        order.save(update_fields=["total"])


def run(change):
    def work():
        change(1)
        connection.close()  # every thread has its own connection

    Order.objects.filter(pk=1).update(total=1000)
    threads = [Thread(target=work) for _ in range(2)]
    for thread in threads:
        thread.start()
    for thread in threads:
        thread.join()
    print(change.__name__, Order.objects.get(pk=1).total)


for change in (careless, in_database, locked):
    run(change)
```

- `careless`: both read 1000 and both wrote 1100. One change is **lost**, there is no error.
- `F` entrusts the addition to the database, with one query.
- `select_for_update` takes a lock: the second thread waits and reads the new value. It is needed when Python makes the decision.

## Related materials

- [QuerySet and queries](../04-querysets/overview.en.md)
- [Testing](../08-testing/overview.en.md)
- [SQLAlchemy loading strategies](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)

## Sources

- [Django: indexes](https://docs.djangoproject.com/en/6.1/ref/models/indexes/)
- [Django: select_for_update](https://docs.djangoproject.com/en/6.1/ref/models/querysets/#select-for-update)
- [PostgreSQL: partial indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
