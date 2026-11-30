---
title: "psycopg: basics"
lang: en
track: postgresql
kind: library
doc: basics
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psycopg: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL queries](../../modules/02-sql-queries/basics.en.md), Python · **Time:** ~2 h

psycopg 3 is the PostgreSQL driver for Python: connections, parameters, transactions, `COPY`, async.

## Installation

```bash
pip install "psycopg[binary,pool]"
export DATABASE_URL=postgresql://postgres:learn@127.0.0.1:5432/learn
```

`binary` installs a prebuilt libpq, `pool` the `psycopg_pool` package. Take the connection string from the environment, not from code.

## Quick start

```python
import os
from decimal import Decimal
import psycopg

with psycopg.connect(os.environ["DATABASE_URL"]) as conn:
    conn.execute("DROP TABLE IF EXISTS items")
    conn.execute("""CREATE TABLE items (id serial PRIMARY KEY, name text UNIQUE NOT NULL,
                    price numeric(10,2) NOT NULL, tags jsonb)""")
    cur = conn.execute("INSERT INTO items (name, price) VALUES (%s, %s) RETURNING id",
                       ("pen", Decimal("1.50")))
    print(cur.fetchone())
    print(conn.execute("SELECT name, price FROM items WHERE price > %(min)s", {"min": 1}).fetchall())
print(conn.closed)
```

```text
(1,)
[('pen', Decimal('1.50'))]
True
```

Leaving the `with` block **commits the transaction** (rolls back on an exception) and closes the connection. `numeric` arrives as `Decimal`.

## Parameters

The lines below run inside an open connection. Values are passed apart from the SQL. The placeholder is always `%s` (or `%(name)s`) for any type and **without quotes**:

```python
conn.execute("SELECT %s", "abc")          # TypeError: parameters must be a sequence or a mapping
conn.execute("SELECT '%s'", (1,))         # returns the text '$1', not 1
conn.execute("SELECT 10 % 3, %s", (1,))   # ProgrammingError: incomplete placeholder
conn.execute("SELECT 10 %% 3, %s", (1,))  # a literal % is doubled
```

A single parameter is `(value,)` or `[value]`.

## Result rows

```python
from psycopg.rows import dict_row

with psycopg.connect(os.environ["DATABASE_URL"], row_factory=dict_row) as conn:
    print(conn.execute("SELECT * FROM items").fetchall())
```

```text
[{'id': 1, 'name': 'pen', 'price': Decimal('1.50'), 'tags': None}]
```

## Beginner mistakes

- ❌ f-strings in SQL → ✅ parameters.
- ❌ A new connection per web request → ✅ a pool.
- ❌ Forgetting that without `autocommit` the first query opens a transaction → ✅ commit or use `with`.

## Related materials

- [Transactions](../../modules/06-transactions/overview.en.md)
- [Security](../../modules/13-security/overview.en.md)
- [Python](../../../python/overview.en.md)

## Sources

- [Basic module usage](https://www.psycopg.org/psycopg3/docs/basic/usage.html)
- [Passing parameters](https://www.psycopg.org/psycopg3/docs/basic/params.html)
