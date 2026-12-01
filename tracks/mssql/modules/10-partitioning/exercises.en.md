---
title: "Exercises: partitioning"
lang: en
track: mssql
kind: module
doc: exercises
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: partitioning

🌐 [Русский](exercises.ru.md) · **English**

> The `events` table from [basics](basics.en.md).

## 1. 🟢 Where a row lives

**Task:** print the partition number of every row.

<details><summary>Hint</summary>

`$PARTITION`.

</details>

<details><summary>Solution</summary>

```sql
SELECT day, $PARTITION.pf_month(day) AS part FROM events ORDER BY day;
```

</details>

## 2. 🟡 A new month

**Task:** add a boundary for April 2026.

<details><summary>Hint</summary>

`NEXT USED` first.

</details>

<details><summary>Solution</summary>

```sql
ALTER PARTITION SCHEME ps_month NEXT USED [PRIMARY];
ALTER PARTITION FUNCTION pf_month() SPLIT RANGE ('2026-04-01');
SELECT COUNT(*) FROM sys.partitions WHERE object_id = OBJECT_ID('events') AND index_id = 1;
```

</details>

## 3. 🟡 Remove the old

**Task:** move December 2025 into an archive table.

<details><summary>Hint</summary>

Structure and key must match.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE old_events (id int NOT NULL, day date NOT NULL, v int,
    CONSTRAINT pk_old PRIMARY KEY (day, id));
ALTER TABLE events SWITCH PARTITION 1 TO old_events;
SELECT COUNT(*) FROM old_events;
```

</details>
