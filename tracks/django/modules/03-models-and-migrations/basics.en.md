---
title: "03 · Models and migrations: basics"
lang: en
track: django
kind: module
doc: basics
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Models and migrations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-project-and-apps/basics.en.md); [SQL](../../../sql/overview.en.md): tables, keys · **Time:** ~2 h

## What this module is about

In [module 02](../02-views-urls-templates/basics.en.md) the products lived in a dictionary and vanished with the process. The "Tea Stall" catalogue moves into a database. By the end of the module the reader can:

- describe tables with classes and relate them;
- create and apply a migration;
- create, read and change objects;
- add a field to a table that is already in use.

## Model: a class as a table blueprint

An **ORM** (object-relational mapper) is a layer that turns operations on objects into SQL. A **model** is a class that inherits from `models.Model`: the class corresponds to a table, an object to a row, an attribute to a column. A **migration** is a file of schema change operations; the migration history shows how the database reached its present shape.

```mermaid
flowchart LR
  M["models.py"] -->|"makemigrations"| F["migrations/0001_initial.py"]
  F -->|"migrate"| DB[("database")]
  DB --- T["django_migrations: applied"]
```

## Preparation

A mini project with one app, `shop`. The file `manage.py`:

```python
import sys

from django.conf import settings
from django.core.management import execute_from_command_line

settings.configure(
    INSTALLED_APPS=["shop"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": "shop.sqlite3"}},
    USE_TZ=True,
)
execute_from_command_line(sys.argv)
```

`shop/models.py`:

```python
from django.db import models


class Category(models.Model):
    name = models.CharField(max_length=50, unique=True)

    def __str__(self):
        return self.name


class Product(models.Model):
    category = models.ForeignKey(Category, on_delete=models.PROTECT, related_name="products")
    name = models.CharField(max_length=100)
    price = models.DecimalField(max_digits=8, decimal_places=2)
    description = models.TextField(blank=True)
    created = models.DateTimeField(auto_now_add=True)

    def __str__(self):
        return f"{self.name} ({self.price})"
```

## Fields and relations

| Field | Column |
|---|---|
| `CharField(max_length=…)` | a string of limited length |
| `TextField` | long text |
| `IntegerField`, `PositiveIntegerField` | integers |
| `DecimalField(max_digits, decimal_places)` | money and exact fractions |
| `BooleanField` | boolean |
| `DateTimeField` | date and time; `auto_now_add` sets it on creation |
| `ForeignKey` | many to one |
| `ManyToManyField` | many to many |

The primary key `id` is added automatically. `blank=True` allows an empty value in form validation, `null=True` allows `NULL` in the database; for string fields `blank` is usually enough.

`ForeignKey` requires `on_delete`. `PROTECT` forbids deleting a category while it has products. `related_name="products"` gives the reverse access `category.products`.

## Migrations

```bash
mkdir -p shop/migrations
touch shop/__init__.py shop/migrations/__init__.py
python manage.py makemigrations shop
python manage.py sqlmigrate shop 0001
python manage.py migrate shop
```

```text
Migrations for 'shop':
  shop\migrations\0001_initial.py
    + Create model Category
    + Create model Product
BEGIN;
--
-- Create model Category
--
CREATE TABLE "shop_category" ("id" integer NOT NULL PRIMARY KEY AUTOINCREMENT, "name" varchar(50) NOT NULL UNIQUE);
--
-- Create model Product
--
CREATE TABLE "shop_product" ("id" integer NOT NULL PRIMARY KEY AUTOINCREMENT, "name" varchar(100) NOT NULL, "price" decimal NOT NULL, "description" text NOT NULL, "created" datetime NOT NULL, "category_id" bigint NOT NULL REFERENCES "shop_category" ("id") DEFERRABLE INITIALLY DEFERRED);
CREATE INDEX "shop_product_category_id_14d7eea8" ON "shop_product" ("category_id");
COMMIT;
Operations to perform:
  Apply all migrations: shop
Running migrations:
  Applying shop.0001_initial... OK
```

- `makemigrations` compared the models with the history and wrote `0001_initial.py`. The database has not changed yet.
- `sqlmigrate` showed the SQL that will run.
- `migrate` ran it and marked the migration as applied.

## Working with objects

The script `use.py` (its settings repeat `manage.py`):

```python
import django
from django.conf import settings

settings.configure(
    INSTALLED_APPS=["shop"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": "shop.sqlite3"}},
    USE_TZ=True,
)
django.setup()

from django.db import IntegrityError
from django.db.models import ProtectedError

from shop.models import Category, Product

tea = Category.objects.create(name="Green")
sencha = Product.objects.create(category=tea, name="Sencha", price="500.00")
tea.products.create(name="Gyokuro", price="900.00")

print(sencha.pk, sencha, "|", sencha.category)
print(list(tea.products.order_by("price")))
print(Product.objects.filter(price__lt=600).count())

sencha.price = "550.00"
sencha.save()
print(Product.objects.get(pk=sencha.pk).price)

try:
    Category.objects.create(name="Green")
except IntegrityError as error:
    print("IntegrityError:", error)
try:
    tea.delete()
except ProtectedError:
    print("ProtectedError: the category still has products")
```

```text
1 Sencha (500.00) | Green
[<Product: Sencha (500.00)>, <Product: Gyokuro (900.00)>]
1
550.00
IntegrityError: UNIQUE constraint failed: shop_category.name
ProtectedError: the category still has products
```

- `create` runs an `INSERT` at once; the object gets a `pk`.
- `price__lt=600` means "price below 600"; queries are covered in module 04 of the [roadmap](../../overview.en.md).
- An attribute change reaches the database only after `save()`.
- Uniqueness and `PROTECT` keep the data from being damaged.

## Many to many

A product has several tags ("green", "Japan") and a tag has many products. Such a relation is declared with `ManyToManyField`: Django creates the join table with key pairs itself. The models are in `tags/models.py` of the `tags` app:

```python
from django.db import models


class Tag(models.Model):
    name = models.CharField(max_length=30)


class Product(models.Model):
    name = models.CharField(max_length=50)
    tags = models.ManyToManyField(Tag, related_name="products")
```

The script `run.py`:

```python
from django.conf import settings

settings.configure(
    INSTALLED_APPS=["tags"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)

import django
from django.core.management import call_command

django.setup()
call_command("migrate", run_syncdb=True, verbosity=0)  # tables without migration files

from tags.models import Product, Tag

green, japan = Tag.objects.create(name="green"), Tag.objects.create(name="japan")
sencha = Product.objects.create(name="Sencha")
assam = Product.objects.create(name="Assam")
sencha.tags.add(green, japan)
assam.tags.create(name="black")

print([tag.name for tag in sencha.tags.order_by("name")])
print([product.name for product in green.products.all()])
print(Product.objects.get(tags__name="black").name)
sencha.tags.remove(japan)
print(sencha.tags.count(), Tag.objects.count())
```

```text
['green', 'japan']
['Sencha']
Assam
1 3
```

- `add` and `remove` change rows of the join table and take effect at once, without `save()`.
- `related_name="products"` gives access from the tag side.
- `tags__name` follows the relation inside a query condition: a double underscore.
- After `remove` the `japan` tag stays in its own table: only the link is deleted.

When the relation has data of its own (the quantity of a product in an order), the join table is described as a separate model and named in `through`.

## Changing a model

The shop needs stock levels. A field is added to `Product`:

```python
stock = models.PositiveIntegerField(default=0)
```

```text
Migrations for 'shop':
  shop\migrations\0002_product_stock.py
    + Add field stock to product
shop
 [X] 0001_initial
 [ ] 0002_product_stock
Operations to perform:
  Apply all migrations: shop
Running migrations:
  Applying shop.0002_product_stock... OK
Operations to perform:
  Target specific migration: 0001_initial, from shop
Running migrations:
  Rendering model states... DONE
  Unapplying shop.0002_product_stock... OK
No changes detected
```

The commands: `makemigrations`, `showmigrations`, `migrate`, the rollback `migrate shop 0001`, the check `makemigrations --check --dry-run`. `default` is needed because the table already has rows: the new column must be filled with something.

## When to use

**Fits:** the application owns its schema and evolves it together with the code.

**Does not fit:** someone else's database whose schema others change — use `managed = False` and keep migrations there.

| Approach | Schema | When |
|---|---|---|
| Django ORM | from models | a Django project |
| [SQLAlchemy + Alembic](../../../sqlalchemy/overview.en.md) | from models | outside Django |
| SQL scripts | written by hand | full control |

## Try it yourself

<details>
<summary>What happens if a field without `default` and without `null=True` is added while the table has rows?</summary>


`makemigrations` asks how to fill the existing rows: with a one-off value, or to set a `default` in the model instead. Without an answer no migration is created.


</details>

<details>
<summary>What changes with `on_delete=models.CASCADE`?</summary>


`tea.delete()` removes the category together with all its products without an error.


</details>

## Beginner mistakes

- ❌ Keeping money in a `FloatField` → ✅ `DecimalField`.
- ❌ Not committing migrations → ✅ commit them with the models.
- ❌ Changing a model and forgetting `makemigrations` → ✅ check with `makemigrations --check` in CI.
- ❌ Expecting `save()` to validate fields → ✅ forms, `full_clean()` and constraints.

## Summary

- A model describes a table, a migration changes the schema.
- `makemigrations` creates the file, `migrate` applies it, `sqlmigrate` shows the SQL.
- Relations are declared as fields, `on_delete` is mandatory.
- Object changes are saved by `save()`.

**Next:** how to phrase selections, what a lazy `QuerySet` is, aggregates — module 04 in the [roadmap](../../overview.en.md).

## Related materials

- [01 · Project and apps](../01-project-and-apps/overview.en.md)
- [02 · Views, URLs, templates](../02-views-urls-templates/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [SQLAlchemy track](../../../sqlalchemy/overview.en.md)

## Sources

- [Models](https://docs.djangoproject.com/en/6.1/topics/db/models/)
- [Migrations](https://docs.djangoproject.com/en/6.1/topics/migrations/)
- [Model field reference](https://docs.djangoproject.com/en/6.1/ref/models/fields/)
