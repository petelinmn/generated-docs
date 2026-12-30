---
title: "03 · Models and migrations: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Models and migrations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## What happens on deletion: on_delete

| Value | Behaviour |
|---|---|
| `CASCADE` | delete the referencing objects |
| `PROTECT` | forbid deletion (`ProtectedError`) |
| `RESTRICT` | forbid, unless the object is deleted by a cascade anyway |
| `SET_NULL` | write `NULL` (needs `null=True`) |
| `SET_DEFAULT`, `SET(value)` | write a value |
| `DO_NOTHING` | nothing; integrity is left to the database |

Orders usually use `PROTECT`: history must not disappear together with a product.

## Constraints, indexes and choices

Rules that must always hold go into `Meta.constraints`: then the database checks them, including bulk operations and concurrent requests.

```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.core.exceptions import ValidationError
from django.db import IntegrityError, connection, models, transaction


class Product(models.Model):
    class Status(models.TextChoices):
        DRAFT = "d", "Draft"
        ACTIVE = "a", "On sale"

    sku = models.CharField(max_length=10)
    price = models.IntegerField()
    status = models.CharField(max_length=1, choices=Status, default=Status.DRAFT)

    class Meta:
        app_label = "shop"
        ordering = ["price"]
        constraints = [
            models.UniqueConstraint(fields=["sku"], condition=models.Q(status="a"), name="one_active_sku"),
            models.CheckConstraint(condition=models.Q(price__gt=0), name="price_positive"),
        ]
        indexes = [models.Index(fields=["status", "price"], name="status_price_idx")]


with connection.schema_editor() as editor:
    editor.create_model(Product)

try:
    with transaction.atomic():
        Product.objects.create(sku="TE-1", price=-5)
except IntegrityError as error:
    print("database:", error)

Product.objects.create(sku="TE-1", price=500, status="a")
Product.objects.create(sku="TE-1", price=400)  # a draft with the same sku is allowed
draft = Product(sku="TE-1", price=300, status="a")
try:
    draft.full_clean()
except ValidationError as error:
    print("full_clean:", error.message_dict)

for product in Product.objects.all():
    print(product.sku, product.price, product.get_status_display())
```

```text
database: CHECK constraint failed: price_positive
full_clean: {'__all__': ['Constraint “one_active_sku” is violated.']}
TE-1 400 Draft
TE-1 500 On sale
```

- The conditional unique constraint applies to active products only.
- `full_clean()` checks constraints in advance and gives a readable error, but only the database protects against a race.
- `choices` adds a `get_status_display()` method.
- `ordering` sets the default order of selections.

## save() does not validate fields

```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.core.exceptions import ValidationError
from django.db import connection, models


class Customer(models.Model):
    email = models.EmailField()
    age = models.PositiveIntegerField()

    class Meta:
        app_label = "shop"


with connection.schema_editor() as editor:
    editor.create_model(Customer)

customer = Customer.objects.create(email="not-an-email", age=30)
print("saved:", customer.pk, customer.email)
try:
    customer.full_clean()
except ValidationError as error:
    print(error.message_dict)
```

```text
saved: 1 not-an-email
{'email': ['Enter a valid email address.']}
```

Field checks are done by forms, serializers and an explicit `full_clean()`. Code that creates objects directly has to call it or rely on database constraints.

## Data migrations

Besides the schema, a migration can change data with the `RunPython` operation. An empty file is created with `python manage.py makemigrations shop --empty`.

```python
from django.db import migrations


def create_default(apps, schema_editor):
    Category = apps.get_model("shop", "Category")  # the historical model, not an import
    Category.objects.get_or_create(name="Other")


def remove_default(apps, schema_editor):
    apps.get_model("shop", "Category").objects.filter(name="Other").delete()


class Migration(migrations.Migration):
    dependencies = [("shop", "0002_product_stock")]
    operations = [migrations.RunPython(create_default, remove_default)]
```

- The model is taken from `apps.get_model`, not imported: the migration must see the table as it was at that step of history.
- The reverse function makes the migration reversible.

## Migrations in a team

| Situation | What to do |
|---|---|
| Two branches created `0003_…` | `makemigrations --merge` or regenerate yours |
| Many small migrations | `squashmigrations app 0010` |
| A migration already applied on a server | do not edit it, add a new one |
| The schema was changed by hand | restore the match, as a last resort `migrate --fake` |

Large tables are changed in "expand, move, contract" steps so that the old and new versions of the code work at the same time.

## Related materials

- [01 · Project and apps](../01-project-and-apps/overview.en.md)
- [02 · Views, URLs, templates](../02-views-urls-templates/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [SQLAlchemy track](../../../sqlalchemy/overview.en.md)

## Sources

- [Constraints reference](https://docs.djangoproject.com/en/6.1/ref/models/constraints/)
- [Model instance reference](https://docs.djangoproject.com/en/6.1/ref/models/instances/)
- [Writing database migrations](https://docs.djangoproject.com/en/6.1/howto/writing-migrations/)
