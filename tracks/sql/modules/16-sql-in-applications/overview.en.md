---
title: "SQL in applications"
lang: en
track: sql
kind: module
doc: overview
slug: 16-sql-in-applications
part: 3
levels: [1, 2, 3, 4]
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
versions: "PostgreSQL 17.5, Python 3.14 (sqlite3), SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL in applications

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An application builds SQL from external values. Parameterized queries protect against injection, transactions define business-operation boundaries, N+1 and OFFSET pagination break performance, and migrations and connection pooling make operation possible. The module shows these techniques on runnable Python (sqlite3) and PostgreSQL examples.

## Key ideas

- Values only as parameters; identifiers only from a whitelist.
- A transaction equals a business operation: short, no network calls inside.
- Idempotency through a unique key and `ON CONFLICT`.
- N+1: count queries per application request.
- The connection pool is bounded by the server's `max_connections`.
- Keyset pagination instead of a large `OFFSET`.
- Migrations: versions, expand → backfill → contract, idempotency.

## Minimal example

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.execute("CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT)")
conn.execute("INSERT INTO users (name) VALUES (?)", ("x' OR '1'='1",))   # a value, not SQL
print(conn.execute("SELECT name FROM users WHERE name = ?", ("x' OR '1'='1",)).fetchall())
```

```text
[("x' OR '1'='1",)]
```

## When to use and when not to

- ✅ Any code that sends user values to a database.
- ✅ When reviewing data access and before deploying migrations.
- ❌ Concatenating values into SQL "because it is internal data".
- ❌ Long transactions with external service calls inside.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | injection, parameters, whitelist, prepared statements |
| [2. Advanced](advanced.en.md) | transactions in code, idempotency, N+1, connection pool |
| [3. Expert](expert.en.md) | generic and custom plans, keyset pagination, migrations, ORM |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: SQL dialects](../15-dialects/overview.en.md)
- [Transactions and isolation](../12-transactions-and-isolation/overview.en.md)
- [Indexes](../10-indexes/overview.en.md)
- [Injection (application-security)](../../../application-security/modules/02-injection/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [PL/SQL: cursors](../../../plsql/modules/03-cursors/overview.en.md)
- [01 · database/sql (Go databases)](../../../go-databases/modules/01-database-sql/overview.en.md)
