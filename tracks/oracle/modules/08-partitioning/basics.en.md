---
title: "Partitioning: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Partitioning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Execution plans](../05-execution-plans/basics.en.md), [Indexes](../04-indexes/basics.en.md) · **Time:** ~3 h

The module is about the kinds of partitioning and partition operations. In Enterprise Edition partitioning is a separately licensed option; it is available in Free. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Range partitioning with an interval

```sql
CREATE TABLE sales (id NUMBER, sold DATE NOT NULL, region VARCHAR2(10), amount NUMBER)
PARTITION BY RANGE (sold) INTERVAL (NUMTOYMINTERVAL(1, 'MONTH'))
(PARTITION p0 VALUES LESS THAN (DATE '2026-01-01'));
INSERT INTO sales
SELECT level, DATE '2026-01-01' + MOD(level, 90), CASE MOD(level, 2) WHEN 0 THEN 'EU' ELSE 'US' END, 1
FROM dual CONNECT BY level <= 9000;
COMMIT;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'SALES'); END;
/
SET LONG 20
SELECT partition_position AS pos, num_rows, high_value FROM user_tab_partitions WHERE table_name = 'SALES' ORDER BY partition_position;
SET LONG 80
```

```text
Table created.

9000 rows created.

Commit complete.

PL/SQL procedure successfully completed.

       POS   NUM_ROWS HIGH_VALUE
---------- ---------- ----------------------------------
         1          0 TO_DATE(' 2026-01-01
         2       3100 TO_DATE(' 2026-02-01
         3       2800 TO_DATE(' 2026-03-01
         4       3100 TO_DATE(' 2026-04-01
```

`INTERVAL` creates partitions by itself as data arrives. `HIGH_VALUE` is the exclusive upper bound.

## Partition pruning

```sql
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE sold >= DATE '2026-02-01' AND sold < DATE '2026-03-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE TO_CHAR(sold, 'YYYY-MM') = '2026-02';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 642363238

---------------------------------------------------------
| Id  | Operation               | Name  | Pstart| Pstop |
---------------------------------------------------------
|   0 | SELECT STATEMENT        |       |       |       |
|   1 |  SORT AGGREGATE         |       |       |       |
|   2 |   PARTITION RANGE SINGLE|       |     3 |     3 |
|   3 |    TABLE ACCESS FULL    | SALES |     3 |     3 |
---------------------------------------------------------

10 rows selected.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3519235612

------------------------------------------------------
| Id  | Operation            | Name  | Pstart| Pstop |
------------------------------------------------------
|   0 | SELECT STATEMENT     |       |       |       |
|   1 |  SORT AGGREGATE      |       |       |       |
|   2 |   PARTITION RANGE ALL|       |     1 |1048575|
|   3 |    TABLE ACCESS FULL | SALES |     1 |1048575|
------------------------------------------------------

10 rows selected.
```

`Pstart`/`Pstop` show the partitions read. A condition on the key itself left one. A function over the key disabled pruning: all are read.

A partition can also be addressed directly:

```sql
SELECT COUNT(*) AS february FROM sales PARTITION FOR (DATE '2026-02-15');
```

```text
  FEBRUARY
----------
      2800
```

## What to remember

- One table, several segments
- Pruning works on a condition on the key
- Partition operations are faster than DML
- Local indexes are easier to maintain
- Global ones need `UPDATE GLOBAL INDEXES`
- The option is licensed separately

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [VLDB and Partitioning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/vldbg/index.html)
- [SQL Language Reference: ALTER TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/ALTER-TABLE.html)
