---
title: "Indexes: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Indexes: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Clustering factor

It tells how well the order of rows in the table matches the order of the index: how many times you would move to another block while reading the table in index order.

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

```sql
CREATE INDEX orders_email_ix ON orders (email);
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
CREATE INDEX orders_email_up_ix ON orders (UPPER(email));
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```sql
SELECT i.index_name, i.blevel, i.leaf_blocks, i.clustering_factor, t.blocks AS table_blocks, t.num_rows
FROM user_indexes i JOIN user_tables t ON t.table_name = i.table_name
WHERE i.table_name = 'ORDERS' AND i.index_name IN ('ORDERS_CUSTOMER_IX', 'ORDERS_EMAIL_IX')
ORDER BY i.index_name;
```

```text
INDEX_NAME             BLEVEL LEAF_BLOCKS CLUSTERING_FACTOR TABLE_BLOCKS   NUM_ROWS
------------------ ---------- ----------- ----------------- ------------ ----------
ORDERS_CUSTOMER_IX          1         208            100000         2134     100000
ORDERS_EMAIL_IX             1         459             20871         2134     100000
```

The index on `email` has a factor of 20,871 with 2,134 blocks: rows with close addresses sit together. For the index on `customer_id` the factor equals the number of rows: neighbouring index entries point to different blocks, and reading a range is expensive. With a large share of rows the optimizer picks a full scan, rightly.

## Invisible index

```sql
ALTER INDEX orders_customer_ix INVISIBLE;
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
ALTER INDEX orders_customer_ix VISIBLE;
```

```text
Index altered.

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

   1 - filter("CUSTOMER_ID"=42)

13 rows selected.

Index altered.
```

`INVISIBLE` hides an index from the optimizer but keeps maintaining it: a safe way to check whether it is needed before dropping it.

## Which indexes exist

```sql
CREATE INDEX orders_status_created_ix ON orders (status, created);
EXPLAIN PLAN FOR SELECT COUNT(*) FROM orders WHERE status = 'new' AND created >= DATE '2026-12-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
EXPLAIN PLAN FOR SELECT COUNT(*) FROM orders WHERE created = DATE '2026-12-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```sql
SELECT index_name, column_name, column_position FROM user_ind_columns
WHERE table_name = 'ORDERS' ORDER BY index_name, column_position;
```

```text
INDEX_NAME         COLUMN_NAME  COLUMN_POSITION
------------------ ------------ ---------------
ORDERS_CUSTOMER_IX CUSTOMER_ID                1
ORDERS_EMAIL_IX    EMAIL                      1
ORDERS_EMAIL_UP_IX SYS_NC00007$               1
ORDERS_STATUS_CREA STATUS                     1
TED_IX

ORDERS_STATUS_CREA CREATED                    2
TED_IX

SYS_C008930        ID                         1

6 rows selected.
```

A function-based index is stored as a hidden virtual column `SYS_NC…`; the expression is in `USER_IND_EXPRESSIONS`.

## Reference

| Kind | When | Limits |
|---|---|---|
| B-tree | almost always | does not store an all-`NULL` key |
| unique | integrity constraint | — |
| composite | several columns in the condition | column order matters |
| function-based | condition on an expression | the expression is deterministic |
| reverse key | a hot right edge with a sequence | no range scan over a range |
| bitmap | few values, data warehouses | updates lock many rows; not for OLTP |
| index-organized table | access by primary key | rows live in the index itself |
| local / global | partitioned tables | see [module 08](../08-partitioning/overview.en.md) |

| Access in a plan | Meaning |
|---|---|
| `INDEX UNIQUE SCAN` | at most one row |
| `INDEX RANGE SCAN` | a range of keys |
| `INDEX FULL SCAN` | the whole index in order, replaces a sort |
| `INDEX FAST FULL SCAN` | the whole index as a small table, no order |
| `INDEX SKIP SCAN` | the first column is not given |

`access` in the predicate section limits the walk through the tree, `filter` discards what has been found.

## Gotchas

### Gotcha 1. A function or type conversion over a column

The index on the column is not used (the `UPPER` example). The same happens when a character column is compared with a number: the column is converted.

### Gotcha 2. `IS NULL` does not use the index

A single-column B-tree holds no `NULL`, so the table has to be read.

### Gotcha 3. There is an index but the plan is a full scan

This is not necessarily a mistake: with a large share of rows or a high clustering factor a full scan is cheaper.

## Code review checklist

- [ ] For every frequent query it is clear which index it uses
- [ ] Column order of a composite index: equalities, then the range
- [ ] No function over a column without a matching index
- [ ] Foreign keys are indexed
- [ ] No duplicate indexes (a prefix of another)
- [ ] No bitmap indexes on tables with concurrent changes

## Code review example 1: an index for a query

The application query: `SELECT … FROM orders WHERE UPPER(email) = :mail`. The proposed change:

```sql
CREATE INDEX orders_email_ix ON orders (email);
```

Reviewer comment: the index will not help, because the condition is on an expression. The plan stays `TABLE ACCESS FULL` after the change (see the basics).

The fix is an index on the expression from the query:

```sql
CREATE INDEX orders_email_up_ix ON orders (UPPER(email));
```

And check the plan before and after: without that "an index was added" proves nothing.

## Interview questions

**1. What does an Oracle B-tree index store?**

<details><summary>Answer</summary>

Key values and the `ROWID`s of rows, sorted by key.

</details>

**2. Why does a query with `UPPER(col)` not use an index on `col`?**

<details><summary>Answer</summary>

The tree has no values of the expression; a function-based index is needed.

</details>

**3. What is the clustering factor?**

<details><summary>Answer</summary>

A measure of how row order matches index order; the closer to the number of rows, the more expensive a range read.

</details>

**4. How to choose the column order?**

<details><summary>Answer</summary>

First those given by equality and present in most queries, then range ones.

</details>

**5. What is a skip scan?**

<details><summary>Answer</summary>

Walking an index without a condition on the first column by going through its values.

</details>

**6. Trick: do `NULL`s get into an index?**

<details><summary>Answer</summary>

A key with all columns `NULL` does not; if at least one is not `NULL`, it does.

</details>

**7. Why is a bitmap bad for OLTP?**

<details><summary>Answer</summary>

One entry covers many rows, and a change locks them all.

</details>

**8. How does `FULL SCAN` differ from `FAST FULL SCAN` of an index?**

<details><summary>Answer</summary>

The former follows key order, the latter reads index blocks with multiblock reads and no order.

</details>

**9. How to check whether an index can be dropped?**

<details><summary>Answer</summary>

Make it `INVISIBLE` and watch; there is also usage monitoring in `USER_OBJECT_USAGE` / `DBA_INDEX_USAGE`.

</details>

**10. Does an index always speed up a query?**

<details><summary>Answer</summary>

No: with a large share of rows a full scan is faster.

</details>

## Cheat sheet

```text
equality columns first, then range
function on column -> function-based index
all-NULL keys are not indexed
clustering factor ~ blocks: good; ~ rows: bad
access = limits the index walk, filter = discards afterwards
INVISIBLE before DROP
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Database Concepts: Indexes and Index-Organized Tables](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/indexes-and-index-organized-tables.html)
- [SQL Language Reference: CREATE INDEX](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-INDEX.html)
