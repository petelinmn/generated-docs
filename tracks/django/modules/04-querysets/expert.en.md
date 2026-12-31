---
title: "04 · QuerySets and queries: expert"
lang: en
track: django
kind: module
doc: expert
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · QuerySets and queries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The QuerySet cache

```python
from bootstrap import Product, queries

products = Product.objects.order_by("name")
products[0]
products[0]
print("index before evaluation:", queries())
list(products)
products[0]
print("list, then index:", queries())

if products.filter(stock=0):  # a new QuerySet, loads all matching rows
    pass
print("if queryset:", queries())

fresh = Product.objects.all()
fresh.count()
list(fresh)
fresh.count()
print("count, list, count:", queries())

sencha = Product.objects.get(name="Sencha")
Product.objects.filter(pk=sencha.pk).update(stock=100)
print(sencha.stock, end=" ")
sencha.refresh_from_db()
print(sencha.stock)
```

```bash
python cache.py
```

```text
index before evaluation: 2
list, then index: 1
if queryset: 1
count, list, count: 2
10 100
```

- An index on an unevaluated `QuerySet` is a separate query every time; after `list` it comes from the cache.
- `if queryset` loads all rows: `exists()` is there for checking.
- `count()` goes to the database before loading and takes the cache length after.
- An object in memory does not update itself after `update`: `refresh_from_db` is needed.

## Joins, duplicates and subqueries

```python
from django.db.models import Count, Exists, OuterRef, Q, Subquery, Sum

from bootstrap import Category, Product

# a join over a reverse relation repeats the parent
rows = Category.objects.filter(products__price__gt=300)
print(rows.count(), sorted(c.name for c in rows))
print(rows.distinct().count())

# Exists asks a yes/no question and does not multiply rows
expensive = Product.objects.filter(category=OuterRef("pk"), price__gt=300)
print(list(Category.objects.filter(Exists(expensive)).order_by("name")))

# one filter() call: the same product; two calls: any products
same = Category.objects.filter(products__price__lt=500, products__stock=0)
any_ = Category.objects.filter(products__price__lt=500).filter(products__stock=0)
print(list(same), list(any_))

cheapest = Product.objects.filter(category=OuterRef("pk")).order_by("price")
for c in Category.objects.annotate(cheapest=Subquery(cheapest.values("name")[:1])).order_by("name"):
    print(c.name, c.cheapest)

# two joins in one annotate multiply each other
stats = Category.objects.annotate(n=Count("products"), stock=Sum("products__stock")).get(name="Green")
print(stats.n, stats.stock)
```

```bash
python joins.py
```

```text
4 ['Black', 'Black', 'Green', 'Green']
2
[<Category: Black>, <Category: Green>]
[] [<Category: Green>]
Black Assam
Green Sencha
Herbal None
2 10
```

- A filter over a reverse relation repeats the parent by the number of matches: `distinct` or `Exists`.
- Two conditions in one `filter` apply to one related row, in two calls to any rows.
- `Subquery` with `OuterRef` picks a value for every outer row.
- Several aggregates over different relations in one `annotate` multiply rows: compute them with subqueries or with `distinct=True` for `Count`. Here there is one relation and the numbers are right.

## Reference

| Group | Methods |
|---|---|
| return a `QuerySet` | `filter`, `exclude`, `annotate`, `alias`, `order_by`, `distinct`, `values`, `values_list`, `select_related`, `prefetch_related`, `only`, `defer`, `union`, `select_for_update`, `using`, `none` |
| run a query | `get`, `first`, `last`, `count`, `exists`, `aggregate`, `in_bulk`, `iterator`, `explain`, `contains` |
| change data | `create`, `get_or_create`, `update_or_create`, `bulk_create`, `bulk_update`, `update`, `delete` |

Asynchronous variants have the `a` prefix: `aget`, `acount`, `async for`.

## Gotchas

- The default `order_by` from `Meta.ordering` takes part in `GROUP BY` queries and may change the groups; it is reset with an empty `order_by()`.
- Without `order_by` the row order is not guaranteed.
- `exclude` over a reverse relation with several conditions does not always mean "not a single such row" as expected: `~Exists` is more reliable.
- Accessing a field excluded by `only`/`defer` makes a query per object.
- `iterator()` reads in chunks and does not cache.

## Interview questions

<details>
<summary>When is a `QuerySet` evaluated?</summary>


On iteration, `len`, `list`, truth check, `repr`, a slice with a step and methods such as `count`.


</details>

<details>
<summary>How does `select_related` differ from `prefetch_related`?</summary>


A join in one query versus separate queries joined in Python.


</details>

<details>
<summary>What is N+1 and how to find it?</summary>


A query per list element; visible from the number of queries.


</details>

<details>
<summary>Why `F`?</summary>


To compute on the database side without a read-then-write race.


</details>

<details>
<summary>`aggregate` or `annotate`?</summary>


One value for the whole set or a field on every row.


</details>

<details>
<summary>Does `update()` call `save()`?</summary>


No.


</details>

<details>
<summary>How to get one object safely?</summary>


`filter(...).first()` or `get` handling `DoesNotExist`.


</details>

<details>
<summary>Why did duplicates appear?</summary>


A join over a to-many relation.


</details>

<details>
<summary>What does `select_for_update` do?</summary>


Locks the selected rows until the end of the transaction.


</details>

<details>
<summary>How to protect `get_or_create` from a race?</summary>


A unique constraint in the database.


</details>

## Code review checklist

- No relation access in a loop without preloading.
- Counters are changed through `F`.
- `exists` for presence checks.
- An explicit `order_by` where order matters.
- Changes of several objects are wrapped in `atomic`.
- SQL is not concatenated from strings with user data.

## Related materials

- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Aggregation in SQL](../../../sql/modules/04-aggregation/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [SQLAlchemy](../../../sqlalchemy/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)

## Sources

- [QuerySets are lazy](https://docs.djangoproject.com/en/6.1/topics/db/queries/#querysets-are-lazy)
- [Spanning multi-valued relationships](https://docs.djangoproject.com/en/6.1/topics/db/queries/#spanning-multi-valued-relationships)
- [Query expressions](https://docs.djangoproject.com/en/6.1/ref/models/expressions/)
