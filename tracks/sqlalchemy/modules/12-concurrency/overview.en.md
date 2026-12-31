---
title: "12 · Concurrency"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 12-concurrency
part: 3
levels: [1, 2, 3, 4]
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 12 · Concurrency

🌐 [Русский](overview.ru.md) · **English**

> Two transactions that read the same thing can erase each other's work. There are three kinds of protection: computing in the database, a row lock and a version number.

## In short

The module sells one pack of tea to two buyers at once, catches a lost update, serializes transactions with a retry and builds a queue of jobs.

## Key ideas

- "Read, changed, wrote" without protection loses changes.
- `count = count - 1` in SQL is safe by itself.
- `with_for_update` is a pessimistic lock, `version_id_col` an optimistic one.
- `SERIALIZABLE` needs the transaction to be retried.
- Locks are taken in the same order.

## Minimal example

Without a lock, with a lock and with computing in the database; `db.py` is described in [the basics](basics.en.md):

```python
from threading import Barrier

from sqlalchemy import select, update
from sqlalchemy.orm import Session

from db import Stock, engine, prepare, run_together

both_have_read = Barrier(2)


def careless(_):
    with Session(engine) as session, session.begin():
        stock = session.get(Stock, "Sencha")
        both_have_read.wait()  # both sellers saw the same number
        stock.count -= 1


def locking(_):
    with Session(engine) as session, session.begin():
        stock = session.get(Stock, "Sencha", with_for_update=True)
        stock.count -= 1


def in_database(_):
    with Session(engine) as session, session.begin():
        session.execute(update(Stock).where(Stock.tea == "Sencha").values(count=Stock.count - 1))


for function in (careless, locking, in_database):
    prepare(Sencha=10)
    run_together(function, 1, 2)
    with Session(engine) as session:
        print(f"{function.__name__}: sold 2, left", session.scalar(select(Stock.count)))
```

## When to use it and when not

| Task | Tool |
|---|---|
| a counter, a remainder | `UPDATE … SET count = count - 1` |
| checking several conditions, then writing | `with_for_update` |
| a form edited for minutes | a version number |
| a rule over many rows | `SERIALIZABLE` |
| a queue of jobs | `skip_locked` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a lost update, `FOR UPDATE`, a version number |
| [2. Advanced](advanced.en.md) | `SERIALIZABLE` with a retry, a queue of jobs |
| [3. Expert](expert.en.md) | deadlocks, advisory locks, a reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 12-concurrency level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 12-concurrency level 6` |

## Related materials

- [The session](../04-session/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [MVCC and VACUUM](../../../postgresql/modules/06a-mvcc-and-vacuum/overview.en.md)
- [Concurrency in EF Core](../../../entity-framework-core/modules/09-concurrency/overview.en.md)
