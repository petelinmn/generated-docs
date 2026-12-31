---
title: "11 · ORM performance: expert"
lang: en
track: django
kind: module
doc: expert
slug: 11-orm-performance
part: 3
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · ORM performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Large selections

```python
import tracemalloc

import project  # noqa: F401

from shop.models import Order

for title, orders in (
    ("all()", Order.objects.all()),
    ("iterator()", Order.objects.iterator(chunk_size=2000)),
):
    tracemalloc.start()
    count = sum(1 for _ in orders)
    print(f"{title}: {count} rows, peak {tracemalloc.get_traced_memory()[1] / 2**20:.0f} MB")
    tracemalloc.stop()
```

`all()` keeps all objects in the cache of the QuerySet. `iterator()` in PostgreSQL reads with a server-side cursor in parts and keeps nothing. With `prefetch_related` it demands `chunk_size`. PgBouncer in transaction mode breaks server-side cursors: `DISABLE_SERVER_SIDE_CURSORS` is needed.

## Connections

| Setting | Action |
|---|---|
| `CONN_MAX_AGE = 0` | a new connection per request (default) |
| `CONN_MAX_AGE = 60` | a thread's connection lives between requests |
| `CONN_HEALTH_CHECKS` | check before using |
| `OPTIONS = {"pool": True}` | the psycopg 3 pool, since Django 5.1; incompatible with `CONN_MAX_AGE` |

The total number of connections is processes × threads: it must fit into `max_connections`.

## Transactions

- `ATOMIC_REQUESTS` wraps every request: simple, but the locks live for the whole time of the response.
- External services are not called inside `atomic`: the lock waits for the network.
- `select_for_update(skip_locked=True)` turns a table into a queue, `nowait=True` gives an error at once.
- Several rows are locked in one order (`order_by("pk")`), otherwise a deadlock is possible.

## Reference

| Means | Remark |
|---|---|
| `bulk_create(batch_size, update_conflicts)` | insert or update with one query |
| `bulk_update` | a `CASE WHEN` for every row: in portions |
| `save(update_fields=[…])` | does not overwrite others' changes of other fields |
| `Exists(...)` | instead of a `JOIN` with `distinct()` |
| `DB_CASCADE` (6.1) | the database does the cascade, without signals |
| `GeneratedField` | a computed column, can be indexed |

## Gotchas

- `count()` with pagination runs on every page and on a large table costs more than the page itself.
- Two `Sum`s over different relations in one `annotate` multiply each other: subqueries are needed.
- `select_related()` without arguments pulls all required relations.
- `only()` without a primary or foreign key that is read in a loop creates a new N+1.
- `DEBUG = True` accumulates queries in memory: a long command grows, `reset_queries()` helps.
- `explain(analyze=True)` **runs** the query.
- Measurements on an empty database say nothing about the production one.

## Interview questions

<details>
<summary>What is N+1 and how to find it?</summary>


A query for every row; found with a query counter in a test or Debug Toolbar.


</details>

<details>
<summary>`select_related` or `prefetch_related`?</summary>


The former is a `JOIN` for a to-one relation, the latter a separate query for many.


</details>

<details>
<summary>What do the fetch modes of Django 6.1 give?</summary>


`FETCH_PEERS` loads a field for the whole selection at once, `FETCH_RAISE` forbids hidden queries.


</details>

<details>
<summary>Why is an index not used?</summary>


Few rows, an unselective condition, a function over the column, a wrong order of columns.


</details>

<details>
<summary>What is bad about `OFFSET`?</summary>


It reads all skipped rows; with insertions the pages shift.


</details>

<details>
<summary>How not to lose a change?</summary>


`F()`, `select_for_update` or checking the version of a row.


</details>

<details>
<summary>When to use `iterator()`?</summary>


For a single pass over a large selection.


</details>

<details>
<summary>Why is `save()` dangerous with simultaneous work?</summary>


It writes all fields, including stale ones; `update_fields` helps.


</details>

<details>
<summary>How to add an index without downtime?</summary>


`CREATE INDEX CONCURRENTLY` through `AddIndexConcurrently`, outside a transaction.


</details>

<details>
<summary>When to write SQL by hand?</summary>


When the ORM does not express the query and the gain is measured.


</details>

## Code review checklist

- No queries in a loop, there is a test for their number.
- An index comes with the plan before and after.
- "Read, compute, write" changes are protected.
- No network calls inside `atomic`.
- Lists are limited.

## Related materials

- [QuerySet and queries](../04-querysets/overview.en.md)
- [Testing](../08-testing/overview.en.md)
- [SQLAlchemy loading strategies](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)

## Sources

- [Django: databases](https://docs.djangoproject.com/en/6.1/ref/databases/)
- [Django: QuerySet API](https://docs.djangoproject.com/en/6.1/ref/models/querysets/)
