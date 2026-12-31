---
title: "11 · ORM performance"
lang: en
track: django
kind: module
doc: overview
slug: 11-orm-performance
part: 3
levels: [1, 2, 3, 4]
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · ORM performance

🌐 [Русский](overview.ru.md) · **English**

> A slow Django page almost always means extra queries, extra columns or a missing index. Measure first, then fix.

## In short

On 200,000 orders in PostgreSQL the module shows how to count queries, load less, read plans, add indexes and not lose changes with simultaneous work.

## Key ideas

- The number of queries must not depend on the number of rows.
- The `FETCH_PEERS` mode (Django 6.1) brings N+1 down to two queries.
- Sums and filters are computed by the database.
- An index is added for a particular query and checked with a plan.
- `F()` and `select_for_update` protect from lost changes.

## Minimal example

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

## When to use it and when not

| Sign | Means |
|---|---|
| as many queries as rows | `select_related`, `prefetch_related`, `FETCH_PEERS` |
| one query takes long | a plan and an index |
| a lot of memory | `values_list`, `iterator` |
| the page is fast already | change nothing |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | counting queries, fetch modes, less data, work in the database |
| [2. Advanced](advanced.en.md) | indexes and plans, pages by a key, races and locks |
| [3. Expert](expert.en.md) | connections and pools, large selections, a reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 11-orm-performance level 5` |
| 6. Tests | not created yet — `/learn django 11-orm-performance level 6` |

## Related materials

- [QuerySet and queries](../04-querysets/overview.en.md)
- [Testing](../08-testing/overview.en.md)
- [SQLAlchemy loading strategies](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [13 · Performance and pooling (SQLAlchemy)](../../../sqlalchemy/modules/13-performance-and-pooling/overview.en.md)
