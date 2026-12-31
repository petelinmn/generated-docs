---
title: "08 · Alembic migrations: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 08-alembic
part: 2
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Alembic migrations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Branches

Two people created revisions from the same `0004`. After a merge in Git the history has two heads:

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
alembic revision --rev-id 0005a -m "add origin" > two.log
alembic revision --rev-id 0005b -m "add discount" --head 0004 --splice >> two.log  # a colleague's branch
alembic heads
alembic upgrade head 2>&1 | grep FAILED | cut -c 1-79
alembic merge heads --rev-id 0006 -m "merge branches" >> two.log
alembic upgrade head 2>&1 | grep Running
alembic history -r 0004:
```

```text
0005a (head)
0005b (head)
FAILED: Multiple head revisions are present for given argument 'head'; please s
INFO  [alembic.runtime.migration] Running upgrade 0004 -> 0005b, add discount
INFO  [alembic.runtime.migration] Running upgrade 0004 -> 0005a, add origin
INFO  [alembic.runtime.migration] Running upgrade 0005a, 0005b -> 0006, merge branches
0005a, 0005b -> 0006 (head) (mergepoint), merge branches
0004 -> 0005a, add origin
0004 -> 0005b, add discount
0003 -> 0004 (branchpoint), add slug and fill it in portions
```

A merge revision is empty and only joins the branches. If the branches changed the same place, edit them by hand. Check in CI that there is one head.

## Migration tests

The column `slug` was added to the model, after which:

```python
import os

import pytest
from alembic import command
from alembic.autogenerate import compare_metadata
from alembic.config import Config
from alembic.migration import MigrationContext
from alembic.script import ScriptDirectory
from sqlalchemy import create_engine, inspect

from models import Base

config = Config("alembic.ini")


@pytest.fixture(scope="module")
def engine():
    return create_engine(os.environ["DATABASE_URL"])


def test_single_head():
    assert len(ScriptDirectory.from_config(config).get_heads()) == 1


def test_there_and_back(engine):
    command.downgrade(config, "base")
    assert inspect(engine).get_table_names() == ["alembic_version"]
    command.upgrade(config, "head")


def test_models_match_the_schema(engine):
    with engine.connect() as connection:
        assert compare_metadata(MigrationContext.configure(connection), Base.metadata) == []
```

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
python -m pytest -q test_migrations.py
```

```text
...                                                                      [100%]
3 passed in 2.33s
```

The second test finds a wrong `downgrade`, the third a forgotten migration. Run them on the same DBMS as in production.

> ⚠️ The test drops all tables: the database must be a separate one.

## A mark without running

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
alembic stamp 0004 2>&1 | grep Running
alembic current 2>/dev/null
alembic stamp head 2>/dev/null
```

```text
INFO  [alembic.runtime.migration] Running stamp_revision 0006 -> 0004
0004 (branchpoint)
```

`stamp` changes only the number. It is needed when Alembic is introduced for an existing database: a revision of the current state is created and marked as done.

## A release without downtime

During an update the old and new code work simultaneously, so the rename from the advanced part breaks the old code. A safe order:

| Release | Schema | Code |
|---|---|---|
| 1 | add `title`, optional | writes both, reads `name` |
| between | fill `title` in portions | — |
| 2 | `title` is mandatory | writes both, reads `title` |
| 3 | — | only `title` |
| 4 | drop `name` | — |

## What autogeneration finds

| Change | Finds |
|---|---|
| tables, columns, `NOT NULL` | yes |
| indexes, `UNIQUE`, foreign keys | yes |
| a column type | yes, `compare_type` is on |
| a database default | only with `compare_server_default=True` |
| a rename | no |
| `CHECK`, values of an `ENUM` | no or partly |
| views, functions, triggers | no |

## Gotchas

- SQLite changes a table by copying (`batch_alter_table`). DDL is not in a transaction there: after an error `_alembic_tmp_<table>` remains, and a repeated run fails until it is dropped.
- Autogeneration suggests dropping foreign tables in the database: filter with `include_object`.
- An `ENUM` type in PostgreSQL is not dropped by itself on `downgrade`.
- A value added with `ALTER TYPE … ADD VALUE` cannot be used in the same transaction.
- Several copies of an application that run `upgrade` at the start get in each other's way: migrations are a separate step.
- `NOT NULL` on a large table reads it whole under a lock: first `CHECK … NOT VALID`, then `VALIDATE`.

## Interview questions

<details>
<summary>Why migrations if there is `create_all`?</summary>


`create_all` does not change existing tables and keeps no history.


</details>

<details>
<summary>Where is the schema version kept?</summary>


In the table `alembic_version` of the database itself.


</details>

<details>
<summary>Why must a draft be read?</summary>


It does not see renames, data and locks.


</details>

<details>
<summary>How do you add a mandatory column?</summary>


A default value or three steps: optional, filling, `NOT NULL`.


</details>

<details>
<summary>What do you do with two heads?</summary>


`alembic merge heads` or change `down_revision` of the unreleased revision.


</details>

<details>
<summary>Why are models not imported in a migration?</summary>


Models change, a migration must work as on the day of the release.


</details>

<details>
<summary>How do you create an index without stopping writes?</summary>


`CONCURRENTLY` outside a transaction.


</details>

<details>
<summary>When is a downgrade dangerous?</summary>


When it removes data; a new migration forward is more reliable.


</details>

<details>
<summary>What does `stamp` do?</summary>


Writes the number without running revisions.


</details>

<details>
<summary>Who should run migrations?</summary>


One step of the release before the new version starts.


</details>

## Code review checklist

- The draft has been read, renames are fixed.
- Old code works with the new schema.
- There is a `lock_timeout`, large indexes are `CONCURRENTLY`.
- Data changes in portions.
- Models of the application are not imported into a revision.
- There is one head, `downgrade` is checked.

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Django models and migrations](../../../django/modules/03-models-and-migrations/overview.en.md)
- [EF Core migrations](../../../entity-framework-core/modules/06-migrations/overview.en.md)
- [Migrations in production](../../../entity-framework-core/modules/18-migrations-in-production/overview.en.md)
- [Migrations in Rust](../../../rust-databases/modules/04-migrations/overview.en.md)

## Sources

- [Alembic: branches](https://alembic.sqlalchemy.org/en/latest/branches.html)
- [Alembic: batch migrations](https://alembic.sqlalchemy.org/en/latest/batch.html)
- [Alembic: what autogenerate detects](https://alembic.sqlalchemy.org/en/latest/autogenerate.html#what-does-autogenerate-detect-and-what-does-it-not-detect)
