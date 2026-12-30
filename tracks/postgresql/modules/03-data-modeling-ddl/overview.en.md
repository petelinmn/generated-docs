---
title: "Schema design and DDL"
lang: en
track: postgresql
kind: module
doc: overview
slug: 03-data-modeling-ddl
part: 1
levels: [1, 2, 3, 4]
tags: [ddl, data-types, primary-key, foreign-key, constraints, normalization]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Schema design and DDL

🌐 [Русский](overview.ru.md) · **English**

## In short

DDL describes the structure of a database: tables, columns, types and constraints. Constraints are rules the server checks on every write, so data correctness does not depend on which program writes it. Schema design means choosing types, keys and relations, and then changing them safely once the tables hold data and an application uses them.

## Key ideas

- Pick a type by meaning: money is `numeric`, an instant is `timestamptz`.
- A primary key identifies a row, a foreign key guarantees the parent exists.
- `NOT NULL`, `UNIQUE`, `CHECK` protect data on every write path.
- `CHECK` and `UNIQUE` treat `NULL` in special ways.
- An index on a foreign key does not appear by itself.
- Normalization removes repeated facts.
- Changes go through migrations: expand, migrate, contract.

## Minimal example

```sql
CREATE TABLE customers (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE
);

CREATE TABLE orders (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    amount numeric(12,2) NOT NULL CHECK (amount >= 0)
);
```

## When to use

- ✅ Declare a rule in the schema if it must always hold.
- ❌ Do not push business logic that depends on other rows or external services into `CHECK`.

## Material levels

| Level | Contents |
|---|---|
| [1. Fundamentals](basics.en.md) | types, tables, keys, constraints |
| [2. Advanced theory](advanced.en.md) | normalization, ON DELETE, generated columns, enum, migrations |
| [3. Expert theory](expert.en.md) | catalog, deferred and exclusion constraints, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql 03-data-modeling-ddl level 5` |
| 6. Tests | not created yet — `/learn postgresql 03-data-modeling-ddl level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [02 · SQL queries](../02-sql-queries/overview.en.md).
- Next: [04 · Joins and subqueries](../04-joins-and-subqueries/overview.en.md).
- [System design: choosing storage](../../../system-design/modules/04-data-storage/overview.en.md)
- [List item identity in React](../../../react/modules/04-lists-and-keys/overview.en.md)
- [PostgreSQL partitioning](../10-partitioning/overview.en.md)
- [Recipe: schema migrations](../../recipes/schema-migrations/overview.en.md)
- [Project: inventory service](../../projects/inventory-service/overview.en.md)
- [SQL Server modeling and DDL](../../../mssql/modules/03-data-modeling-ddl/overview.en.md)
- Types and schema in a columnar DBMS: [Data types and schema](../../../clickhouse/modules/02-data-types-and-schema/overview.en.md)

## Sources

- [PostgreSQL 17: data types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: table basics](https://www.postgresql.org/docs/17/ddl-basics.html)
