---
title: "Tables and data types"
lang: en
track: oracle
kind: module
doc: overview
slug: 02-tables-and-data-types
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Tables and data types

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The main Oracle types are `NUMBER`, `VARCHAR2`, `DATE`, `TIMESTAMP` and, since 23ai, `BOOLEAN` in SQL. The main differences from other databases: **an empty string is `NULL`**, `DATE` stores the time, DDL commits the transaction. Keys come from identity columns or sequences, and constraints keep the data correct.

## Key ideas

- An empty string is `NULL`
- `DATE` stores the time
- `NUMBER` is decimal and exact
- DDL commits the transaction
- A sequence does not give gapless numbering
- Data rules belong in constraints

## Minimal example

```sql
CREATE TABLE s (id NUMBER, v VARCHAR2(10));
INSERT INTO s VALUES (1, '');
INSERT INTO s VALUES (2, ' ');
SELECT id, NVL2(v, 'not null', 'NULL') AS state, LENGTH(v) AS len FROM s ORDER BY id;
SELECT COUNT(*) AS eq_empty FROM s WHERE v = '';
SELECT 'a' || NULL || 'b' AS concat_null FROM dual;
```

```text
Table created.

1 row created.

1 row created.

        ID STATE           LEN
---------- -------- ----------
         1 NULL
         2 not null          1

  EQ_EMPTY
----------
         0

CO
--
ab
```

## When you need this

- **Needed:** when designing a schema and porting an application from another database.
- **Watch when porting:** `NULL` and the empty string, `DATE`, transactional DDL.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | numbers, strings, dates, keys and constraints |
| [2. Advanced](advanced.en.md) | sequences, DDL, deferred constraints, new in 23ai |
| [3. Expert](expert.en.md) | conversions, `NULL`, type reference, schema review |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: architecture](../01-architecture/overview.en.md)
- [Next module: transactions and undo](../03-transactions-and-undo/overview.en.md)
- [SQL: DDL and constraints](../../../sql/modules/06-ddl-and-constraints/overview.en.md)
- [SQL: dialects](../../../sql/modules/15-dialects/overview.en.md)
- [PL/SQL: SQL inside PL/SQL](../../../plsql/modules/02-sql-in-plsql/overview.en.md)
- [Track glossary](../../glossary.en.md)
