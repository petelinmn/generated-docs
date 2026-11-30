---
title: "psycopg: advanced"
lang: en
track: postgresql
kind: library
doc: advanced
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psycopg: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples continue [basics](basics.en.md); `conn` uses `dict_row`.

## Lists and identifiers

`IN %s` with a tuple does not work; pass a list to `= ANY(%s)`. Table and column names cannot be parameters: use `psycopg.sql`:

```python
from psycopg import sql

conn.execute("SELECT * FROM items WHERE name IN %s", (("pen",),))      # SyntaxError at "$1"
conn.rollback()
conn.execute("SELECT name FROM items WHERE name = ANY(%s)", (["pen"],))
conn.execute(sql.SQL("SELECT count(*) AS n FROM {}").format(sql.Identifier("items")))
print(sql.SQL("SELECT {f} FROM t WHERE x = {v}").format(
    f=sql.Identifier("we ird"), v=sql.Literal("O'Hara")).as_string(conn))
```

```text
SELECT "we ird" FROM t WHERE x = 'O''Hara'
```

## Transactions

After an error the transaction is aborted until rolled back:

```text
UniqueViolation duplicate key value violates unique constraint "items_name_key"
InFailedSqlTransaction current transaction is aborted, commands ignored until end of transaction block
```

`conn.transaction()` scopes a block; a nested block becomes a savepoint:

```python
with conn.transaction():
    conn.execute("INSERT INTO items(name, price) VALUES ('ink', 3)")
    try:
        with conn.transaction():
            conn.execute("INSERT INTO items(name, price) VALUES ('ink', 4)")
    except psycopg.errors.UniqueViolation as e:
        print("savepoint caught", e.sqlstate, e.diag.constraint_name)
conn.commit()
```

```text
savepoint caught 23505 items_name_key
```

If a transaction is already open before `with conn.transaction()`, the block becomes a savepoint inside it and commits nothing itself, hence `conn.commit()`.

Commands such as `VACUUM` need `autocommit=True`:

```text
ActiveSqlTransaction VACUUM cannot run inside a transaction block
```

## Bulk loading

```python
with conn.cursor() as cur:
    cur.executemany("INSERT INTO items(name, price) VALUES (%s, %s)",
                    [(f"n{i}", i) for i in range(3)])
    print(cur.rowcount)
    with cur.copy("COPY items (name, price) FROM STDIN") as copy:
        for i in range(1000):
            copy.write_row((f"c{i}", i % 7))
    print(cur.rowcount)
```

```text
3
1000
```

`COPY` is the fastest route for large volumes.

## Large result sets

An ordinary cursor fetches the whole result into client memory. A server-side (named) cursor streams it:

```python
with psycopg.connect(os.environ["DATABASE_URL"]) as conn2:
    with conn2.cursor(name="big") as cur:
        cur.itersize = 500
        cur.execute("SELECT generate_series(1, 2000)")
        print(sum(r[0] for r in cur))
```

```text
2001000
```

## JSON

A `dict` is not adapted on its own; wrap it in `Jsonb`:

```python
from psycopg.types.json import Jsonb

conn.execute("UPDATE items SET tags = %s WHERE name = 'pen'", [Jsonb({"color": "blue"})])
conn.execute("SELECT %s", [{"a": 1}])   # ProgrammingError: cannot adapt type 'dict'
```

## Connection pool

```python
from psycopg_pool import ConnectionPool

with ConnectionPool(os.environ["DATABASE_URL"], min_size=1, max_size=2, timeout=1) as pool:
    pool.wait()
    with pool.connection() as a, pool.connection() as b:
        with pool.connection():      # PoolTimeout: couldn't get a connection after 1.00 sec
            pass
```

`pool.connection()` commits or rolls back and returns the connection. Size the pool with `max_connections` and the number of application processes in mind.

## Common mistakes

- ❌ Catching an error and carrying on in the same transaction → ✅ `rollback` or a savepoint.
- ❌ Taking a second connection while holding one → ✅ the pool can deadlock.
- ❌ A long transaction around network calls → ✅ short transactions.

## Related materials

- [Operations: connections](../../modules/14-operations/overview.en.md)
- [JSON and operators](../../modules/08-json-and-operators/overview.en.md)

## Sources

- [Transactions management](https://www.psycopg.org/psycopg3/docs/basic/transactions.html)
- [Using COPY](https://www.psycopg.org/psycopg3/docs/basic/copy.html)
- [Connection pools](https://www.psycopg.org/psycopg3/docs/advanced/pool.html)
