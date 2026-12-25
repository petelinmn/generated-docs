---
title: "SQL in applications: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 16-sql-in-applications
part: 3
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
versions: "PostgreSQL 17.5, Python 3.14 (sqlite3), SQL:2023"
status: draft
updated: 2026-12-24
---

# SQL in applications: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md), [data modification](../05-data-modification/basics.en.md), [transactions](../12-transactions-and-isolation/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 05](../05-data-modification/basics.en.md) commands were typed by hand in `psql` and in [module 12](../12-transactions-and-isolation/basics.en.md) transactions were a set of commands. An application, however, builds queries from values that came from outside. By the end of the module the reader can:

- pass values as parameters and understand why concatenation opens SQL injection;
- choose column names from a whitelist;
- shape transactions in code and make repeatable operations idempotent.

## The model: the seam between code and database

A query is a text in the SQL language and the values that get into it are data. The danger appears when data becomes part of the text: then a user can change the meaning of the query. The analogy is a form with fields: an answer is written into a field and even if it says “delete all records” it remains an answer and not an instruction. A **parameterized query** works the same way: the query text and the values are passed separately and a value is never parsed as SQL. The other rules follow from this: a transaction matches a business operation and a repeated request after a failure must not double the effect (**idempotency**).

```mermaid
flowchart LR
  A["application"] -->|"SQL text with ?"| D["driver"]
  A -->|"values"| D
  D --> DB["database: parse, then bind values"]
```

## Preparation

The client examples are written in Python with the `sqlite3` module of the standard library: no server is needed and every example runs as a whole (`python3 file.py`). The server examples (`PREPARE`, `ON CONFLICT`) run in PostgreSQL 17 through `psql`.

## SQL injection

If a value is substituted into the query text, the user can change the meaning of the query. A `users` table of three rows; search by name with concatenation:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, role TEXT);
INSERT INTO users VALUES (1,'ann','admin'),(2,'bob','user'),(3,'eve','user');
''')

def find_user(name):
    sql = f"SELECT id, name FROM users WHERE name = '{name}'"   # string concatenation: unsafe
    return sql, conn.execute(sql).fetchall()

print(find_user("bob"))
print(find_user("x' OR '1'='1"))
```

```text
("SELECT id, name FROM users WHERE name = 'bob'", [(2, 'bob')])
("SELECT id, name FROM users WHERE name = 'x' OR '1'='1'", [(1, 'ann'), (2, 'bob'), (3, 'eve')])
```

The input `x' OR '1'='1` turned the condition into `name = 'x' OR '1'='1'` — **all** rows came back. This is the core of [injection](../../../application-security/modules/02-injection/basics.en.md): data became code.

## Parameters

The solution is a **parameterized query**: the query text and the values are passed separately, and a value is never parsed as SQL:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, role TEXT);
INSERT INTO users VALUES (1,'ann','admin'),(2,'bob','user'),(3,'eve','user');
''')

def find_user(name):
    return conn.execute("SELECT id, name FROM users WHERE name = ?", (name,)).fetchall()   # parameter

print(find_user("bob"))
print(find_user("x' OR '1'='1"))
```

```text
[(2, 'bob')]
[]
```

The same malicious string is now just searched as a name, and nothing matches. Parameters are a rule for **all** values, even "trusted" ones: manual escaping is unreliable.

A parameter is a **value**, not a table name, column name or sort direction. A placeholder in `ORDER BY` sorts by a constant — that is, does not sort:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, role TEXT);
INSERT INTO users VALUES (1,'ann','admin'),(2,'bob','user'),(3,'eve','user');
''')

# a placeholder is a value, not an identifier: this sorts by the constant string 'name'
print(conn.execute("SELECT id, name FROM users ORDER BY ? DESC", ("name",)).fetchall())
```

```text
[(1, 'ann'), (2, 'bob'), (3, 'eve')]
```

The order came back as inserted, not by name. If a column name comes from outside, choose it from a **whitelist**:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, role TEXT);
INSERT INTO users VALUES (1,'ann','admin'),(2,'bob','user'),(3,'eve','user');
''')

ALLOWED = {"name": "name", "id": "id"}             # whitelist of identifiers

def list_users(order_by):
    col = ALLOWED[order_by]                        # KeyError for anything else
    return conn.execute(f"SELECT id, name FROM users ORDER BY {col} DESC").fetchall()

print(list_users("name"))
try:
    list_users("name; DROP TABLE users")
except KeyError as e:
    print("rejected:", e)
```

```text
[(3, 'eve'), (2, 'bob'), (1, 'ann')]
rejected: 'name; DROP TABLE users'
```

## Prepared statements

In PostgreSQL a query with parameters can be parsed once and executed many times with different values:

```sql
PREPARE by_id (int) AS SELECT id, v FROM items WHERE id = $1;
EXECUTE by_id(42);
SELECT name, parameter_types FROM pg_prepared_statements;
DEALLOCATE by_id;
```

```text
 id |  v
----+-----
 42 | v42
(1 row)

 name  | parameter_types
-------+-----------------
 by_id | {integer}
(1 row)
```

Drivers usually do the same automatically. A prepared statement lives within a connection, so it has to be accounted for with a connection pool (see below).

> ⚠️ Verify: placeholder syntax depends on the driver (`?` in sqlite3; `%s` in psycopg; `$1` in Npgsql/`pg` and so on), and some drivers substitute parameters on the client instead of sending them to the server separately. Only sqlite3 was run here; for other drivers consult their documentation.

## Transactions in code

A transaction must match the business operation. The `with conn:` context in sqlite3 commits on success and rolls back on an exception:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.execute("CREATE TABLE acc (id INTEGER PRIMARY KEY, balance INT CHECK (balance >= 0))")
conn.execute("INSERT INTO acc VALUES (1, 100), (2, 0)")
conn.commit()

def transfer(src, dst, amount):
    with conn:                                   # commit on success, rollback on exception
        conn.execute("UPDATE acc SET balance = balance - ? WHERE id = ?", (amount, src))
        conn.execute("UPDATE acc SET balance = balance + ? WHERE id = ?", (amount, dst))

transfer(1, 2, 30)
print(conn.execute("SELECT id, balance FROM acc ORDER BY id").fetchall())
try:
    transfer(1, 2, 500)                          # the first UPDATE violates CHECK
except sqlite3.IntegrityError as e:
    print("failed:", e)
print(conn.execute("SELECT id, balance FROM acc ORDER BY id").fetchall())
```

```text
[(1, 70), (2, 30)]
failed: CHECK constraint failed: balance >= 0
[(1, 70), (2, 30)]
```

The transfer of 500 violated `CHECK` on the first `UPDATE`: the exception rolled the transaction back and the balances stayed as they were. Without a shared transaction, money could "vanish" between two `UPDATE`s. Rules: keep transactions short, with no network calls or user waits inside.

## Idempotency

A request that will be repeated after a failure (retry) must not double its effect. An idempotency key with a unique constraint and `ON CONFLICT DO NOTHING`:

```sql
CREATE TABLE payments (idem_key text PRIMARY KEY, amount int NOT NULL);
INSERT INTO payments VALUES ('k-1', 100) ON CONFLICT (idem_key) DO NOTHING;
INSERT INTO payments VALUES ('k-1', 100) ON CONFLICT (idem_key) DO NOTHING;
SELECT * FROM payments;
```

```text
 idem_key | amount
----------+--------
 k-1      |    100
(1 row)
```

The second `INSERT` with the same key created no duplicate and raised no error.

## Security limits

- Parameters protect against injection but not against logical access bugs: permission checks are a separate task.
- The application account must have **minimal privileges** (no `DROP`, no superuser): even with a bug the damage will be limited.
- Do not log parameter values that hold secrets.

## A scenario: a data access layer

A small access layer over an orders table on `sqlite3`: a list of identifiers in `IN`, paging by key and an idempotent payment. All values are passed as parameters; only the number of `?` placeholders is built dynamically.

```python
import sqlite3

conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE orders (id INTEGER PRIMARY KEY, customer TEXT NOT NULL, amount INTEGER NOT NULL);
CREATE TABLE payments (idem_key TEXT PRIMARY KEY, order_id INTEGER NOT NULL, amount INTEGER NOT NULL);
''')
conn.executemany("INSERT INTO orders (customer, amount) VALUES (?, ?)",
                 [("ann", 10), ("bob", 20), ("ann", 30), ("eve", 40), ("bob", 50)])
conn.commit()

def orders_by_ids(ids):
    marks = ", ".join("?" * len(ids))          # one placeholder per value, never the values themselves
    return conn.execute(f"SELECT id, customer FROM orders WHERE id IN ({marks}) ORDER BY id", ids).fetchall()

def page_after(last_id, size):                 # keyset pagination: no OFFSET to skip
    return conn.execute("SELECT id, customer, amount FROM orders WHERE id > ? ORDER BY id LIMIT ?",
                        (last_id, size)).fetchall()

def pay(key, order_id, amount):
    with conn:                                 # commit on success, rollback on exception
        cur = conn.execute("INSERT INTO payments VALUES (?, ?, ?) ON CONFLICT (idem_key) DO NOTHING",
                           (key, order_id, amount))
        return cur.rowcount                    # 1 = new payment, 0 = a repeat of a known request

print("1.", orders_by_ids([2, 4, 5]))

last, page_no = 0, 1
while True:
    rows = page_after(last, 2)
    if not rows:
        break
    print(f"2. page {page_no}:", rows)
    last, page_no = rows[-1][0], page_no + 1

print("3.", pay("req-77", 2, 20), pay("req-77", 2, 20), pay("req-78", 3, 30))
print("4.", conn.execute("SELECT idem_key, order_id, amount FROM payments ORDER BY idem_key").fetchall())
```

```text
1. [(2, 'bob'), (4, 'eve'), (5, 'bob')]
2. page 1: [(1, 'ann', 10), (2, 'bob', 20)]
2. page 2: [(3, 'ann', 30), (4, 'eve', 40)]
2. page 3: [(5, 'bob', 50)]
3. 1 0 1
4. [('req-77', 2, 20), ('req-78', 3, 30)]
```

### Walkthrough

- Line 1: exactly as many placeholders are built for a list of values as there are elements and the values themselves are passed separately. The dynamic query text consists only of `?` signs and is therefore safe.
- Lines 2: paging by key (`WHERE id > ? ... LIMIT ?`) continues from the last shown identifier. Each page reads only its own rows while `OFFSET` would have to skip rows. If records are added between requests there are no gaps or repeats.
- Line 3: the first call `pay('req-77', ...)` returned 1 (the payment was created), the repeat of the same request returned 0 (the key already exists, `ON CONFLICT DO NOTHING`) and the new key `req-78` returned 1 again. A retry after a failure did not double the payment.
- Line 4: the table holds one record per key. The `rowcount` counter makes it possible to tell a new payment from a repeat without a separate query.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a value from a form, URL or file | a parameter `?` / `%s` / `$1` | an f-string and concatenation |
| a column name or a sort direction from a request | a whitelist of names | a parameter: it substitutes a value and not an identifier |
| a list of values in `IN` | placeholders by the number of elements | values glued into the text |
| a repeated query in a loop | a prepared statement or `executemany` | a new query string on every iteration |
| several related changes | one transaction (`with conn:`) | separate autocommits |
| a repeat of a request after a failure | an idempotency key and `ON CONFLICT DO NOTHING` | “check, then insert”: a race |
| a long operation with an external call | the call outside the transaction | a network request inside a transaction |

Comparison with analogues: Raw SQL with parameters gives full control over a query but needs manual mapping of rows to objects. An ORM ([Entity Framework Core](../../../entity-framework-core/overview.en.md), SQLAlchemy) generates queries and parameters itself and removes a whole class of errors but hides the execution plan and may produce extra queries; in complex reports SQL is still written by hand. Stored procedures move logic to the database side. The principles of protection from injection are covered in the [application security](../../../application-security/modules/02-injection/basics.en.md) track and driver features of different DBMSs in the [dialects](../15-dialects/basics.en.md).

## Try it yourself

1. Why does `ORDER BY ?` with the parameter `"name"` not sort by the column `name`?
2. What happens to the balances if the second `UPDATE` in `transfer` fails inside `with conn:`?
3. How can a new payment be told from a repeated request with the same key?

<details>
<summary>Answers</summary>

1. A parameter is a value and not an identifier: the database sorts by the constant string `'name'` and the order stays the original one (section “Parameters”).
2. The exception rolls back the whole transaction including the first `UPDATE`; the balances stay as they were (section “Transactions in code”).
3. By the number of changed rows (`rowcount`): 1 means the payment was created and 0 means the key already existed (line 3 of the scenario).

</details>

## Summary

- Values are passed as parameters and not glued into the query text: this way data does not become code.
- A parameter replaces a value; table and column names are chosen from a whitelist.
- A transaction in code covers exactly one business operation and stays short.
- Operations that are repeated after a failure are made idempotent: a unique key plus `ON CONFLICT DO NOTHING`.
- Parameters protect from injection but do not replace permission checks; the application account gets minimal privileges.

**Next:** the basic part of the track is finished. Deeper topics — query plans, locks, partitioning — are in the [advanced level](advanced.en.md) of this module and in the [expert level](expert.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: PREPARE](https://www.postgresql.org/docs/17/sql-prepare.html)
- [PostgreSQL: plan_cache_mode](https://www.postgresql.org/docs/17/runtime-config-query.html#GUC-PLAN-CACHE-MODE)
- [PostgreSQL: ALTER TABLE (notes on ADD COLUMN)](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL: INSERT ... ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html#SQL-ON-CONFLICT)
- [PostgreSQL: Connection settings (max_connections)](https://www.postgresql.org/docs/17/runtime-config-connection.html)
- [Python: sqlite3 — DB-API 2.0 interface](https://docs.python.org/3/library/sqlite3.html)
- [OWASP: SQL Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
- [Use The Index, Luke: Fetching next page (keyset pagination)](https://use-the-index-luke.com/sql/partial-results/fetch-next-page)
