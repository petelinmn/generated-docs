---
title: "Execution plans: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Execution plans: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Two different things: `EXPLAIN PLAN` and the cursor

`EXPLAIN PLAN` parses the statement anew and does not see bind values; the plan in the Shared Pool can differ. The truth is in `DISPLAY_CURSOR` or `V$SQL_PLAN`.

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

## Top-N

```sql
EXPLAIN PLAN FOR SELECT id, total FROM orders ORDER BY id DESC FETCH FIRST 5 ROWS ONLY;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 2185854768

-----------------------------------------------------
| Id  | Operation                     | Name        |
-----------------------------------------------------
|   0 | SELECT STATEMENT              |             |
|*  1 |  COUNT STOPKEY                |             |
|   2 |   VIEW                        |             |
|   3 |    TABLE ACCESS BY INDEX ROWID| ORDERS      |
|   4 |     INDEX FULL SCAN DESCENDING| SYS_C008933 |
-----------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   1 - filter(ROWNUM<=5)

16 rows selected.
```

`ORDER BY id DESC FETCH FIRST 5` does not sort 200,000 rows: the key index is read from the end and stops after five (`COUNT STOPKEY`).

## Query transformations

```sql
EXPLAIN PLAN FOR
SELECT COUNT(*) FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 851744257

-----------------------------------------------------
| Id  | Operation              | Name               |
-----------------------------------------------------
|   0 | SELECT STATEMENT       |                    |
|   1 |  SORT AGGREGATE        |                    |
|*  2 |   HASH JOIN ANTI       |                    |
|   3 |    INDEX FAST FULL SCAN| SYS_C008931        |
|   4 |    INDEX FAST FULL SCAN| ORDERS_CUSTOMER_IX |
-----------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("O"."CUSTOMER_ID"="C"."ID")

16 rows selected.
```

The `NOT EXISTS` subquery became a `HASH JOIN ANTI`, and the tables were not read at all: the indexes were enough (`INDEX FAST FULL SCAN`).

## Adaptive plans

The note `this is an adaptive plan` means Oracle postponed the choice of the join method until execution and could switch after seeing the real number of rows.

## Reference

| Way | Command |
|---|---|
| expected plan | `EXPLAIN PLAN FOR …` + `DBMS_XPLAN.DISPLAY` |
| last executed | `DBMS_XPLAN.DISPLAY_CURSOR(format => 'ALLSTATS LAST')` + the `GATHER_PLAN_STATISTICS` hint |
| by `SQL_ID` | `DBMS_XPLAN.DISPLAY_CURSOR(sql_id, child)` |
| from AWR | `DBMS_XPLAN.DISPLAY_AWR` (needs the Diagnostics Pack licence) |
| in SQL\*Plus | `SET AUTOTRACE TRACEONLY EXPLAIN STATISTICS` |

| Operation | Meaning |
|---|---|
| `NESTED LOOPS` | a lookup on the right for each row on the left |
| `HASH JOIN` | a hash table on the smaller set, a pass over the larger |
| `MERGE JOIN` | merging sorted sets |
| `… SEMI`, `… ANTI` | `EXISTS`, `NOT EXISTS` |
| `SORT ORDER BY`, `HASH GROUP BY` | sorting and grouping |
| `VIEW`, `COUNT STOPKEY` | subquery, stop after N rows |

`DISPLAY` formats: `BASIC`, `TYPICAL`, `ALL`; additions `+PREDICATE`, `+COST`, `+OUTLINE`, `+HINT_REPORT`.

## Gotchas

### Gotcha 1. `DISPLAY_CURSOR` shows the wrong statement

With `SERVEROUTPUT` on, the last executed statement is `BEGIN DBMS_OUTPUT.GET_LINES…`. Turn the output off or give the `sql_id`.

### Gotcha 2. `EXPLAIN PLAN` differs from reality

It does not peek at bind values and ignores adaptation.

### Gotcha 3. `A-Rows` above `E-Rows` is not always a bad estimate

In the inner branch of nested loops `E-Rows` is per run and `A-Rows` is the total: compare `E-Rows × Starts`.

## Code review checklist

- [ ] A slow query comes with the actual plan, not only `EXPLAIN PLAN`
- [ ] Differences between `E-Rows × Starts` and `A-Rows` are checked
- [ ] It is clear why full scans were chosen
- [ ] There is index access inside nested loops
- [ ] No unexpected `MERGE JOIN CARTESIAN`
- [ ] Pagination does not sort everything

## Interview questions

**1. How to read a plan?**

<details><summary>Answer</summary>

From the most nested steps outwards; the first child of a join is the outer side.

</details>

**2. How does `EXPLAIN PLAN` differ from `DISPLAY_CURSOR`?**

<details><summary>Answer</summary>

An estimate against the plan actually executed.

</details>

**3. When do nested loops pay off and when a hash join?**

<details><summary>Answer</summary>

Few rows and an index against large sets joined by equality.

</details>

**4. What are `access` and `filter`?**

<details><summary>Answer</summary>

A condition that limits the search against a condition that discards.

</details>

**5. What does `Starts = 1000` mean?**

<details><summary>Answer</summary>

The step ran 1000 times.

</details>

**6. Trick: can the `Cost` of two different queries be compared?**

<details><summary>Answer</summary>

It makes no sense: it is an internal estimate for one query.

</details>

**7. How to get the plan of a running query?**

<details><summary>Answer</summary>

By `SQL_ID` from `V$SESSION` through `DISPLAY_CURSOR`.

</details>

**8. What is an adaptive plan?**

<details><summary>Answer</summary>

A plan with alternative branches, chosen during execution.

</details>

**9. Is a `FULL TABLE SCAN` always bad?**

<details><summary>Answer</summary>

No, for a large share of a table it is the best way.

</details>

**10. What does `COUNT STOPKEY` do?**

<details><summary>Answer</summary>

Stops fetching after the required number of rows.

</details>

## Cheat sheet

```text
EXPLAIN PLAN FOR ...; DBMS_XPLAN.DISPLAY       -- estimate
/*+ GATHER_PLAN_STATISTICS */ + DISPLAY_CURSOR('ALLSTATS LAST')
SET SERVEROUTPUT OFF before DISPLAY_CURSOR
compare E-Rows*Starts with A-Rows
access narrows, filter discards
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [SQL Tuning Guide: Generating and Displaying Execution Plans](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/generating-and-displaying-execution-plans.html)
- [SQL Tuning Guide: Joins](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/joins.html)
- [PL/SQL Packages: DBMS_XPLAN](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_XPLAN.html)
