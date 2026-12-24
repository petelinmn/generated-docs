---
title: "Data in microservices"
lang: en
track: microservices
kind: module
doc: overview
slug: 04-data-management
part: 1
levels: [1, 2, 3, 4]
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Data in microservices

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The rule of microservices: each service has its own data, and nobody except the owner reads or writes it directly. This keeps releases independent but removes joins and shared transactions. Other services' data is obtained through an API (API composition) or kept as a replicated copy updated by events; the price is eventual consistency.

## Key ideas

- Database per service: data belongs to one owner and is changed only by it.
- A shared database couples services through the schema: renaming a column breaks someone else's code.
- API composition assembles an answer from several services; without batch requests it produces N+1 calls.
- A replica of data at the consumer speeds up reads but lags behind the source.
- Events align replicas; handlers must be idempotent.
- Consistency between services is eventual: a temporary divergence is normal.
- One writer for every fact: data must not have two owners.

## Minimal example

```python
import sqlite3

# Shared database: the orders service reads the customers table directly.
db = sqlite3.connect(":memory:")
db.executescript("""
    CREATE TABLE customers (id INTEGER PRIMARY KEY, name TEXT);
    CREATE TABLE orders (id INTEGER PRIMARY KEY, customer_id INTEGER, total REAL);
    INSERT INTO customers VALUES (1, 'Ada'), (2, 'Linus');
    INSERT INTO orders VALUES (10, 1, 40.0), (11, 2, 15.0);
""")

def orders_report(conn):
    return conn.execute(
        "SELECT o.id, c.name, o.total FROM orders o JOIN customers c ON c.id = o.customer_id ORDER BY o.id").fetchall()

print("before:", orders_report(db))

# The customers team renames a column in its own release...
db.execute("ALTER TABLE customers RENAME COLUMN name TO full_name")
try:
    orders_report(db)
except sqlite3.OperationalError as e:
    print("orders report broke:", e)
```

Output:

```text
before: [(10, 'Ada', 40.0), (11, 'Linus', 15.0)]
orders report broke: no such column: c.name
```

## When to use and when not

- ✅ Always when services are deployed independently: each has its own database or a schema with closed access.
- ✅ A data replica if reads are frequent and freshness within a fraction of a second is not needed.
- ❌ A shared database "for now": services get tied through it for good.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | database per service, request composition, replicas and events |
| [2. Advanced](advanced.en.md) | CQRS views, data ownership, read and write patterns |
| [3. Expert](expert.en.md) | eventual consistency, gotchas, data migration, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: service communication](../03-communication/overview.en.md)
- Next module: [05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)
- Sagas for changes across several services: [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [Distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)
- [Replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Track glossary](../../glossary.en.md)
