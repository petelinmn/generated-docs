---
title: "Indexes: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Indexes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Rows live on 8 KB pages. A B-tree has a root, intermediate levels and leaves. A nonclustered index refers to a row by the clustered key, and in a heap by a physical row identifier (RID). A wide clustered key therefore bloats every index.

## Limits

| Limit | Value |
|---|---|
| key columns per index | 32 |
| bytes in a clustered key | 900 |
| bytes in a nonclustered key | 1700 |
| nonclustered indexes per table | 999 |

Non-key columns from `INCLUDE` do not count against the key size.

## Columnstore indexes

Data is stored by column, in rowgroups of up to 1,048,576 rows, compressed. They speed up analytics: aggregates over large volumes. Small inserts first go to the delta store (an ordinary B-tree); a bulk load of 102,400 rows or more goes straight into a compressed rowgroup.

```sql
CREATE NONCLUSTERED COLUMNSTORE INDEX ncci ON sales (customer_id, created, amount);
```

## Maintenance

| Command | What it does |
|---|---|
| `ALTER INDEX ... REORGANIZE` | compacts and orders the leaves, always online |
| `ALTER INDEX ... REBUILD` | builds the index anew |
| `... WITH (ONLINE = ON)` | rebuild without a long lock; availability depends on the edition |
| `... WITH (FILLFACTOR = 90)` | leave room on pages |
| `ALTER INDEX ... DISABLE` | disable; a rebuild enables it |
| `UPDATE STATISTICS` | refresh statistics |

`sys.dm_db_index_physical_stats` shows fragmentation. Do not rebuild on a schedule without a reason: often what helps is the refreshed statistics.

## Gotchas

- A disabled **clustered** index makes the table inaccessible.
- A unique index lets only one `NULL` through.
- Column order in `INCLUDE` does not matter for searching, in the key it does.
- Every index slows `INSERT`, `DELETE` and some `UPDATE`s.

## Trade-offs

| Workload | What fits |
|---|---|
| key lookups, frequent changes | B-trees (rowstore) |
| reports over millions of rows | columnstore |
| a small "hot" part of the data | a filtered index |

## Interview questions

**1. Clustered versus nonclustered?**

<details><summary>Answer</summary>

Clustered leaves hold the rows; nonclustered hold the key and a locator.

</details>

**2. How many clustered indexes are possible?**

<details><summary>Answer</summary>

One.

</details>

**3. What is a Key Lookup?**

<details><summary>Answer</summary>

A visit to the clustered index for columns missing from the nonclustered one.

</details>

**4. What does `INCLUDE` give?**

<details><summary>Answer</summary>

Query coverage without widening the key.

</details>

**5. What is SARG?**

<details><summary>Answer</summary>

A condition that allows a seek.

</details>

**6. Why is a `varchar` column scanned with `N'...'`?**

<details><summary>Answer</summary>

The column's type is converted.

</details>

**7. Trick: how many `NULL`s does a unique index allow?**

<details><summary>Answer</summary>

One.

</details>

**8. What is a heap?**

<details><summary>Answer</summary>

A table without a clustered index.

</details>

**9. When is columnstore needed?**

<details><summary>Answer</summary>

For analytics over large volumes.

</details>

**10. `REORGANIZE` or `REBUILD`?**

<details><summary>Answer</summary>

The former is lighter and always online, the latter builds anew.

</details>

**11. Why is a random GUID a poor clustered key?**

<details><summary>Answer</summary>

Inserts hit random pages causing splits; the key is wide too.

</details>

## Cheat sheet

- Equality first in the key.
- Selected columns in `INCLUDE`.
- No functions over the column.
- Measure logical reads.

## Sources

- [Maximum capacity specifications](https://learn.microsoft.com/sql/sql-server/maximum-capacity-specifications-for-sql-server?view=sql-server-ver16)
- [Columnstore indexes: overview](https://learn.microsoft.com/sql/relational-databases/indexes/columnstore-indexes-overview?view=sql-server-ver16)
- [CREATE INDEX](https://learn.microsoft.com/sql/t-sql/statements/create-index-transact-sql?view=sql-server-ver16)

## Related materials

- [Partitioning](../10-partitioning/overview.en.md)
