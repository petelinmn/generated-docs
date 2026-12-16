---
title: "Exercises: execution plans"
lang: en
track: oracle
kind: module
doc: exercises
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
status: draft
updated: 2026-12-16
---

# Exercises: execution plans

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Read a plan

Explain step by step the plan of joining one customer with their orders.

<details><summary>Hint</summary>

Start with `INDEX UNIQUE SCAN`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. Actual rows

Get a plan with `E-Rows`, `A-Rows` and `Buffers`.

<details><summary>Hint</summary>

A hint and `ALLSTATS LAST`.

</details>

<details><summary>Solution</summary>

```sql
SET SERVEROUTPUT OFF
SET FEEDBACK OFF
SELECT /*+ GATHER_PLAN_STATISTICS */ COUNT(*) AS orders_in_perm
FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.city = 'Perm';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY_CURSOR(format => 'BASIC ALLSTATS LAST +PREDICATE'));
SET FEEDBACK ON
SET SERVEROUTPUT ON
```

</details>

## 3. Compare joins

Force a hash join and compare `Buffers`.

<details><summary>Hint</summary>

`LEADING` and `USE_HASH`.

</details>

<details><summary>Solution</summary>

```sql
SET SERVEROUTPUT OFF
SET FEEDBACK OFF
SELECT /*+ GATHER_PLAN_STATISTICS LEADING(c o) USE_HASH(o) */ COUNT(*) AS orders_in_perm
FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.city = 'Perm';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY_CURSOR(format => 'BASIC ALLSTATS LAST'));
SET FEEDBACK ON
SET SERVEROUTPUT ON
```

</details>
