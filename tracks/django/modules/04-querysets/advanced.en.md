---
title: "04 · QuerySets and queries: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · QuerySets and queries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## N+1

**N+1** is one query for a list and one more for every element. It appears when a related object is read in a loop.

```python
from django.db.models import Prefetch

from bootstrap import Category, Product, queries

for product in Product.objects.all():
    product.category.name
print("plain:", queries())

for product in Product.objects.select_related("category"):
    product.category.name
print("select_related:", queries())

for category in Category.objects.all():
    list(category.products.all())
print("reverse, plain:", queries())

for category in Category.objects.prefetch_related("products"):
    list(category.products.all())
print("prefetch_related:", queries())

in_stock = Prefetch("products", queryset=Product.objects.filter(stock__gt=0), to_attr="available")
for category in Category.objects.prefetch_related(in_stock).order_by("name"):
    print(category.name, category.available)
print("Prefetch:", queries())
```

```bash
python nplus.py
```

```text
plain: 5
select_related: 1
reverse, plain: 4
prefetch_related: 2
Black [<Product: Assam>, <Product: Keemun>]
Green [<Product: Sencha>]
Herbal []
Prefetch: 2
```

| Method | How | For which relations |
|---|---|---|
| `select_related` | a `JOIN` in the same query | `ForeignKey`, `OneToOneField` (to one object) |
| `prefetch_related` | a second query with `IN`, joined in Python | reverse relations and `ManyToManyField` |

- `Prefetch` sets your own `QuerySet` for related objects and the attribute name.
- A `category.products.filter(...)` call after `prefetch_related` makes a new query: the cache applies to `all()` only.

## Bulk operations and transactions

```python
from django.db import transaction

from bootstrap import Category, Product, queries

herbal = Category.objects.get(name="Herbal")
Product.objects.bulk_create([Product(category=herbal, name=n, price=200) for n in ("Mint", "Lime")])
queries()

changed = Product.objects.filter(category=herbal).update(price=250)
print(changed, "rows,", queries(), "query")

obj, created = Product.objects.get_or_create(name="Mint", category=herbal, defaults={"price": 999})
print(obj.price, created)
obj, created = Product.objects.update_or_create(name="Mint", category=herbal, defaults={"price": 270})
print(obj.price, created)

deleted, by_model = Product.objects.filter(category=herbal).delete()
print(deleted, by_model)

try:
    with transaction.atomic():
        product = Product.objects.select_for_update().get(name="Assam")
        product.stock -= 1
        product.save(update_fields=["stock"])
        raise RuntimeError("payment failed")
except RuntimeError as error:
    print(error, "-> stock", Product.objects.get(name="Assam").stock)
```

```bash
python bulk.py
```

```text
2 rows, 1 query
250 False
270 False
2 {'shop.Product': 2}
payment failed -> stock 25
```

- `update`, `delete` and `bulk_create` run on the database side and **do not call** model `save()`; `update` and `bulk_create` do not send save signals.
- `get_or_create` uses `defaults` only when creating. Without a uniqueness constraint in the database two parallel calls may create two objects.
- `transaction.atomic` rolls everything back on an exception.
- `select_for_update` locks rows until the end of the transaction; outside a transaction it makes no sense. SQLite does not support such locking and ignores it.

## Debugging queries

- `connection.queries` with `DEBUG=True`;
- `QuerySet.explain()` — the execution plan;
- the `django.db.backends` logger;
- in tests — `assertNumQueries`.

## Related materials

- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Aggregation in SQL](../../../sql/modules/04-aggregation/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [SQLAlchemy](../../../sqlalchemy/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)

## Sources

- [Database access optimization](https://docs.djangoproject.com/en/6.1/topics/db/optimization/)
- [Database transactions](https://docs.djangoproject.com/en/6.1/topics/db/transactions/)
- [select_for_update](https://docs.djangoproject.com/en/6.1/ref/models/querysets/#select-for-update)
