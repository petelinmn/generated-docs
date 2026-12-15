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
updated: 2026-12-15
---

# SQL in applications: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md), [data modification](../05-data-modification/basics.en.md), [transactions](../12-transactions-and-isolation/basics.en.md) · **Time:** ~2 h

An application does not type SQL by hand: it builds queries out of values that came from outside. This module is about the seam between code and database. Client examples are written in Python with the built-in `sqlite3` (standard library, run without a server), server examples in PostgreSQL 17.5. Output is copied from a run.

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
