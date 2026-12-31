---
title: "03 · Models and migrations"
lang: en
track: django
kind: module
doc: overview
slug: 03-models-and-migrations
part: 1
levels: [1, 2, 3, 4]
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Models and migrations

🌐 [Русский](overview.ru.md) · **English**

> A model is a Python class that corresponds to a table. Migrations turn model changes into schema changes and keep their history.

## In short

The module moves the catalogue from a dictionary into a database: fields and relations, `makemigrations` and `migrate`, creating and selecting objects, database constraints and the difference between `save()` and validation.

## Key ideas

- A class is a table, an object a row, an attribute a column.
- `ForeignKey` requires `on_delete`: what to do with referencing rows.
- `makemigrations` writes a migration file, `migrate` applies it.
- `save()` does not check fields; `full_clean()` and database constraints do.
- Migration files are committed with the code.

## Minimal example

```python
import django
from django.conf import settings

settings.configure(
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)
django.setup()

from django.db import connection, models


class Tea(models.Model):
    name = models.CharField(max_length=50)

    class Meta:
        app_label = "shop"


with connection.schema_editor() as editor:
    editor.create_model(Tea)

Tea.objects.create(name="Sencha")
print(Tea.objects.values_list("id", "name"))
```

```text
<QuerySet [(1, 'Sencha')]>
```

## When to use it and when not

| Task | Choice |
|---|---|
| Ordinary application tables | Django models and migrations |
| The database exists and another team manages it | models with `managed = False` |
| Complex analytical queries | `QuerySet`, SQL where needed |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | fields, relations, `makemigrations`, `migrate`, first queries |
| [2. Advanced](advanced.en.md) | `on_delete`, constraints, `Meta`, data migrations, validation |
| [3. Expert](expert.en.md) | reference, model inheritance, migration state, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 03-models-and-migrations level 5` |
| 6. Tests | not created yet — `/learn django 03-models-and-migrations level 6` |

## Related materials

- [01 · Project and apps](../01-project-and-apps/overview.en.md)
- [02 · Views, URLs, templates](../02-views-urls-templates/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [SQLAlchemy track](../../../sqlalchemy/overview.en.md)
- [03 · ORM mapping (SQLAlchemy)](../../../sqlalchemy/modules/03-orm-mapping/overview.en.md)
- [13 · Deployment (Django)](../13-deployment/overview.en.md)
- [08 · Alembic migrations (SQLAlchemy)](../../../sqlalchemy/modules/08-alembic/overview.en.md)
