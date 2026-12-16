---
title: "SQL dialects"
lang: en
track: sql
kind: module
doc: overview
slug: 15-dialects
part: 3
levels: [1, 2, 3, 4]
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
versions: "PostgreSQL 17.5, SQL Server 2025 (17.0), SQLite 3.50.4, SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL dialects

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The SQL standard covers the core of the language, but pagination, concatenation, `NULL` order, comparison case, typing, upsert and dates differ between PostgreSQL, SQL Server and SQLite. These differences are a source of "works on my DBMS" bugs. The module compares three actually run DBMSs and gives a summary for MySQL and Oracle.

## Key ideas

- `LIMIT` is PostgreSQL/SQLite, `TOP` and `OFFSET ... FETCH` are SQL Server, `FETCH FIRST` is the standard.
- Concatenation: `||` versus `+`; with `NULL` gives `NULL` except the `concat` function.
- `NULL` in sorting: last in PostgreSQL, first in SQL Server and SQLite.
- Case and spaces in `=` depend on the collation: SQL Server is case-insensitive by default.
- SQLite has dynamic typing; `1/0` gives `NULL`.
- Upsert: `ON CONFLICT` (PostgreSQL, SQLite) versus `MERGE` (SQL Server).
- Portability means standard constructs, explicit rules and isolating the dialect in one layer.

## Minimal example

```text
PostgreSQL: SELECT g FROM generate_series(1,5) g ORDER BY g LIMIT 2 OFFSET 1;
SQL Server: SELECT n FROM (VALUES (1),(2),(3),(4),(5)) v(n) ORDER BY n OFFSET 1 ROWS FETCH NEXT 2 ROWS ONLY;
SQLite:     WITH v(n) AS (VALUES (1),(2),(3),(4),(5)) SELECT n FROM v ORDER BY n LIMIT 2 OFFSET 1;
-- the same two rows: 2 and 3
```

## When to use and when not to

- ✅ Before migrating between DBMSs or when supporting several.
- ✅ When the application uses SQL directly, without an ORM.
- ❌ Writing "universal" SQL at the price of giving up your DBMS's features without need.
- ❌ Testing on SQLite code that runs on PostgreSQL in production.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | pagination, concatenation, division, `NULL` ordering, case |
| [2. Advanced](advanced.en.md) | boolean type, `GROUP BY`, string aggregation, typing, upsert, dates, `FULL JOIN` |
| [3. Expert](expert.en.md) | DDL in transactions, quoting, MySQL/Oracle, portable SQL |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: advanced queries](../14-advanced-queries/overview.en.md)
- [Next module: SQL in applications](../16-sql-in-applications/overview.en.md)
- [Set operations and conditionals](../09-set-operations-and-conditionals/overview.en.md)
- [SQL Server (MSSQL track)](../../../mssql/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Oracle: tables and data types](../../../oracle/modules/02-tables-and-data-types/overview.en.md)
