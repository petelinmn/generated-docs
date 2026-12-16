---
title: "Partitioning: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Partitioning: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `sales` table from the basics:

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

## Local and global indexes

```sql
CREATE INDEX sales_region_local ON sales (region) LOCAL;
CREATE INDEX sales_id_global ON sales (id);
SELECT index_name, partitioned, status FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
```

```text
Index created.

Index created.

INDEX_NAME         PAR STATUS
------------------ --- --------
SALES_ID_GLOBAL    NO  VALID
SALES_REGION_LOCAL YES N/A
```

A **local** index is split like the table. A **global** one is single for the whole table.

## Dropping a partition

```sql
ALTER TABLE sales DROP PARTITION FOR (DATE '2026-01-15');
SELECT index_name, status, orphaned_entries FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
```

```text
Table altered.

INDEX_NAME         STATUS   ORP
------------------ -------- ---
SALES_ID_GLOBAL    UNUSABLE NO
SALES_REGION_LOCAL N/A      NO
```

`DROP PARTITION` removes a month of data instantly, but the global index became `UNUSABLE`.

```sql
ALTER INDEX sales_id_global REBUILD;
ALTER TABLE sales DROP PARTITION FOR (DATE '2026-02-15') UPDATE GLOBAL INDEXES;
SELECT index_name, status, orphaned_entries FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
SELECT COUNT(*) AS rows_left FROM sales;
```

```text
Index altered.

Table altered.

INDEX_NAME         STATUS   ORP
------------------ -------- ---
SALES_ID_GLOBAL    VALID    YES
SALES_REGION_LOCAL N/A      NO

 ROWS_LEFT
----------
      3100
```

With `UPDATE GLOBAL INDEXES` the index stays usable; entries of the dropped partition are cleaned up later (`orphaned_entries = YES`).

## Partition exchange

```sql
CREATE TABLE stage FOR EXCHANGE WITH TABLE sales;
INSERT INTO stage VALUES (100000, DATE '2026-04-10', 'EU', 5);
COMMIT;
INSERT INTO sales VALUES (0, DATE '2026-04-01', 'EU', 0);
DELETE FROM sales WHERE id = 0;
COMMIT;
ALTER TABLE sales EXCHANGE PARTITION FOR (DATE '2026-04-10') WITH TABLE stage;
SELECT COUNT(*) AS april FROM sales PARTITION FOR (DATE '2026-04-10');
SELECT COUNT(*) AS stage_rows FROM stage;
```

```text
Table created.

1 row created.

Commit complete.

1 row created.

1 row deleted.

Commit complete.

Table altered.

     APRIL
----------
         1

STAGE_ROWS
----------
         0
```

`EXCHANGE PARTITION` swaps the segments of a partition and an ordinary table without copying rows: this is how large volumes are loaded and archived.

## Common mistakes

- A partitioning key that the queries do not filter by.
- A forgotten `UPDATE GLOBAL INDEXES` in partition operations.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [VLDB and Partitioning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/vldbg/index.html)
- [SQL Language Reference: ALTER TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/ALTER-TABLE.html)
