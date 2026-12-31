---
title: "12 · Concurrency: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 12 · Concurrency: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## A deadlock and limits of waiting

```python
from threading import Barrier

from sqlalchemy import select, text
from sqlalchemy.exc import OperationalError
from sqlalchemy.orm import Session

from db import Stock, engine, prepare, run_together

barrier = Barrier(2)


def move(route):
    first, second = route
    try:
        with Session(engine) as session, session.begin():
            session.get(Stock, first, with_for_update=True)
            barrier.wait()
            session.get(Stock, second, with_for_update=True)
    except OperationalError as error:
        print("one of the two:", type(error.orig).__name__)


def move_ordered(route):
    with Session(engine) as session, session.begin():
        rows = select(Stock).where(Stock.tea.in_(route)).order_by(Stock.tea).with_for_update()
        session.scalars(rows).all()


prepare(Assam=5, Sencha=5)
run_together(move, ("Assam", "Sencha"), ("Sencha", "Assam"))
run_together(move_ordered, ("Assam", "Sencha"), ("Sencha", "Assam"))
print("the same order: no deadlock")

with Session(engine) as holder, holder.begin():
    holder.get(Stock, "Assam", with_for_update=True)
    for title, options in (("nowait", {"nowait": True}), ("lock_timeout", {})):
        try:
            with Session(engine) as session, session.begin():
                session.execute(text("SET LOCAL lock_timeout = '200ms'"))
                session.get(Stock, "Assam", with_for_update=options or True)
        except OperationalError as error:
            print(f"{title}: {type(error.orig).__name__}: {str(error.orig).splitlines()[0]}")
```

```bash
python dead.py
```

```text
one of the two: DeadlockDetected
the same order: no deadlock
nowait: LockNotAvailable: could not obtain lock on row in relation "stock"
lock_timeout: LockNotAvailable: canceling statement due to lock timeout
```

- Each took the first row and waits for the second. PostgreSQL cancelled one transaction after a second (`deadlock_timeout`).
- The same order (`ORDER BY` together with `FOR UPDATE`) removes the cause.
- `nowait` refuses at once, `lock_timeout` after the given time.

## An advisory lock

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from db import engine, prepare

prepare()
KEY = 42  # "the nightly report"
with Session(engine) as first, Session(engine) as second:
    print("first:", first.scalar(select(func.pg_try_advisory_xact_lock(KEY))))
    print("second:", second.scalar(select(func.pg_try_advisory_xact_lock(KEY))))
    first.commit()
    print("second after the commit:", second.scalar(select(func.pg_try_advisory_xact_lock(KEY))))
```

```bash
python advisory.py
```

```text
first: True
second: False
second after the commit: True
```

A number and not a row is locked. It is convenient so that one copy of the application starts the nightly report. The `xact` variant is released together with the transaction; the variant without it lives until the connection is closed and is dangerous with a pool.

## PostgreSQL isolation levels

| Level | What is still possible |
|---|---|
| `READ COMMITTED` (default) | a lost update, a non-repeatable read |
| `REPEATABLE READ` | write skew; a conflict of rows gives `40001` |
| `SERIALIZABLE` | nothing, but a retry is needed |
| `AUTOCOMMIT` in SQLAlchemy | it is a mode without a transaction and not a level |

## A reference of `with_for_update`

| Parameter | SQL | When |
|---|---|---|
| — | `FOR UPDATE` | the row will change |
| `read=True` | `FOR SHARE` | do not let it change |
| `key_share=True` | `FOR NO KEY UPDATE` | the key does not change: does not get in the way of foreign keys |
| `nowait=True` | `NOWAIT` | an error is better than waiting |
| `skip_locked=True` | `SKIP LOCKED` | a queue |
| `of=Order` | `OF orders` | lock one table in a `JOIN` |

## Gotchas

- The object is already in the session: `select … with_for_update()` rereads the row, but the attribute values are refreshed only with `populate_existing`. `session.get(..., with_for_update=True)` does it itself.
- `FOR UPDATE` with a `LEFT JOIN` does not work for a table that may be absent: give `of`.
- A bulk `update()` does not check `version_id_col`.
- A session forgotten without a `commit` holds locks: `idle in transaction`.
- After the error `40001` the session must be rolled back; going on in the same transaction is impossible.
- `StaleDataError` comes on `flush` and not on assignment.

## Interview questions

<details>
<summary>What is a lost update?</summary>


Two read one value, and the second one's write erased the first one's.


</details>

<details>
<summary>How does a pessimistic lock differ from an optimistic one?</summary>


The first makes others wait, the second finds a conflict on writing.


</details>

<details>
<summary>How does `version_id_col` work?</summary>


Adds the version to `WHERE` and checks the number of changed rows.


</details>

<details>
<summary>When is `SERIALIZABLE` needed?</summary>


When a rule depends on rows that the transaction itself does not change.


</details>

<details>
<summary>What is repeated on `40001`?</summary>


The whole transaction, from the read.


</details>

<details>
<summary>How do you avoid a deadlock?</summary>


Take rows in one order, keep transactions short.


</details>

<details>
<summary>What is `SKIP LOCKED` for?</summary>


For queues: every worker takes a free row.


</details>

<details>
<summary>Why can a lock not be held between HTTP requests?</summary>


The connection is taken, others wait, the client may never return.


</details>

<details>
<summary>What is write skew?</summary>


Two transactions read something common, change different things and together break a rule.


</details>

<details>
<summary>How do you run a task in one copy only?</summary>


An advisory lock or a row with a lock.


</details>

## Code review checklist

- There is no "read, changed, wrote" without protection.
- There are no network calls in a transaction.
- A retry covers the whole transaction and has no external actions.
- The order of locks is the same.
- There are a `lock_timeout` and a limit of retries.

## Related materials

- [The session](../04-session/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [MVCC and VACUUM](../../../postgresql/modules/06a-mvcc-and-vacuum/overview.en.md)
- [Concurrency in EF Core](../../../entity-framework-core/modules/09-concurrency/overview.en.md)

## Sources

- [Versioning: server side counters](https://docs.sqlalchemy.org/en/21/orm/versioning.html#server-side-version-counters)
- [PostgreSQL: explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
