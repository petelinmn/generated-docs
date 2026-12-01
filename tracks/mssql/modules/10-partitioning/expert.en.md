---
title: "Partitioning: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Partitioning: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A partition is a separate storage unit (HoBT) of a table or index; `sys.partitions` has a row for each. The optimizer skips unneeded partitions (partition elimination) when there is a suitable condition on the partitioning key.

## Reference

| Object or technique | Purpose |
|---|---|
| `sys.partition_functions`, `sys.partition_range_values` | functions and boundaries |
| `$PARTITION.f(value)` | partition number for a value |
| `TRUNCATE ... WITH (PARTITIONS (...))` | empty partitions |
| `ALTER INDEX ... REBUILD PARTITION = n` | maintain one partition |
| `LOCK_ESCALATION = AUTO` | escalate to the partition |
| different filegroups | different disks, piecemeal restore |

## Gotchas

- A non-aligned unique index can be created (`ON [PRIMARY]`), but then `SWITCH` does not work (error 7733).
- A query without a condition on the partitioning key visits all partitions.
- A function is shared by all tables on its schemes: `SPLIT` affects them all.
- Partitioning does not replace indexes.

```sql
CREATE UNIQUE INDEX ux_id ON events (id);                  -- error 1908
CREATE UNIQUE INDEX ux_id2 ON events (id) ON [PRIMARY];    -- non-aligned: allowed
ALTER TABLE events SWITCH PARTITION 2 TO archive;          -- error 7733
```

## Trade-offs

| | Partitioning | Separate tables | Filtered index |
|---|---|---|---|
| for the application | one table | must pick a table | one table |
| removing a period | `SWITCH`/`TRUNCATE` | `DROP` | ordinary `DELETE` |
| global uniqueness | restricted | hard | ordinary |

## Interview questions

**1. What is needed for partitioning?**

<details><summary>Answer</summary>

A function, a scheme and a table on the scheme.

</details>

**2. How many partitions do three boundaries give?**

<details><summary>Answer</summary>

Four.

</details>

**3. `LEFT` versus `RIGHT`?**

<details><summary>Answer</summary>

Which partition the boundary value belongs to.

</details>

**4. Why does the primary key contain the date?**

<details><summary>Answer</summary>

A unique aligned index must include the partitioning key.

</details>

**5. What does `SWITCH` do?**

<details><summary>Answer</summary>

Moves a partition by changing metadata.

</details>

**6. Trick: does partitioning speed any query?**

<details><summary>Answer</summary>

No.

</details>

**7. What is partition elimination?**

<details><summary>Answer</summary>

Reading only the needed partitions.

</details>

**8. Why can `SPLIT` be slow?**

<details><summary>Answer</summary>

It moves rows of a non-empty partition.

</details>

**9. What prevents `SWITCH`?**

<details><summary>Answer</summary>

A non-aligned index, incompatible structure, a non-empty target.

</details>

**10. How do you remove old data quickly?**

<details><summary>Answer</summary>

`TRUNCATE` the partition, or `SWITCH` and `DROP`.

</details>

## Cheat sheet

- For dates use `RANGE RIGHT`.
- Empty partitions at the ends.
- Align indexes.

## Sources

- [Partitioned tables and indexes](https://learn.microsoft.com/sql/relational-databases/partitions/partitioned-tables-and-indexes?view=sql-server-ver16)
- [$PARTITION](https://learn.microsoft.com/sql/t-sql/functions/partition-transact-sql?view=sql-server-ver16)
- [TRUNCATE TABLE](https://learn.microsoft.com/sql/t-sql/statements/truncate-table-transact-sql?view=sql-server-ver16)

## Related materials

- [Operations](../14-operations/overview.en.md)
