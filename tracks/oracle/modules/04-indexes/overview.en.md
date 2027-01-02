---
title: "Indexes"
lang: en
track: oracle
kind: module
doc: overview
slug: 04-indexes
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Indexes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The main Oracle index is a B-tree: it finds a `ROWID`, which is used to read the row. An index helps when a small share of rows is needed, and how much it helps depends on the **clustering factor**. A composite index starts with equality columns, a function over a column needs a function-based index, and rows whose key is entirely `NULL` are not stored in a B-tree.

## Key ideas

- An index gives a `ROWID`
- The column order of a composite index decides everything
- A function over a column disables an ordinary index
- `NULL`s are not indexed when the whole key is `NULL`
- The clustering factor defines the price of a range
- Check the plan, not the existence of an index

## Minimal example

```sql
CREATE TABLE orders (
  id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL, status VARCHAR2(10) NOT NULL,
  created DATE NOT NULL, email VARCHAR2(50), pad VARCHAR2(100));
INSERT INTO orders
SELECT level, MOD(level, 1000),
       CASE WHEN MOD(level, 100) = 0 THEN 'new' ELSE 'done' END,
       DATE '2026-01-01' + MOD(level, 365), 'user' || level || '@example.com', RPAD('x', 100, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS'); END;
/
```

```sql
CREATE INDEX orders_customer_ix ON orders (customer_id);
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

```text
Index created.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3735722497

--------------------------------------------------------------------------
| Id  | Operation                           | Name               | Rows  |
--------------------------------------------------------------------------
|   0 | SELECT STATEMENT                    |                    |   100 |
|   1 |  TABLE ACCESS BY INDEX ROWID BATCHED| ORDERS             |   100 |
|*  2 |   INDEX RANGE SCAN                  | ORDERS_CUSTOMER_IX |   100 |
--------------------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("CUSTOMER_ID"=42)

14 rows selected.
```

## When you need this

- **Needed:** selecting a small share of rows, joins, uniqueness.
- **Not needed:** small tables and queries that read almost everything.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | B-tree, access by `ROWID`, function-based index |
| [2. Advanced](advanced.en.md) | composite indexes, `NULL`, partial uniqueness |
| [3. Expert](expert.en.md) | clustering factor, kinds of indexes, review |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: execution plans](../05-execution-plans/overview.en.md)
- [SQL: indexes](../../../sql/modules/10-indexes/overview.en.md)
- [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)
- [Database internals: B-trees](../../../databases-internals/modules/02-btree/overview.en.md)
- [Track glossary](../../glossary.en.md)
