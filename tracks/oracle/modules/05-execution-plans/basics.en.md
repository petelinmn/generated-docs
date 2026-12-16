---
title: "Execution plans: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Execution plans: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../04-indexes/basics.en.md), [SQL: joins](../../../sql/modules/03-joins/basics.en.md) · **Time:** ~4 h

The module is about getting a plan and reading it. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

10,000 customers (10 of them in Perm) and 200,000 orders, 20 per customer.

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

```text
Table created.

Table created.

10000 rows created.

200000 rows created.

Commit complete.

Index created.

PL/SQL procedure successfully completed.
```

## Getting a plan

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

Read from the inside out: the most nested step first. Here one customer is found by the primary key and their orders are taken by an index. `Rows` is the estimated number of rows, `Cost` an abstract cost that is comparable only between plans of one query.

An asterisk next to `Id` means the step has predicates: `access` limits the search, `filter` discards.

## Full scans are not evil

```sql
EXPLAIN PLAN FOR
SELECT c.city, SUM(o.total) FROM customers c JOIN orders o ON o.customer_id = c.id GROUP BY c.city;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1819830487

-------------------------------------------------
| Id  | Operation           | Name      | Rows  |
-------------------------------------------------
|   0 | SELECT STATEMENT    |           |     2 |
|   1 |  HASH GROUP BY      |           |     2 |
|*  2 |   HASH JOIN         |           |   200K|
|   3 |    TABLE ACCESS FULL| CUSTOMERS | 10000 |
|   4 |    TABLE ACCESS FULL| ORDERS    |   200K|
-------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("O"."CUSTOMER_ID"="C"."ID")

16 rows selected.
```

All rows of both tables are needed, so Oracle reads them entirely and joins them by hash.

## What to remember

- A plan is read from the inside out
- `EXPLAIN PLAN` is an estimate, the cursor is the fact
- Compare the estimate with the fact
- Nested loops for small sets, hash for large ones
- A full scan can be the best
- The optimizer rewrites the query

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [SQL Tuning Guide: Generating and Displaying Execution Plans](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/generating-and-displaying-execution-plans.html)
- [SQL Tuning Guide: Joins](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/joins.html)
- [PL/SQL Packages: DBMS_XPLAN](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_XPLAN.html)
