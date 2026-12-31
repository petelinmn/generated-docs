---
title: "13 · Performance and pooling: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 13 · Performance and pooling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Engine and connections](../01-engine-and-connections/basics.en.md), [loading strategies](../06-loading-strategies/basics.en.md) · **Time:** ~1 h

## What this module is about

Loading a price list of 20,000 kinds takes half a minute, and at rush hour the server answers "no free connection". By the end of the module the reader can:

- insert many rows fast;
- read exactly as much as needed;
- set the pool up for a load.

## Model: a courier and a garage

A query is a courier's trip to the warehouse. The road takes as long as picking a pack. Twenty thousand trips for one pack are sillier than one trip with twenty thousand. A **connection pool** is a garage with ready cars: starting a new one is expensive, so after a trip it is returned. With few cars couriers wait at the gate; with too many there is a jam at the warehouse.

```mermaid
flowchart LR
  R1[request] --> P{pool: 2 + 1}
  R2[request] --> P
  R3[request] --> P
  R4[request] -.->|waits up to pool_timeout| P
  P --> D[(database)]
```

## Setup

An empty PostgreSQL database `teas_fast` and `pip install sqlalchemy "psycopg[binary]"` are needed.

## Many rows

The file `bulk.py`:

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

```bash
python bulk.py
```

```text
one_by_one     1346 µs per row
objects          89 µs per row
bulk_insert      54 µs per row
copy              3 µs per row
```

Walkthrough:

- `one_by_one` is a trip per row; that is why ten times fewer rows are taken for it. Over a network with a 1 ms delay the difference would be even larger.
- `objects` are ORM objects: the session itself collects them into large `INSERT`s.
- `bulk_insert` is a list of dictionaries without objects.
- `COPY` is a special stream of PostgreSQL that bypasses SQL statements.

The numbers depend on the computer, the order does not.

## How much to read

The table is filled by the previous file. `rows.py`:

```python
import time
import tracemalloc

from sqlalchemy import func, select
from sqlalchemy.orm import Session

from bulk import Sale, engine


def objects(session):
    return sum(sale.total for sale in session.scalars(select(Sale)))


def tuples(session):
    return sum(total for (total,) in session.execute(select(Sale.total)))


def portions(session):
    rows = session.scalars(select(Sale).execution_options(yield_per=500))
    return sum(sale.total for sale in rows)


def in_database(session):
    return session.scalar(select(func.sum(Sale.total)))


for function in (objects, tuples, portions, in_database):
    with Session(engine) as session:
        function(session)  # warm up
    with Session(engine) as session:
        started = time.perf_counter()
        function(session)
        spent = time.perf_counter() - started
    tracemalloc.start()
    with Session(engine) as session:
        total = function(session)
    peak = tracemalloc.get_traced_memory()[1]
    tracemalloc.stop()
    print(f"{function.__name__:12} {spent * 1000:5.0f} ms, peak {peak / 1e6:5.1f} MB, {total}")
```

```bash
python rows.py | tail -n 4
```

```text
objects        162 ms, peak  26.6 MB, 199990000
tuples          31 ms, peak   2.7 MB, 199990000
portions       166 ms, peak   1.3 MB, 199990000
in_database      4 ms, peak   0.0 MB, 199990000
```

- An object keeps its state, a history of changes and a place in the identity map; a sum does not need this.
- `yield_per` does not speed up but saves memory.
- The fastest way is not to carry rows at all.

## The pool

```python
import time
from concurrent.futures import ThreadPoolExecutor

from sqlalchemy import create_engine, text
from sqlalchemy.exc import TimeoutError as PoolTimeout

engine = create_engine(
    "postgresql+psycopg://postgres:postgres@127.0.0.1:5432/postgres",
    pool_size=2, max_overflow=1, pool_timeout=0.5,
)


def request(seconds):
    started = time.perf_counter()
    try:
        with engine.connect() as connection:
            connection.execute(text("SELECT pg_sleep(:s)"), {"s": seconds})
        return f"done in {time.perf_counter() - started:.1f}"
    except PoolTimeout:
        return "no free connection"


with ThreadPoolExecutor(5) as threads:
    print("short queries:", sorted(threads.map(request, [0.2] * 5)))
    print("long queries:", sorted(threads.map(request, [1] * 5)))
print(engine.pool.status())
```

```text
short queries: ['done in 0.4', 'done in 0.4', 'done in 0.4', 'done in 0.6', 'done in 0.6']
long queries: ['done in 1.0', 'done in 1.0', 'done in 1.1', 'no free connection', 'no free connection']
Pool size: 2  Connections in pool: 2 Current Overflow: 0 Current Checked out connections: 0
```

- `pool_size + max_overflow` = 3 connections work at once.
- Short queries waited for their turn. With long ones two did not get a connection within `pool_timeout` and received an error.
- Enlarging the pool is not a cure: first shorten the time for which a connection is taken.

## When to use

| Criterion | Objects | Tuples | An aggregate | `COPY` |
|---|---|---|---|---|
| change and save | yes | no | no | no |
| memory | a lot | little | almost zero | little |
| events and `@validates` | yes | no | no | no |

## Try it yourself

<details>
<summary>Set `pool_size=5` in the last example.</summary>


All long queries finish in a second.


</details>

<details>
<summary>Replace `select(Sale)` with `select(Sale).options(load_only(Sale.total))`.</summary>


It becomes faster but slower than tuples: objects are still created.


</details>

## Beginner mistakes

- ❌ A `commit` after every row → ✅ one per portion.
- ❌ `len(session.scalars(...).all())` → ✅ `select(func.count())`.
- ❌ A new `create_engine` per request → ✅ one per process.

## Summary

- Count trips to the database and not lines of code.
- Objects are for changes, tuples and aggregates for reports.
- The pool is limited, take a connection for a short time.

**Next:** the track is complete. It continues in [PostgreSQL performance](../../../postgresql/modules/09-performance-explain/overview.en.md) and [databases in FastAPI](../../../fastapi/modules/07-database/overview.en.md).

## Related materials

- [Engine and connections](../01-engine-and-connections/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Django ORM performance](../../../django/modules/11-orm-performance/overview.en.md)
- [EF Core performance](../../../entity-framework-core/modules/13-performance/overview.en.md)
- [Database performance in Rust](../../../rust-databases/modules/09-performance/overview.en.md)

## Sources

- [ORM bulk INSERT statements](https://docs.sqlalchemy.org/en/21/orm/queryguide/dml.html#orm-bulk-insert-statements)
- [Connection pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
- [Performance FAQ](https://docs.sqlalchemy.org/en/21/faq/performance.html)
