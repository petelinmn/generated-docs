---
title: "10 · Testing: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 10-testing
part: 2
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## A race

A rollback does not suit checking locks: everybody has one transaction, there is nobody to compete with. Separate connections are needed:

```python
import os
from concurrent.futures import ThreadPoolExecutor

from sqlalchemy import create_engine
from sqlalchemy.orm import Session

from shop import Base, OutOfStock, Stock, place_order

engine = create_engine(os.environ["TEST_DATABASE_URL"])
Base.metadata.drop_all(engine)
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add(Stock(tea="Sencha", count=5))


def buy(_):
    with Session(engine) as session:  # a real connection of its own: no shared transaction
        try:
            return bool(place_order(session, "Sencha", 1).id)
        except OutOfStock:
            return False


with ThreadPoolExecutor(8) as pool:
    results = list(pool.map(buy, range(8)))
with Session(engine) as session:
    print("sold:", results.count(True), "refused:", results.count(False), "left:", session.get(Stock, "Sencha").count)
Base.metadata.drop_all(engine)
```

```bash
export TEST_DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas_test
python race.py
```

```text
sold: 5 refused: 3 left: 0
```

Eight buyers, five packs: exactly five are sold. Remove `with_for_update=True`, and two read the same remainder and write the same number, while more than five packs are sold. The `CHECK` constraint does not notice this: the remainder does not become negative. Locks are the topic of [module 12](../12-concurrency/overview.en.md).

## Running in parallel

`pytest-xdist` runs tests in several processes. Every process needs its own database: the name of the process is in the variable `PYTEST_XDIST_WORKER`. In PostgreSQL a database is quickly copied from a template: `CREATE DATABASE teas_gw1 TEMPLATE teas_test`.

## A reference of `join_transaction_mode`

| Value | `commit` in the code | `rollback` in the code |
|---|---|---|
| `conditional_savepoint` (default) | does not touch the outer one | rolls the outer one back |
| `create_savepoint` | commits the savepoint | rolls the savepoint back |
| `control_fully` | commits the outer one | rolls the outer one back |
| `rollback_only` | does not touch the outer one | rolls the outer one back |

If an outer savepoint is already open, the first mode behaves like `create_savepoint`.

## Gotchas

- Sequences are not rolled back: order numbers grow from test to test. Do not check `id == 1`.
- `now()` in PostgreSQL is the start time of the transaction: inside a test it is the same for all rows.
- Deferred constraints and `ON COMMIT` triggers do not fire without a real commit.
- An object from the identity map hides an error: call `session.expire_all()` before the check.
- A database error outside a savepoint aborts the whole transaction: `current transaction is aborted`.
- Data factories (`factory_boy`) must use the test's session and not their own.

## Interview questions

<details>
<summary>How do you isolate tests with a database?</summary>


An outer transaction with a rollback; for races, cleaning the tables.


</details>

<details>
<summary>What do you do if the code calls `commit`?</summary>


Give it a savepoint: `join_transaction_mode="create_savepoint"`.


</details>

<details>
<summary>Why not SQLite in memory?</summary>


Different types, locks, functions and strictness.


</details>

<details>
<summary>How do you catch N+1 with a test?</summary>


Count queries with the event `before_cursor_execute`.


</details>

<details>
<summary>Why can `id == 1` not be checked?</summary>


Sequences do not take part in a rollback.


</details>

<details>
<summary>How do you check a lock?</summary>


Several real connections and threads, without a shared transaction.


</details>

<details>
<summary>How do you speed the run up?</summary>


Create the schema once, run processes in parallel with separate databases.


</details>

<details>
<summary>Is it worth replacing the session with a stub?</summary>


Not for queries: the stub is checked and not the SQL.


</details>

<details>
<summary>`create_all` or migrations?</summary>


Migrations: it is checked at the same time that they give the right schema.


</details>

<details>
<summary>What is `testcontainers`?</summary>


A library that runs a database in Docker for the time of the run.


</details>

## Code review checklist

- The DBMS and its version match production.
- A test does not depend on the order and on others' data.
- The address of the test database is a separate variable.
- There is a check of the number of queries for lists.
- Concurrent code is checked with real connections.

## Related materials

- [The session](../04-session/overview.en.md)
- [Alembic migrations](../08-alembic/overview.en.md)
- [Testing FastAPI](../../../fastapi/modules/09-testing/overview.en.md)
- [Testing Django](../../../django/modules/08-testing/overview.en.md)
- [Testing with EF Core](../../../entity-framework-core/modules/14-testing/overview.en.md)

## Sources

- [Session API: join_transaction_mode](https://docs.sqlalchemy.org/en/21/orm/session_api.html#sqlalchemy.orm.Session.params.join_transaction_mode)
- [PostgreSQL: template databases](https://www.postgresql.org/docs/17/manage-ag-templatedbs.html)
