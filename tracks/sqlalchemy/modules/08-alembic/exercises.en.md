---
title: "Exercises: 08 · Alembic migrations"
lang: en
track: sqlalchemy
kind: module
doc: exercises
slug: 08-alembic
part: 2
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · Alembic migrations

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A unique title

**Task:** add uniqueness of `title` to a table that already has duplicates.

<details>
<summary>Hint</summary>


Duplicates must be removed before the constraint, in the same revision.


</details>

<details>
<summary>Solution</summary>


```python
def upgrade() -> None:
    op.execute("""
        UPDATE tea SET title = title || ' #' || id
        WHERE id NOT IN (SELECT min(id) FROM tea GROUP BY title)
    """)
    op.create_unique_constraint("uq_tea_title", "tea", ["title"])
```

A downgrade removes the constraint but does not bring the previous titles back: this is an irreversible change of data, which is worth writing in the revision.


</details>

## 2. Not touching what is not yours

**Task:** tables `legacy_*` live in the same database. Exclude them from autogeneration.

<details>
<summary>Solution</summary>


```python
def include_object(obj, name, type_, reflected, compare_to):
    return not (type_ == "table" and name.startswith("legacy_"))


options = {"target_metadata": Base.metadata, "include_object": include_object}
```


</details>

## 3. Introducing Alembic into a live project

**Task:** the database was created by `create_all`, there is data on the server. Describe the steps.

<details>
<summary>Solution</summary>


1. Set `env.py` up.
2. Create a revision by autogeneration on an **empty** database: it describes the whole current schema.
3. Check that the production schema matches: `alembic check` on its copy after `stamp`.
4. Run `alembic stamp head` on the production database: the tables are already there.
5. Remove `create_all` from the application.


</details>
