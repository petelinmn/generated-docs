---
title: "DDL and constraints"
lang: en
track: sql
kind: module
doc: overview
slug: 06-ddl-and-constraints
part: 1
levels: [1, 2, 3, 4]
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# DDL and constraints

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A schema is a contract between data and application. `CREATE TABLE` defines columns and types, and constraints (`PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK`, `NOT NULL`) make the database reject wrong data no matter which code writes to it. Well-chosen types and constraints remove a whole class of bugs.

## Key ideas

- The column type is the first line of defense: `numeric` for money, `timestamptz` for moments.
- `PRIMARY KEY` is row identity; `UNIQUE` allows several `NULL`s.
- `FOREIGN KEY` keeps referential integrity, `ON DELETE` selects behavior.
- A `CHECK` with a `NULL` condition passes: the check does not fire.
- `ALTER TABLE` changes the schema; on large tables locking matters.
- `NOT VALID` + `VALIDATE` is the safe way to add constraints.
- Metadata is read from `information_schema` and `pg_catalog`.

## Minimal example

```sql
INSERT INTO books (author_id, title, pages) VALUES (1,'Bad',0);
```

```text
ERROR:  new row for relation "books" violates check constraint "books_pages_check"
```

## When to use and when not to

- ✅ Any persistent table: constraints express data invariants.
- ✅ When several applications write to one database.
- ❌ Relying only on application-level checks.
- ❌ `float` for money, `timestamp` without zone for moments.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | Types, `CREATE`/`ALTER`/`DROP` |
| [2. Advanced](advanced.en.md) | `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK`, `NOT NULL` |
| [3. Expert](expert.en.md) | identity, generated, exclusion, deferred constraints, `NOT VALID` |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: data modification](../05-data-modification/overview.en.md)
- [Next module: subqueries and CTEs](../07-subqueries-and-cte/overview.en.md)
- [Relational model](../01-relational-model/overview.en.md)
- [Schema design](../13-schema-design/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Oracle: tables and data types](../../../oracle/modules/02-tables-and-data-types/overview.en.md)
