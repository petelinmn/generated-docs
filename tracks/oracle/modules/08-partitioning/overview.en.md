---
title: "Partitioning"
lang: en
track: oracle
kind: module
doc: overview
slug: 08-partitioning
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Partitioning

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A partitioned table is one logical table made of several segments. A query with a condition on the key reads only the needed partitions (**partition pruning**), and old data is removed or swapped by a partition operation instead of millions of `DELETE`s. Global indexes need attention then.

## Key ideas

- One table, several segments
- Pruning works on a condition on the key
- Partition operations are faster than DML
- Local indexes are easier to maintain
- Global ones need `UPDATE GLOBAL INDEXES`
- The option is licensed separately

## Minimal example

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

## When you need this

- **Needed:** very large tables with removal or load by periods.
- **Not needed:** small tables.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | ranges, interval, pruning |
| [2. Advanced](advanced.en.md) | indexes, drop and exchange of partitions |
| [3. Expert](expert.en.md) | list, hash, row movement |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: cursors and the Shared Pool](../07-cursors-and-shared-pool/overview.en.md)
- [Next module: redo and recovery](../09-redo-and-recovery/overview.en.md)
- [PostgreSQL: partitioning](../../../postgresql/modules/10-partitioning/overview.en.md)
- [Database internals: partitioning and sharding](../../../databases-internals/modules/12-partitioning-and-sharding/overview.en.md)
- [Track glossary](../../glossary.en.md)
