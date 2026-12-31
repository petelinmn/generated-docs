---
title: "13 · Performance and pooling"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 13-performance-and-pooling
part: 3
levels: [1, 2, 3, 4]
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 13 · Performance and pooling

🌐 [Русский](overview.ru.md) · **English**

> Slow work with a database is most often extra trips over the network and extra objects, not slow SQL. A connection pool limits how many trips go at once.

## In short

The module inserts 20,000 rows in four ways, compares reading objects and tuples, exhausts the pool and returns it to service after a broken connection.

## Key ideas

- Many rows go with one statement and not in a loop.
- ORM objects are more expensive than tuples; read only the needed columns.
- The database computes aggregates.
- A pool keeps connections open and puts the extra ones in a queue.
- Values are passed as parameters: then the compilation cache works.

## Minimal example

The file `bulk.py`, see [the basics](basics.en.md):

```python
import time

from sqlalchemy import create_engine, insert
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column

ROWS = 20_000
engine = create_engine("postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_fast")


class Base(DeclarativeBase):
    pass


class Sale(Base):
    __tablename__ = "sale"

    id: Mapped[int] = mapped_column(primary_key=True)
    tea: Mapped[str]
    total: Mapped[int]


def one_by_one(session, rows):
    for row in rows[:2000]:  # ten times fewer rows!
        session.execute(insert(Sale).values(**row))


def objects(session, rows):
    session.add_all(Sale(**row) for row in rows)


def bulk_insert(session, rows):
    session.execute(insert(Sale), rows)


def copy(session, rows):
    cursor = session.connection().connection.cursor()
    with cursor.copy("COPY sale (tea, total) FROM STDIN") as stream:
        for row in rows:
            stream.write_row((row["tea"], row["total"]))


data = [{"tea": f"tea {n % 50}", "total": n} for n in range(ROWS)]
for function in (one_by_one, objects, bulk_insert, copy):
    Base.metadata.drop_all(engine)
    Base.metadata.create_all(engine)
    with Session(engine) as session, session.begin():
        started = time.perf_counter()
        function(session, data)
        session.flush()
        spent = time.perf_counter() - started
    count = 2000 if function is one_by_one else ROWS
    print(f"{function.__name__:12} {spent / count * 1e6:6.0f} µs per row")
```

## When to use it and when not

| Task | Way |
|---|---|
| a few objects with logic | `session.add_all` |
| thousands of rows | `session.execute(insert(Model), rows)` |
| millions of rows | `COPY` |
| a report | tuples or an aggregate |
| show and change | objects |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | bulk inserts, objects and tuples, the pool size |
| [2. Advanced](advanced.en.md) | the compilation cache, broken connections |
| [3. Expert](expert.en.md) | calculating a pool, a settings reference, the order of searching, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 13-performance-and-pooling level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 13-performance-and-pooling level 6` |

## Related materials

- [Engine and connections](../01-engine-and-connections/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Django ORM performance](../../../django/modules/11-orm-performance/overview.en.md)
- [EF Core performance](../../../entity-framework-core/modules/13-performance/overview.en.md)
- [Database performance in Rust](../../../rust-databases/modules/09-performance/overview.en.md)
