---
title: "01 · Engine and connections: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 01 · Engine and connections: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The connection pool

The pool class depends on the database: `QueuePool` for file SQLite and server DBMSs, a pool holding one connection per thread for in-memory SQLite, otherwise the database would disappear.

```python
import os
import tempfile

from sqlalchemy import create_engine, text
from sqlalchemy.exc import TimeoutError
from sqlalchemy.pool import QueuePool

path = os.path.join(tempfile.mkdtemp(), "shop.db").replace("\\", "/")
engine = create_engine(f"sqlite:///{path}", poolclass=QueuePool, pool_size=1, max_overflow=0, pool_timeout=0.2)
print(engine.dialect.name, engine.driver, type(engine.pool).__name__)
print(type(create_engine("sqlite:///:memory:").pool).__name__)

first = engine.connect()
try:
    engine.connect()
except TimeoutError as error:
    print(str(error).split(" (")[0])
first.close()  # returns the connection to the pool, does not close it
with engine.connect() as second:
    print(second.execute(text("SELECT 1")).scalar_one())
engine.dispose()
```

```text
sqlite pysqlite QueuePool
SingletonThreadPool
QueuePool limit of size 1 overflow 0 reached, connection timed out, timeout 0.20
1
```

| Parameter | Meaning | Default |
|---|---|---|
| `pool_size` | permanent connections | 5 |
| `max_overflow` | temporary ones above that | 10 |
| `pool_timeout` | wait for a free one, s | 30 |
| `pool_recycle` | age after which a connection is replaced | −1 (none) |
| `pool_pre_ping` | check a connection before handing it out | `False` |

`close()` returns a connection to the pool with a rollback; `engine.dispose()` closes them all. A pool is not inherited across processes: after `fork`, call `engine.dispose(close=False)`.

## Autobegin

A connection opens a transaction by itself on the first `execute`.

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.connect() as conn:
    print(conn.in_transaction())
    conn.execute(text("SELECT 1"))
    print(conn.in_transaction())  # a transaction started implicitly
    try:
        conn.begin()
    except Exception as error:
        print(type(error).__name__)
    conn.commit()
    with conn.begin():
        print(conn.execute(text("SELECT 2")).scalar_one())
```

```text
False
True
InvalidRequestError
2
```

That is why "no `commit`" means a rollback and `begin()` after a query is an error.

## Gotcha: a colon and a missing parameter

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.connect() as conn:
    print(conn.execute(text(r"SELECT 'at 10\:30', :n"), {"n": 1}).one())
    try:
        conn.execute(text("SELECT :a, :b"), {"a": 1})
    except Exception as error:
        print(type(error).__name__, "|", str(error).split("\n")[0])
```

```text
('at 10:30', 1)
StatementError | (sqlalchemy.exc.InvalidRequestError) A value is required for bind parameter 'b'
```

A colon inside an SQL string is escaped with a backslash. A missing parameter is an error raised before the database is reached.

## Isolation level

`create_engine(..., isolation_level="SERIALIZABLE")` or `conn.execution_options(isolation_level=…)` before the transaction starts. The `AUTOCOMMIT` value runs every statement on its own: needed for `CREATE DATABASE` or `VACUUM` in PostgreSQL.

## Reference

| Call | Gives |
|---|---|
| `engine.connect()` | a connection, manual commit |
| `engine.begin()` | a connection inside a transaction |
| `conn.begin()`, `conn.begin_nested()` | a transaction, a savepoint |
| `conn.execute(stmt, params)` | run a SQLAlchemy construct |
| `conn.exec_driver_sql(sql)` | a string straight to the driver |
| `conn.execution_options(...)` | isolation, `yield_per`, `stream_results` |
| `conn.run_sync` | asyncio only |

## Interview questions

<details>
<summary>What does `create_engine` do?</summary>


It creates an object with a dialect and a pool; a connection is opened on first use.


</details>

<details>
<summary>Why a connection pool?</summary>


Opening a connection is expensive and a server limits their number.


</details>

<details>
<summary>How does `begin()` differ from `connect()`?</summary>


`begin()` commits by itself on a successful exit.


</details>

<details>
<summary>What happens to uncommitted changes on close?</summary>


They are rolled back.


</details>

<details>
<summary>How to protect against SQL injection?</summary>


Parameters; object names from an allow-list.


</details>

<details>
<summary>What is `pool_pre_ping`?</summary>


A check query before handing a connection out: a dead one is replaced.


</details>

<details>
<summary>What is a savepoint?</summary>


A point inside a transaction that can be rolled back to.


</details>

<details>
<summary>What is a dialect?</summary>


The layer that accounts for the DBMS and driver: SQL, types, parameters.


</details>

<details>
<summary>How to see the SQL being run?</summary>


`echo=True` or the `sqlalchemy.engine` logger.


</details>

<details>
<summary>Why does a pool run out?</summary>


Connections are not closed or transactions last long; load exceeds `pool_size + max_overflow`.


</details>

## Code review checklist

- One engine per process.
- Connections in `with`.
- All values as parameters.
- A transaction does not span network calls.
- Pool size agrees with the server limit and the number of processes.
- The password comes from the environment and does not reach the log.

## Related materials

- [SQL track](../../../sql/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Django models](../../../django/modules/03-models-and-migrations/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Connection Pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
- [Setting Transaction Isolation Levels](https://docs.sqlalchemy.org/en/21/core/connections.html#setting-transaction-isolation-levels-including-dbapi-autocommit)
- [Textual SQL](https://docs.sqlalchemy.org/en/21/core/sqlelement.html#sqlalchemy.sql.expression.text)
