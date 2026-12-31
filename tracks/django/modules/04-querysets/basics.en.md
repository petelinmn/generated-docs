---
title: "04 · QuerySets and queries: basics"
lang: en
track: django
kind: module
doc: basics
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 04 · QuerySets and queries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-models-and-migrations/basics.en.md), [SELECT and JOIN in SQL](../../../sql/modules/03-joins/basics.en.md) · **Time:** ~2 h

## What this module is about

[Module 03](../03-models-and-migrations/basics.en.md) described the models of the "Tea Stall" catalogue and created the tables. Now data has to be taken out of them: products in stock, cheaper than five hundred, by category, with totals. Django does it without hand-written SQL — through a **`QuerySet`** object. By the end of the module the reader can:

- build filters and traverse relations;
- get one object, a list, dictionaries or single values;
- compute sums and counts;
- understand when exactly a query runs.

## Model: a warehouse request form

A `QuerySet` is like a request form: while conditions are written into it, nobody goes to the warehouse. Someone goes only when the goods themselves are needed.

```mermaid
flowchart LR
  A["Product.objects"] --> B["filter / exclude / order_by<br/>new QuerySet each time"]
  B --> C{"rows needed?"}
  C -->|"no"| B
  C -->|"iteration, list, len, if"| D["SQL query"] --> E["objects + cache"]
```

- The **manager** `Product.objects` is the entry point to a model's queries.
- Every `filter` call returns a **new** `QuerySet`, the original does not change.
- **Evaluation** is the moment the SQL goes to the database: iteration, `list()`, `len()`, a check in `if`, a slice with a step.

## Setup

An application of two files. Models, `shop/models.py` (with an empty `shop/__init__.py` next to it):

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

Configuration and test data, `bootstrap.py`. The `queries` function counts executed queries: this is possible with `DEBUG=True`.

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

`run_syncdb=True` creates the tables of an application without migration files — handy for experiments. The outputs were obtained on Django 6.1 and SQLite.

## Laziness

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

Walkthrough:

- Two `filter` calls and `order_by` ran no query at all.
- Iteration ran one query; the conditions of both `filter` calls are joined with `AND`.
- `str(queryset.query)` shows the SQL — for reading, not for execution: values in it are not escaped.
- The repeated iteration made no query: the result is **cached** in the `cheap` object.

## Filters and result shapes

```python
from bootstrap import Product

print(list(Product.objects.filter(name__icontains="KU")))
print(list(Product.objects.filter(price__range=(300, 500)).values_list("name", flat=True)))
print(list(Product.objects.filter(category__name="Green").values("name", "price")))
print(list(Product.objects.exclude(stock=0).order_by("-price")[:2]))
print(Product.objects.filter(name="Assam").exists(), Product.objects.count())

for lookup in ({"name": "Puer"}, {"price__gt": 100}):
    try:
        Product.objects.get(**lookup)
    except Product.DoesNotExist:
        print("DoesNotExist")
    except Product.MultipleObjectsReturned:
        print("MultipleObjectsReturned")
print(Product.objects.filter(name="Puer").first())
```

```bash
python lookups.py
```

```text
[<Product: Gyokuro>]
['Sencha', 'Assam']
[{'name': 'Sencha', 'price': 450}, {'name': 'Gyokuro', 'price': 900}]
[<Product: Keemun>, <Product: Sencha>]
True 4
DoesNotExist
MultipleObjectsReturned
None
```

Walkthrough:

- After a double underscore comes a **lookup**, the kind of comparison: `icontains` (case-insensitive), `range`, `lt`, `gt`, `in`, `isnull`, `startswith`.
- `category__name` traverses the foreign key: the ORM adds the `JOIN` itself.
- `values` gives dictionaries, `values_list(flat=True)` a flat list: model objects are not created.
- The slice `[:2]` turns into `LIMIT`; negative indexes are not supported.
- `get` expects exactly one row and raises otherwise; `first` returns `None`.
- `exists` and `count` ask the database without loading rows.

## F, Q and aggregates

`filter(a, b)` joins conditions with "and". "Or" needs a **`Q`** object. An **`F`** object refers to a column value inside the database.

```python
from django.db.models import Avg, Count, F, Q, Sum

from bootstrap import Category, Product

print(list(Product.objects.filter(Q(price__lt=400) | Q(stock=0)).order_by("name")))

Product.objects.filter(name="Sencha").update(stock=F("stock") - 1)
print(Product.objects.get(name="Sencha").stock)

print(Product.objects.aggregate(total=Sum("stock"), average=Avg("price")))

for category in Category.objects.annotate(n=Count("products")).order_by("name"):
    print(category.name, category.n)

rows = Product.objects.values("category__name").annotate(worth=Sum(F("price") * F("stock"))).order_by("-worth")
print(list(rows))
```

```bash
python fq.py
```

```text
[<Product: Assam>, <Product: Gyokuro>]
9
{'total': 39, 'average': 547.5}
Black 2
Green 2
Herbal 0
[{'category__name': 'Black', 'worth': 10600}, {'category__name': 'Green', 'worth': 4050}]
```

Walkthrough:

- `Q(...) | Q(...)` is "or", `&` is "and", `~` is negation.
- `F("stock") - 1` runs in the database as one `UPDATE`: two buyers will not overwrite each other's changes.
- **`aggregate`** folds the whole set into one dictionary.
- **`annotate`** adds a computed field to every row; `Herbal` got zero.
- `values(...)` before `annotate` sets the grouping, like `GROUP BY`.

## When to use

**The ORM fits** the vast majority of application queries: conditions are assembled from code, values are passed as parameters, the result is objects.

**Not the best choice** for heavy analytics and DBMS-specific features: SQL is clearer.

| Way | When | Cost |
|---|---|---|
| `QuerySet` | ordinary selections and reports | the SQL has to be checked |
| `Func`, `Window`, `Subquery` expressions | more complex but within the ORM | harder to read |
| `Manager.raw()` | your own SQL, model objects | SQL tied to a DBMS |
| `connection.cursor()` | anything | everything by hand |

A comparison with the language's other ORM is in the [SQLAlchemy track](../../../sqlalchemy/overview.en.md).

## Try it yourself

<details>
<summary>Add `print(products)` right after the `products` assignment in `lazy.py`. What changes in the query count?</summary>


Printing a `QuerySet` evaluates it (limited to 21 rows) — an extra query appears.


</details>

<details>
<summary>What does `Product.objects.filter(price__lt=500).filter(price__gt=600)` return?</summary>


An empty `QuerySet`: the conditions are joined with "and" and no row fits. There is no error.


</details>

<details>
<summary>Replace `values("category__name")` with `values("category__name", "name")` in `fq.py`. What changes?</summary>


The grouping becomes by the pair "category, product", and instead of two sums there is a row per product.


</details>

## Beginner mistakes

- ❌ Thinking `filter` has already gone to the database → ✅ a query runs on use.
- ❌ `get` where there may be zero or many rows → ✅ `filter(...).first()` or exception handling.
- ❌ `p.stock -= 1; p.save()` for counters → ✅ `update(stock=F("stock") - 1)`.
- ❌ `len(queryset)` just for the number of rows → ✅ `count()`.

## Summary

- A `QuerySet` describes a query and is evaluated lazily.
- Relation traversal and comparisons are written with `__`.
- `F` and `Q` express what plain arguments cannot.
- `aggregate` is a total for the set, `annotate` for every row.

**Next:** data from the database is shown to the user and accepted back. Input validation and a ready control panel come from forms and the admin — [module 05](../05-forms-and-admin/overview.en.md).

## Related materials

- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Aggregation in SQL](../../../sql/modules/04-aggregation/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [SQLAlchemy](../../../sqlalchemy/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)

## Sources

- [Making queries](https://docs.djangoproject.com/en/6.1/topics/db/queries/)
- [QuerySet API reference](https://docs.djangoproject.com/en/6.1/ref/models/querysets/)
- [Aggregation](https://docs.djangoproject.com/en/6.1/topics/db/aggregation/)
