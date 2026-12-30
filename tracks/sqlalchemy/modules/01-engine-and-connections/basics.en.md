---
title: "01 · Engine and connections: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 01 · Engine and connections: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** Python: [exceptions and context managers](../../../python/modules/06-exceptions-and-context-managers/basics.en.md); [SQL](../../../sql/overview.en.md): tables, `SELECT`, `INSERT`, transactions · **Time:** ~1.5 h

## What this module is about

"Tea Stall" needs a product database. Between a Python program and a database stands a **driver**, a library that speaks the protocol of a particular DBMS. Drivers differ in how they pass parameters and in their errors. **SQLAlchemy** gives one interface over them. By the end of the module the reader can:

- connect to a database;
- run parameterised queries and read rows;
- manage a transaction;
- prevent SQL injection.

## Model: a dispatch office and taxis

The **Engine** is the object that stands for the database in a program: the address, the **dialect** (specifics of the DBMS) and a connection **pool**. Opening a connection is expensive, so the pool keeps them ready and hands them out in turn, like a dispatch office hands out cars. A **connection** is borrowed for the work and returned. A **transaction** is a group of changes applied as a whole or not at all.

```mermaid
flowchart LR
  A["application"] --> E["Engine"]
  E --> P["pool"] --> C["Connection"]
  C --> D["dialect + driver"] --> DB[("database")]
```

## Preparation

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "sqlalchemy==2.1.*"
```

SQLite comes with Python, so no server is needed for experiments.

## The database address

A connection string looks like `dialect+driver://user:password@host:port/database`.

| Database | Example |
|---|---|
| SQLite in memory | `sqlite:///:memory:` |
| SQLite in a file | `sqlite:///shop.db` |
| PostgreSQL, psycopg 3 | `postgresql+psycopg://user:secret@localhost:5432/shop` |

The password is not written in code: the address comes from an environment variable.

## The first query

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")

with engine.begin() as conn:  # commits on success, rolls back on error
    conn.execute(text("CREATE TABLE product (id INTEGER PRIMARY KEY, name TEXT, price INTEGER)"))
    conn.execute(text("INSERT INTO product (name, price) VALUES (:name, :price)"),
                 [{"name": "Sencha", "price": 500}, {"name": "Assam", "price": 400}])

with engine.connect() as conn:
    result = conn.execute(text("SELECT id, name, price FROM product WHERE price < :limit"),
                          {"limit": 450})
    for row in result:
        print(row.id, row.name, row.price)
```

```text
2 Assam 400
```

Walkthrough:

- `text()` wraps SQL; `:name` and `:price` are **parameters**.
- A list of dictionaries runs one statement several times.
- `engine.begin()` opened a transaction and committed it at the end of the block.
- A result row gives access by column names.

## Transactions

An order takes two products from stock. If the second is short, the first must not be taken either.

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE stock (name TEXT PRIMARY KEY, qty INTEGER CHECK (qty >= 0))"))
    conn.execute(text("INSERT INTO stock VALUES ('Sencha', 5), ('Assam', 1)"))

take = text("UPDATE stock SET qty = qty - :n WHERE name = :name")
try:
    with engine.begin() as conn:
        conn.execute(take, {"name": "Sencha", "n": 2})
        conn.execute(take, {"name": "Assam", "n": 2})  # violates the CHECK
except Exception as error:
    print(type(error).__name__)

with engine.connect() as conn:
    print(conn.execute(text("SELECT * FROM stock ORDER BY name")).all())
    conn.execute(take, {"name": "Sencha", "n": 1})
    # leaving the block without commit()
with engine.connect() as conn:
    print(conn.execute(text("SELECT qty FROM stock WHERE name = 'Sencha'")).scalar_one())
    conn.execute(take, {"name": "Sencha", "n": 1})
    conn.commit()
    print(conn.execute(text("SELECT qty FROM stock WHERE name = 'Sencha'")).scalar_one())
```

```text
IntegrityError
[('Assam', 1), ('Sencha', 5)]
5
4
```

- The first block: the `CHECK` violation undid both changes.
- `connect()` without `commit()`: the change vanished on leaving the block.
- After `commit()` the stock went down.

## Parameters and injection

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE customer (name TEXT)"))
    conn.execute(text("INSERT INTO customer VALUES ('Ann'), ('Bob')"))

evil = "x' OR '1'='1"
with engine.connect() as conn:
    unsafe = conn.execute(text(f"SELECT name FROM customer WHERE name = '{evil}'")).all()
    safe = conn.execute(text("SELECT name FROM customer WHERE name = :name"), {"name": evil}).all()
print("f-string:", unsafe)
print("parameter:", safe)
```

```text
f-string: [('Ann',), ('Bob',)]
parameter: []
```

A quote pasted into the string changed the query itself, and it returned every customer. A parameter travels separately from the SQL text and always stays a value. The rule has no exceptions for user data.

## When to use

**Fits:** ready SQL, reports, service scripts, code that needs no objects.

**Does not fit:** filters assembled dynamically — Core expressions build them more conveniently.

| Tool | Plus | Minus |
|---|---|---|
| driver (`sqlite3`, psycopg) | no dependencies | a different one per DBMS |
| SQLAlchemy `text()` | one interface, a pool | SQL written by hand |
| SQLAlchemy Core and ORM | queries from Python objects | more to learn |

## Try it yourself

<details>
<summary>What does the transaction example print if the last `conn.commit()` is removed?</summary>


The last line is still `4`: the read runs in the same transaction. But on leaving the block the change rolls back, and a new connection sees `5`.


</details>

<details>
<summary>Can a table name be passed as a parameter?</summary>


No. Parameters substitute values only. A table name is chosen from a list known in advance.


</details>

## Beginner mistakes

- ❌ An f-string in SQL → ✅ parameters.
- ❌ A forgotten `commit()` → ✅ `engine.begin()`.
- ❌ A new `create_engine` per query → ✅ one per application.
- ❌ A connection without `with` → ✅ a context manager, otherwise the pool runs out.

## Summary

- One Engine per application, connections come from the pool.
- `begin()` is a transaction with automatic commit, `connect()` with a manual one.
- Parameters separate data from SQL.

**Next:** writing SQL as strings is awkward when filters are assembled on the fly. [Module 02](../02-core-queries/overview.en.md) builds queries from expressions.

## Related materials

- [SQL track](../../../sql/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Django models](../../../django/modules/03-models-and-migrations/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Establishing Connectivity](https://docs.sqlalchemy.org/en/21/tutorial/engine.html)
- [Working with Transactions](https://docs.sqlalchemy.org/en/21/tutorial/dbapi_transactions.html)
- [Database URLs](https://docs.sqlalchemy.org/en/21/core/engines.html#database-urls)
