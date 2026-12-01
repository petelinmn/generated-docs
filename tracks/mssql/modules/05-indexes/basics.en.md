---
title: "Indexes: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Indexes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [data modeling and DDL](../03-data-modeling-ddl/basics.en.md) · **Time:** ~3 h

## Why

An index is an ordered structure (a B-tree) that finds rows without reading the whole table. You pay with space and slower writes.

| Index | What the leaves hold | Per table |
|---|---|---|
| clustered | the rows themselves, in key order | one |
| nonclustered | the key and a row locator | up to 999 |

A table without a clustered index is a heap. `PRIMARY KEY` creates a clustered one by default.

## Test bed

```sql
CREATE TABLE sales (
    id int IDENTITY PRIMARY KEY,
    customer_id int NOT NULL, status varchar(10) NOT NULL, created date NOT NULL,
    amount decimal(10,2) NOT NULL, code varchar(20) NOT NULL, note nvarchar(100) NULL);

INSERT sales (customer_id, status, created, amount, code, note)
SELECT value % 1000, CASE WHEN value % 100 = 0 THEN 'open' ELSE 'done' END,
       DATEADD(day, value % 365, '2025-01-01'), value % 500, CONCAT('C', value), REPLICATE(N'x', 50)
FROM GENERATE_SERIES(1, 100000);
UPDATE STATISTICS sales WITH FULLSCAN;
```

## Measure

`SET STATISTICS IO ON` shows the number of pages read (logical reads).

```sql
SET STATISTICS IO ON;
SELECT COUNT(*) FROM sales WHERE customer_id = 42;   -- logical reads 1827 (full scan)
GO
CREATE INDEX ix_sales_customer ON sales (customer_id);
GO
SELECT COUNT(*) FROM sales WHERE customer_id = 42;   -- logical reads 2
```

The numbers come from this test bed; yours may differ slightly.

## Seek and scan

An **Index Seek** walks the tree to the needed range, a **Scan** reads the whole index or table. To see a text plan use `SET SHOWPLAN_TEXT ON` (in its own batch).

## Beginner mistakes

- ❌ An index on every column.
- ❌ Assuming a foreign key is already indexed.
- ❌ Judging speed on a tiny table.

## Related materials

- [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)

## Sources

- [Clustered and nonclustered indexes](https://learn.microsoft.com/sql/relational-databases/indexes/clustered-and-nonclustered-indexes-described?view=sql-server-ver16)
- [SET STATISTICS IO](https://learn.microsoft.com/sql/t-sql/statements/set-statistics-io-transact-sql?view=sql-server-ver16)
