---
title: "Exercises: partitioning"
lang: en
track: oracle
kind: module
doc: exercises
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
status: draft
updated: 2026-12-16
---

# Exercises: partitioning

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Pruning

A query for February must read one partition.

<details><summary>Hint</summary>

A half-open range on `sold`.

</details>

<details><summary>Solution</summary>

```sql
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE sold >= DATE '2026-02-01' AND sold < DATE '2026-03-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE TO_CHAR(sold, 'YYYY-MM') = '2026-02';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
```

</details>

## 2. Indexes

Create a local and a global index and check the status.

<details><summary>Hint</summary>

`USER_INDEXES`.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX sales_region_local ON sales (region) LOCAL;
CREATE INDEX sales_id_global ON sales (id);
SELECT index_name, partitioned, status FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
```

</details>

## 3. Safe removal

Drop a partition without breaking the global index.

<details><summary>Hint</summary>

`UPDATE GLOBAL INDEXES`.

</details>

<details><summary>Solution</summary>

```sql
ALTER INDEX sales_id_global REBUILD;
ALTER TABLE sales DROP PARTITION FOR (DATE '2026-02-15') UPDATE GLOBAL INDEXES;
SELECT index_name, status, orphaned_entries FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
SELECT COUNT(*) AS rows_left FROM sales;
```

</details>
