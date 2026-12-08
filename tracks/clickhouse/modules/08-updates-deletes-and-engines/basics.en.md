---
title: "Changing data and MergeTree engines: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Changing data and MergeTree engines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [MergeTree: parts and merges](../03-mergetree-and-primary-key/basics.en.md) · **Time:** ~1 h

## Mutations

`ALTER TABLE … UPDATE` and `ALTER TABLE … DELETE` are called **mutations**. The server rewrites the affected parts into new ones. By default the command returns at once while the work runs in the background (`mutations_sync = 0`).

```sql
CREATE TABLE tickets (id UInt32, state String) ENGINE = MergeTree ORDER BY id;
INSERT INTO tickets VALUES (1, 'new'), (2, 'new'), (3, 'new');

SELECT name FROM system.parts
WHERE database = currentDatabase() AND table = 'tickets' AND active;

ALTER TABLE tickets UPDATE state = 'done' WHERE id = 2 SETTINGS mutations_sync = 2;
ALTER TABLE tickets DELETE WHERE id = 3 SETTINGS mutations_sync = 2;

SELECT * FROM tickets ORDER BY id;

SELECT name FROM system.parts
WHERE database = currentDatabase() AND table = 'tickets' AND active;
```

```text
┌─name──────┐
│ all_1_1_0 │
└───────────┘
┌─id─┬─state─┐
│  1 │ new   │
│  2 │ done  │
└────┴───────┘
┌─name────────┐
│ all_1_1_0_3 │
└─────────────┘
```

The part name has changed: a new part with the mutation number at the end appeared. Columns of the sorting or partitioning key cannot be changed.

## Lightweight DELETE

`DELETE FROM … WHERE` marks rows in a hidden column. Queries stop seeing them at once, and they disappear physically in later merges.

```sql
CREATE TABLE events (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO events SELECT number FROM numbers(100000);

DELETE FROM events WHERE id < 10;

SELECT count() AS visible FROM events;
SELECT sum(rows) AS stored FROM system.parts
WHERE database = currentDatabase() AND table = 'events' AND active;
```

```text
┌─visible─┐
│   99990 │
└─────────┘
┌─stored─┐
│ 100000 │
└────────┘
```

## New versions instead of changes

`ReplacingMergeTree(version)` keeps, of rows with the same `ORDER BY`, the one with the greatest version when merging. An update is an ordinary insert.

```sql
CREATE TABLE profiles (id UInt32, city String, updated UInt32)
ENGINE = ReplacingMergeTree(updated) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1);
INSERT INTO profiles VALUES (1, 'Rome', 2);

SELECT * FROM profiles ORDER BY updated;
SELECT * FROM profiles FINAL;
```

```text
┌─id─┬─city─┬─updated─┐
│  1 │ Oslo │       1 │
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
┌─id─┬─city─┬─updated─┐
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
```

Without `FINAL` both versions are visible until a background merge combines them. `FINAL` combines them during the query. The same result can be obtained by aggregation:

```sql
SELECT id, argMax(city, updated) AS city
FROM profiles
GROUP BY id;
```

```text
┌─id─┬─city─┐
│  1 │ Rome │
└────┴──────┘
```

## Dropping a whole period

If data leaves in whole months, partition by month: `DROP PARTITION` removes whole parts without rewriting anything.

```sql
CREATE TABLE metrics (day Date, v UInt32)
ENGINE = MergeTree PARTITION BY toYYYYMM(day) ORDER BY day;
INSERT INTO metrics VALUES ('2026-10-15', 1), ('2026-11-15', 2);

ALTER TABLE metrics DROP PARTITION 202610;
SELECT * FROM metrics;
```

```text
┌────────day─┬─v─┐
│ 2026-11-15 │ 2 │
└────────────┴───┘
```

## Beginner mistakes

- Assuming `ALTER TABLE UPDATE` is applied as soon as the command returns.
- Reading `ReplacingMergeTree` without `FINAL` and getting duplicates in a report.
- Taking `ORDER BY` for a unique primary key.
- Removing old data with a mutation instead of `DROP PARTITION` or TTL.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Loading data](../05-inserting-data/basics.en.md): repeated inserts and deduplication

## Sources

- [ClickHouse: Mutations](https://clickhouse.com/docs/sql-reference/statements/alter#mutations)
- [ClickHouse: Lightweight DELETE](https://clickhouse.com/docs/sql-reference/statements/delete)
- [ClickHouse: ReplacingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replacingmergetree)
