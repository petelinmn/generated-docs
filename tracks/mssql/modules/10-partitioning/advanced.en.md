---
title: "Partitioning: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Partitioning: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Unique indexes

The key of a unique **aligned** index must contain the partitioning column. So `PRIMARY KEY (id)` cannot be created on such a scheme (error 1908), only `(day, id)`.

## SWITCH: moving a partition instantly

Only metadata changes. The target must have a compatible structure and indexes, live in the same filegroup and be empty.

```sql
CREATE TABLE archive (id int NOT NULL, day date NOT NULL, v int,
    CONSTRAINT pk_arch PRIMARY KEY (day, id));
ALTER TABLE events SWITCH PARTITION 2 TO archive;
SELECT (SELECT COUNT(*) FROM archive), (SELECT COUNT(*) FROM events);   -- 2, 3
```

## SPLIT, MERGE and TRUNCATE

```sql
ALTER PARTITION SCHEME ps_month NEXT USED [PRIMARY];
ALTER PARTITION FUNCTION pf_month() SPLIT RANGE ('2026-04-01');   -- adds a boundary
ALTER PARTITION FUNCTION pf_month() MERGE RANGE ('2026-01-01');   -- removes a boundary
TRUNCATE TABLE events WITH (PARTITIONS (1));
```

`SPLIT` and `MERGE` over non-empty partitions move data and may take long. Keep empty partitions at the ends.

## Sliding window

1. Add the boundary of a future period (`SPLIT` an empty partition).
2. Switch the oldest partition into an archive table (`SWITCH`).
3. Remove the extra boundary (`MERGE` the empty one).

## Sources

- [ALTER TABLE SWITCH](https://learn.microsoft.com/sql/t-sql/statements/alter-table-transact-sql?view=sql-server-ver16)
- [ALTER PARTITION FUNCTION](https://learn.microsoft.com/sql/t-sql/statements/alter-partition-function-transact-sql?view=sql-server-ver16)

## Related materials

- [Backups](../12-backups-and-recovery/overview.en.md)
