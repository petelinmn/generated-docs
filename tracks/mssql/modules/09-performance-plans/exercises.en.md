---
title: "Exercises: performance"
lang: en
track: mssql
kind: module
doc: exercises
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: performance

🌐 [Русский](exercises.ru.md) · **English**

> The test bed from [basics](basics.en.md).

## 1. 🟢 Measure

**Task:** compare reads for `grp = 1` and `grp = 55000`.

<details><summary>Hint</summary>

`STATISTICS IO`.

</details>

<details><summary>Solution</summary>

```sql
SET STATISTICS IO ON;
SELECT MAX(pad) FROM t WHERE grp = 1;
SELECT MAX(pad) FROM t WHERE grp = 55000;
SET STATISTICS IO OFF;
```

</details>

## 2. 🟡 One plan for all

**Task:** make the query need no lookup.

<details><summary>Hint</summary>

`INCLUDE`.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX ix_grp ON t (grp) INCLUDE (pad) WITH (DROP_EXISTING = ON);
SET STATISTICS IO ON;
SELECT MAX(pad) FROM t WHERE grp = 1;
SELECT MAX(pad) FROM t WHERE grp = 55000;
SET STATISTICS IO OFF;
```

The index becomes large: it stores `pad`.

</details>

## 3. 🟡 The state of statistics

<details><summary>Hint</summary>

`sys.dm_db_stats_properties`.

</details>

<details><summary>Solution</summary>

```sql
UPDATE t SET grp = grp WHERE id <= 1000;
SELECT s.name, p.modification_counter
FROM sys.stats s CROSS APPLY sys.dm_db_stats_properties(s.object_id, s.stats_id) p
WHERE s.object_id = OBJECT_ID('t');
```

</details>
