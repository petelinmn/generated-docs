---
title: "Indexes: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Indexes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Oracle architecture](../01-architecture/basics.en.md), [SQL: indexes](../../../sql/modules/10-indexes/basics.en.md) · **Time:** ~4 h

The module is about when an index is used, when it is not and why. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

100,000 orders, 100 per customer.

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

```text
Table created.

100000 rows created.

Commit complete.

PL/SQL procedure successfully completed.
```

## Without an index and with one

```sql
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1275100350

--------------------------------------------
| Id  | Operation         | Name   | Rows  |
--------------------------------------------
|   0 | SELECT STATEMENT  |        |   100 |
|*  1 |  TABLE ACCESS FULL| ORDERS |   100 |
--------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   1 - filter("CUSTOMER_ID"=42)

13 rows selected.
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

`TABLE ACCESS FULL` reads every block of the table. `INDEX RANGE SCAN` finds the entries with the key in the tree, and `TABLE ACCESS BY INDEX ROWID` reads the rows by their addresses. A primary key and `UNIQUE` get an index automatically.

## A function over a column

```sql
CREATE INDEX orders_email_ix ON orders (email);
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
CREATE INDEX orders_email_up_ix ON orders (UPPER(email));
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```text
Index created.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1275100350

------------------------------------
| Id  | Operation         | Name   |
------------------------------------
|   0 | SELECT STATEMENT  |        |
|*  1 |  TABLE ACCESS FULL| ORDERS |
------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   1 - filter(UPPER("EMAIL")='USER42@EXAMPLE.COM')

13 rows selected.

Index created.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 240280129

------------------------------------------------------------------
| Id  | Operation                           | Name               |
------------------------------------------------------------------
|   0 | SELECT STATEMENT                    |                    |
|   1 |  TABLE ACCESS BY INDEX ROWID BATCHED| ORDERS             |
|*  2 |   INDEX RANGE SCAN                  | ORDERS_EMAIL_UP_IX |
------------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access(UPPER("EMAIL")='USER42@EXAMPLE.COM')

14 rows selected.
```

An index on `email` is useless for `UPPER(email)`: the tree holds the original values. You need an index on the same expression (a function-based index), or store the values already normalised.

## What to remember

- An index gives a `ROWID`
- The column order of a composite index decides everything
- A function over a column disables an ordinary index
- `NULL`s are not indexed when the whole key is `NULL`
- The clustering factor defines the price of a range
- Check the plan, not the existence of an index

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Concepts: Indexes and Index-Organized Tables](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/indexes-and-index-organized-tables.html)
- [SQL Language Reference: CREATE INDEX](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-INDEX.html)
