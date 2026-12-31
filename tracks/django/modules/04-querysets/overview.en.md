---
title: "04 · QuerySets and queries"
lang: en
track: django
kind: module
doc: overview
slug: 04-querysets
part: 1
levels: [1, 2, 3, 4]
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · QuerySets and queries

🌐 [Русский](overview.ru.md) · **English**

> A `QuerySet` is a description of a query. SQL runs only when rows are needed, so a query can be assembled piece by piece.

## In short

The module covers reading data through the Django ORM: filters and relation traversal, `F` and `Q` expressions, aggregates, the N+1 problem and bulk operations.

## Key ideas

- A `QuerySet` is lazy and caches the result after evaluation.
- `__` in an argument name traverses a relation or sets a comparison.
- `F` computes on the database side, `Q` combines conditions.
- `select_related` joins, `prefetch_related` runs a separate query.
- `update()` and `delete()` work on all rows at once and do not call `save()`.

## Minimal example

```python
from django.db import models


class Category(models.Model):
    name = models.CharField(max_length=50, unique=True)

    def __str__(self):
        return self.name


class Product(models.Model):
    category = models.ForeignKey(Category, on_delete=models.PROTECT, related_name="products")
    name = models.CharField(max_length=100)
    price = models.IntegerField()
    stock = models.IntegerField(default=0)

    def __str__(self):
        return self.name
```

```python
import django
from django.conf import settings

settings.configure(
    DEBUG=True,  # record executed SQL in connection.queries
    INSTALLED_APPS=["shop"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)
django.setup()

from django.core.management import call_command
from django.db import connection, reset_queries

from shop.models import Category, Product

call_command("migrate", run_syncdb=True, verbosity=0)

green = Category.objects.create(name="Green")
black = Category.objects.create(name="Black")
Category.objects.create(name="Herbal")
Product.objects.create(category=green, name="Sencha", price=450, stock=10)
Product.objects.create(category=green, name="Gyokuro", price=900, stock=0)
Product.objects.create(category=black, name="Assam", price=320, stock=25)
Product.objects.create(category=black, name="Keemun", price=520, stock=5)
reset_queries()


def queries():
    """Return how many SQL queries ran since the last call."""
    count = len(connection.queries)
    reset_queries()
    return count
```

```python
from bootstrap import Product, connection, queries

products = Product.objects.filter(stock__gt=0)
cheap = products.filter(price__lt=500).order_by("price")
print("after building:", queries())

print([p.name for p in cheap])
print("after iteration:", queries())
print(str(cheap.query))

print(len(cheap), [p.name for p in cheap])
print("second time:", queries())
```

```bash
python lazy.py
```

```text
after building: 0
['Assam', 'Sencha']
after iteration: 1
SELECT "shop_product"."id", "shop_product"."category_id", "shop_product"."name", "shop_product"."price", "shop_product"."stock" FROM "shop_product" WHERE ("shop_product"."stock" > 0 AND "shop_product"."price" < 500) ORDER BY "shop_product"."price" ASC
2 ['Assam', 'Sencha']
second time: 0
```

## When to use it and when not

| Task | Tool |
|---|---|
| Selections, filters, aggregates over models | the ORM |
| A complex report with window functions and several levels | ORM expressions or `raw()` |
| Millions of changes | `update()`, `bulk_create`, SQL |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | laziness, filters, relations, `F`, `Q`, aggregates |
| [2. Advanced](advanced.en.md) | N+1, `select_related` and `prefetch_related`, bulk operations, locking |
| [3. Expert](expert.en.md) | the `QuerySet` cache, joins and duplicates, subqueries, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 04-querysets level 5` |
| 6. Tests | not created yet — `/learn django 04-querysets level 6` |

## Related materials

- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Aggregation in SQL](../../../sql/modules/04-aggregation/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [SQLAlchemy](../../../sqlalchemy/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [06 · Loading strategies (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)
- [11 · ORM performance (Django)](../11-orm-performance/overview.en.md)
