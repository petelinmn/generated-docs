---
title: "Execution plans"
lang: en
track: oracle
kind: module
doc: overview
slug: 05-execution-plans
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Execution plans

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A plan is the tree of operations Oracle will use to run a query. `EXPLAIN PLAN` shows the **expected** plan, `DBMS_XPLAN.DISPLAY_CURSOR` the one that ran, with actual row counts. The main reading technique: compare the estimate `E-Rows` with the fact `A-Rows`.

## Key ideas

- A plan is read from the inside out
- `EXPLAIN PLAN` is an estimate, the cursor is the fact
- Compare the estimate with the fact
- Nested loops for small sets, hash for large ones
- A full scan can be the best
- The optimizer rewrites the query

## Minimal example

```sql
CREATE TABLE customers (id NUMBER PRIMARY KEY, city VARCHAR2(20));
CREATE TABLE orders (id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL REFERENCES customers, total NUMBER);
INSERT INTO customers SELECT level, CASE WHEN level <= 10 THEN 'Perm' ELSE 'Other' END FROM dual CONNECT BY level <= 10000;
INSERT INTO orders SELECT level, MOD(level, 10000) + 1, MOD(level, 500) FROM dual CONNECT BY level <= 200000;
COMMIT;
CREATE INDEX orders_customer_ix ON orders (customer_id);
BEGIN
  DBMS_STATS.GATHER_TABLE_STATS(USER, 'CUSTOMERS', method_opt => 'FOR ALL COLUMNS SIZE 254');
  DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS');
END;
/
```

```sql
EXPLAIN PLAN FOR
SELECT c.city, o.total FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.id = 7;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'TYPICAL'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3169378954

-----------------------------------------------------------------------------------------------------------
| Id  | Operation                            | Name               | Rows  | Bytes | Cost (%CPU)| Time     |
-----------------------------------------------------------------------------------------------------------
|   0 | SELECT STATEMENT                     |                    |    20 |   360 |    23   (0)| 00:00:01 |
|   1 |  NESTED LOOPS                        |                    |    20 |   360 |    23   (0)| 00:00:01 |
|   2 |   TABLE ACCESS BY INDEX ROWID        | CUSTOMERS          |     1 |    10 |     2   (0)| 00:00:01 |
|*  3 |    INDEX UNIQUE SCAN                 | SYS_C008931        |     1 |       |     1   (0)| 00:00:01 |
|   4 |   TABLE ACCESS BY INDEX ROWID BATCHED| ORDERS             |    20 |   160 |    21   (0)| 00:00:01 |
|*  5 |    INDEX RANGE SCAN                  | ORDERS_CUSTOMER_IX |    20 |       |     1   (0)| 00:00:01 |
-----------------------------------------------------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   3 - access("C"."ID"=7)
   5 - access("O"."CUSTOMER_ID"=7)

18 rows selected.
```

## When you need this

- **Needed:** any analysis of a slow query starts with the plan.
- **Remember:** a plan without actual rows is half the picture.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `EXPLAIN PLAN`, reading the tree |
| [2. Advanced](advanced.en.md) | the actual plan, nested loops and hash join |
| [3. Expert](expert.en.md) | cursors, top-N, transformations, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: indexes](../04-indexes/overview.en.md)
- [Next module: optimizer and statistics](../06-optimizer-and-statistics/overview.en.md)
- [SQL: query plans](../../../sql/modules/11-query-plans/overview.en.md)
- [PostgreSQL: EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Database internals: joins and optimizer](../../../databases-internals/modules/09-joins-and-optimizer/overview.en.md)
- [Track glossary](../../glossary.en.md)
