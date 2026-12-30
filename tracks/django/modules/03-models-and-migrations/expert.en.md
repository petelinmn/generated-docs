---
title: "03 · Models and migrations: expert"
lang: en
track: django
kind: module
doc: expert
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Models and migrations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1.5 h

## Reference: field options

| Option | Meaning |
|---|---|
| `null` | allow `NULL` in the database |
| `blank` | allow an empty value in validation |
| `default` | a default on the Python side |
| `db_default` | a default in the database |
| `unique` | a unique index |
| `db_index` | an ordinary index |
| `choices` | allowed values with labels |
| `validators` | check functions for `full_clean` and forms |
| `editable` | whether forms show it |
| `db_column` | column name |
| `help_text`, `verbose_name` | labels |

## Model inheritance

| Kind | Tables | When |
|---|---|---|
| abstract (`abstract = True`) | children only | shared fields |
| multi-table | one each, linked by `OneToOne` | rarely: every child query needs a join |
| proxy (`proxy = True`) | the same | different behaviour and ordering without new columns |

```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.db import models


class Stamped(models.Model):
    created = models.DateTimeField(auto_now_add=True)

    class Meta:
        abstract = True
        app_label = "shop"


class Order(Stamped):
    number = models.IntegerField()

    class Meta:
        app_label = "shop"


class GiftOrder(Order):
    message = models.CharField(max_length=100)

    class Meta:
        app_label = "shop"


class PaidOrder(Order):
    class Meta:
        app_label = "shop"
        proxy = True


for model in (Order, GiftOrder, PaidOrder):
    print(model.__name__, model._meta.db_table, [f.name for f in model._meta.local_fields])
```

```text
Order shop_order ['id', 'created', 'number']
GiftOrder shop_giftorder ['order_ptr', 'message']
PaidOrder shop_order []
```

## How migrations know the state

The autodetector does not read the database. It rebuilds the "project state" by replaying the operations of all migrations in memory and compares it with the models. Therefore:

- `makemigrations` will not notice that the database differs from the migrations;
- deleting migration files breaks the history;
- `RunSQL` does not change the state unless `state_operations` are given.

Applied migrations are recorded in the `django_migrations` table. The order is set by `dependencies`, not by file names.

On PostgreSQL a migration runs in a transaction and is rolled back as a whole on error; on MySQL schema changes are not rolled back by a transaction. For `CREATE INDEX CONCURRENTLY` the migration is made non-atomic (`atomic = False`).

## Gotcha: save() overwrites all columns

```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.db import connection, models


class Item(models.Model):
    name = models.CharField(max_length=20)
    stock = models.IntegerField(default=0)

    class Meta:
        app_label = "shop"


with connection.schema_editor() as editor:
    editor.create_model(Item)

Item.objects.create(name="Sencha", stock=10)
first = Item.objects.get(name="Sencha")
second = Item.objects.get(name="Sencha")
first.stock = 9
first.save()
second.name = "Sencha Premium"
second.save()                       # writes every column, including the stale stock
print(Item.objects.values().get())

first = Item.objects.get()
second = Item.objects.get()
first.stock = 7
first.save(update_fields=["stock"])
second.name = "Sencha"
second.save(update_fields=["name"])  # only the changed column
print(Item.objects.values().get())
```

```text
{'id': 1, 'name': 'Sencha Premium', 'stock': 10}
{'id': 1, 'name': 'Sencha', 'stock': 7}
```

The first scenario lost a stock decrement: the second object wrote a stale `stock`. Counters use `update_fields`, `F()` expressions or row locks.

## Gotcha: signals and bulk operations

`QuerySet.update()`, `bulk_create()` and `bulk_update()` do not call `save()`: an overridden `save`, the `pre_save` and `post_save` signals and `auto_now` do not work. `QuerySet.delete()` does send deletion signals, but does not call the model's `delete()` method.

## Interview questions

<details>
<summary>How does `null=True` differ from `blank=True`?</summary>


`null` is about the database column, `blank` about checking the value in forms and `full_clean`.


</details>

<details>
<summary>`default` and `db_default`?</summary>


`default` is filled in by Python when the object is created; `db_default` by the database, including inserts that bypass the ORM.


</details>

<details>
<summary>What do `makemigrations` and `migrate` do?</summary>


The first writes operation files from the difference between models and history, the second runs unapplied operations in the database.


</details>

<details>
<summary>May an applied migration be edited?</summary>


No: databases where it has run will not run it again and will drift apart. Add a new one.


</details>

<details>
<summary>Why must a data migration not import the model?</summary>


An imported model matches today's code, while the table at that step may lack the new columns.


</details>

<details>
<summary>How to rename a field without losing data?</summary>


`makemigrations` offers `RenameField`; confirm the rename. Otherwise it is a removal plus an addition.


</details>

<details>
<summary>When to use database constraints instead of checks in code?</summary>


When a rule must always hold: under concurrency and when other code writes too.


</details>

<details>
<summary>What is a proxy model?</summary>


A class with the same columns and different logic: ordering, manager, methods.


</details>

<details>
<summary>Why is multi-table inheritance often considered a trap?</summary>


An implicit join on every access and inserts into two tables.


</details>

<details>
<summary>What does `related_name="+"` do?</summary>


It disables the reverse access from the related model.


</details>

## Code review checklist

- The migration is in the PR and matches the model change.
- `on_delete` is chosen deliberately.
- Invariants are enforced by database constraints.
- Money is a `DecimalField`.
- A data migration is reversible and uses `apps.get_model`.
- A change to a large table does not lock it for long.

## Related materials

- [01 · Project and apps](../01-project-and-apps/overview.en.md)
- [02 · Views, URLs, templates](../02-views-urls-templates/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [SQLAlchemy track](../../../sqlalchemy/overview.en.md)

## Sources

- [Model field options](https://docs.djangoproject.com/en/6.1/ref/models/fields/#field-options)
- [Model inheritance](https://docs.djangoproject.com/en/6.1/topics/db/models/#model-inheritance)
- [Migration operations](https://docs.djangoproject.com/en/6.1/ref/migration-operations/)
