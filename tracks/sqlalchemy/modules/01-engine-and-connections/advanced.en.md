---
title: "01 · Engine and connections: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 01 · Engine and connections: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Reading a result

A `CursorResult` is read once. The way of reading expresses the expected number of rows.

```python
from sqlalchemy import create_engine, text
from sqlalchemy.exc import MultipleResultsFound, NoResultFound

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE p (id INTEGER, name TEXT)"))
    conn.execute(text("INSERT INTO p VALUES (1, 'Sencha'), (2, 'Assam')"))

query = text("SELECT id, name FROM p ORDER BY id")
with engine.connect() as conn:
    print(conn.execute(query).all())
    print(conn.execute(query).first())
    print(conn.execute(query).scalars().all())
    print(conn.execute(query).mappings().all())
    result = conn.execute(query)
    print([tuple(part) for part in result.fetchmany(1)], len(result.all()), result.all())
    for sql in ["SELECT id FROM p", "SELECT id FROM p WHERE id = 9"]:
        try:
            conn.execute(text(sql)).scalar_one()
        except (MultipleResultsFound, NoResultFound) as error:
            print(type(error).__name__)
    print(conn.execute(text("SELECT id FROM p WHERE id = 9")).scalar_one_or_none())
    print(conn.execute(text("UPDATE p SET name = upper(name)")).rowcount)
```

```text
[(1, 'Sencha'), (2, 'Assam')]
(1, 'Sencha')
[1, 2]
[{'id': 1, 'name': 'Sencha'}, {'id': 2, 'name': 'Assam'}]
[(1, 'Sencha')] 1 []
MultipleResultsFound
NoResultFound
None
2
```

- `scalar_one` requires exactly one row, `scalar_one_or_none` allows none.
- `scalars()` takes the first column, `mappings()` gives dictionaries.
- After all rows are read, another `all()` is empty.
- `rowcount` of `UPDATE` and `DELETE` is the number of rows affected.

## Partial rollback: savepoints

`begin_nested()` sets a savepoint inside a transaction: an error rolls back only up to it. SQLite needs a setting; without it the built-in `sqlite3` driver manages `BEGIN` itself and savepoints misbehave.

```python
from sqlalchemy import create_engine, event, text
from sqlalchemy.exc import IntegrityError

engine = create_engine("sqlite:///:memory:")


# the standard SQLite recipe: let SQLAlchemy control BEGIN so that SAVEPOINT works
@event.listens_for(engine, "connect")
def on_connect(dbapi_connection, record):
    dbapi_connection.isolation_level = None


@event.listens_for(engine, "begin")
def on_begin(conn):
    conn.exec_driver_sql("BEGIN")


with engine.begin() as conn:
    conn.execute(text("CREATE TABLE tag (name TEXT UNIQUE)"))
    for name in ["green", "black", "green", "japan"]:
        try:
            with conn.begin_nested():  # SAVEPOINT
                conn.execute(text("INSERT INTO tag VALUES (:name)"), {"name": name})
        except IntegrityError as error:
            print("skipped", name, "|", error.orig)

with engine.connect() as conn:
    print(conn.execute(text("SELECT name FROM tag")).scalars().all())
```

```text
skipped green | UNIQUE constraint failed: tag.name
['green', 'black', 'japan']
```

`error.orig` is the original driver exception. SQLAlchemy wraps driver errors into its own: `IntegrityError`, `OperationalError`, `ProgrammingError`.

## What really goes to the database

The `echo=True` argument of `create_engine` or the `sqlalchemy.engine` logger show SQL and parameters.

```python
import logging
import sys

from sqlalchemy import create_engine, text

logging.basicConfig(stream=sys.stdout, format="%(message)s")
engine = create_engine("sqlite:///:memory:")
engine.connect().close()  # first connect: dialect initialisation, not interesting here
logging.getLogger("sqlalchemy.engine").setLevel(logging.INFO)
with engine.connect() as conn:  # the log level is read when a connection is created
    conn.execute(text("SELECT :a + :b"), {"a": 2, "b": 3})
```

```text
BEGIN (implicit)
SELECT ? + ?
[generated in 0.00074s] (2, 3)
ROLLBACK
```

`:a` became `?` — that is how the SQLite driver writes parameters. The dialect translates the query into the driver's form. In production an SQL log with parameters may contain personal data.

## Typical mistakes

- Catching an error inside `engine.begin()` and carrying on: in PostgreSQL the transaction is already aborted — a savepoint is needed.
- Keeping a transaction open during a call to an external service.
- Reading a huge result whole instead of `yield_per`.

## Related materials

- [SQL track](../../../sql/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Django models](../../../django/modules/03-models-and-migrations/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Working with Connections](https://docs.sqlalchemy.org/en/21/core/connections.html)
- [SQLite dialect: transactions](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html)
- [Configuring Logging](https://docs.sqlalchemy.org/en/21/core/engines.html#configuring-logging)
