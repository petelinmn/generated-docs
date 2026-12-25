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
updated: 2026-12-24
---

# Changing data and MergeTree engines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [MergeTree: parts and merges](../03-mergetree-and-primary-key/basics.en.md) · **Time:** ~1 h

## What this module is about

The parts from [module 03](../03-mergetree-and-primary-key/basics.en.md) are immutable so changing a row in ClickHouse works differently than in [PostgreSQL](../../../postgresql/overview.en.md). By the end of the module the reader can:

- understand what a mutation (`ALTER … UPDATE/DELETE`) does and what it costs;
- use the lightweight delete `DELETE FROM`;
- keep row versions in `ReplacingMergeTree` and remove whole periods with `DROP PARTITION`.

## The model: a change is rewriting a part

A part on disk is immutable so “changing a row” means writing a **new part** with a correction. A **mutation** is a background operation that rewrites the affected parts. The analogy is a printed book: a typo in a printed sheet cannot be fixed, the sheet has to be printed again. There are three ways to avoid costly mutations: a **lightweight delete** (hide rows with a mask and remove them later on a merge), **versioned rows** (insert a new row with a greater version instead of a change and the merge removes the surplus) and **dropping a partition** (remove a period as a whole rewriting nothing).

```mermaid
flowchart LR
  U["UPDATE one row"] --> M["mutation rewrites the whole part"]
  D["DELETE FROM"] --> X["mask: row hidden now, removed on merge"]
  I["INSERT new version"] --> R["ReplacingMergeTree keeps the newest on merge"]
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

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

## A scenario: the price of a change and versioned rows

The table `big` has a million rows in one part. `ALTER … UPDATE` changes one row, `DELETE FROM` removes a thousand and the part log `system.part_log` shows what the server did. Then `ReplacingMergeTree` with a version and a deletion flag gets by without changes in place.

```sql
CREATE TABLE big (id UInt32, state LowCardinality(String), payload String) ENGINE = MergeTree ORDER BY id;

INSERT INTO big SELECT number, 'new', repeat('x', 50) FROM numbers(1000000);

OPTIMIZE TABLE big FINAL;

ALTER TABLE big UPDATE state = 'done' WHERE id = 123456 SETTINGS mutations_sync = 2;

DELETE FROM big WHERE id < 1000;

SYSTEM FLUSH LOGS;

SELECT event_type, part_name, rows AS part_rows, read_rows FROM system.part_log
WHERE database = 'learn08' AND table = 'big' AND event_type IN ('NewPart', 'MutatePart')
ORDER BY event_time_microseconds;

SELECT count() AS visible, countIf(state = 'done') AS done FROM big;

SELECT mutation_id, command, is_done, parts_to_do FROM system.mutations WHERE database = 'learn08' AND table = 'big' ORDER BY mutation_id;

CREATE TABLE profiles (id UInt32, city String, version UInt32, is_deleted UInt8)
ENGINE = ReplacingMergeTree(version, is_deleted) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1, 0), (2, 'Riga', 1, 0), (3, 'Bern', 1, 0);

INSERT INTO profiles VALUES (1, 'Rome', 2, 0), (3, 'Bern', 2, 1);

SELECT * FROM profiles ORDER BY id, version;

SELECT * FROM profiles FINAL ORDER BY id;

SELECT id, argMax(city, version) AS city FROM profiles GROUP BY id HAVING argMax(is_deleted, version) = 0 ORDER BY id;
```

```text
CREATE TABLE big (id UInt32, state LowCardinality(String), payload String) ENGINE = MergeTree ORDER BY id;

INSERT INTO big SELECT number, 'new', repeat('x', 50) FROM numbers(1000000);

OPTIMIZE TABLE big FINAL;

ALTER TABLE big UPDATE state = 'done' WHERE id = 123456 SETTINGS mutations_sync = 2;

DELETE FROM big WHERE id < 1000;

SYSTEM FLUSH LOGS;

SELECT event_type, part_name, rows AS part_rows, read_rows FROM system.part_log
WHERE database = 'learn08' AND table = 'big' AND event_type IN ('NewPart', 'MutatePart')
ORDER BY event_time_microseconds;
   ┌─event_type─┬─part_name───┬─part_rows─┬─read_rows─┐
1. │ NewPart    │ all_1_1_0   │   1000000 │         0 │
2. │ MutatePart │ all_1_1_1_2 │   1000000 │   1000000 │
3. │ MutatePart │ all_1_1_1_3 │   1000000 │   1000000 │
4. │ NewPart    │ all_1_1_0   │   1000000 │         0 │
5. │ MutatePart │ all_1_1_1_2 │   1000000 │   1000000 │
6. │ MutatePart │ all_1_1_1_3 │   1000000 │   1000000 │
   └────────────┴─────────────┴───────────┴───────────┘

SELECT count() AS visible, countIf(state = 'done') AS done FROM big;
   ┌─visible─┬─done─┐
1. │  999000 │    1 │
   └─────────┴──────┘

SELECT mutation_id, command, is_done, parts_to_do FROM system.mutations WHERE database = 'learn08' AND table = 'big' ORDER BY mutation_id;
   ┌─mutation_id────┬─command───────────────────────────────────┬─is_done─┬─parts_to_do─┐
1. │ mutation_2.txt │ (UPDATE state = 'done' WHERE id = 123456) │       1 │           0 │
2. │ mutation_3.txt │ (UPDATE _row_exists = 0 WHERE id < 1000)  │       1 │           0 │
   └────────────────┴───────────────────────────────────────────┴─────────┴─────────────┘

CREATE TABLE profiles (id UInt32, city String, version UInt32, is_deleted UInt8)
ENGINE = ReplacingMergeTree(version, is_deleted) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1, 0), (2, 'Riga', 1, 0), (3, 'Bern', 1, 0);

INSERT INTO profiles VALUES (1, 'Rome', 2, 0), (3, 'Bern', 2, 1);

SELECT * FROM profiles ORDER BY id, version;
   ┌─id─┬─city─┬─version─┬─is_deleted─┐
1. │  1 │ Oslo │       1 │          0 │
2. │  1 │ Rome │       2 │          0 │
3. │  2 │ Riga │       1 │          0 │
4. │  3 │ Bern │       1 │          0 │
5. │  3 │ Bern │       2 │          1 │
   └────┴──────┴─────────┴────────────┘

SELECT * FROM profiles FINAL ORDER BY id;
   ┌─id─┬─city─┬─version─┬─is_deleted─┐
1. │  1 │ Rome │       2 │          0 │
2. │  2 │ Riga │       1 │          0 │
   └────┴──────┴─────────┴────────────┘

SELECT id, argMax(city, version) AS city FROM profiles GROUP BY id HAVING argMax(is_deleted, version) = 0 ORDER BY id;
   ┌─id─┬─city─┐
1. │  1 │ Rome │
2. │  2 │ Riga │
   └────┴──────┘
```

### Walkthrough

- A million rows are written as one part `all_1_1_0`. Changing one row produced the part `all_1_1_1_2`: the server read and rewrote all 1,000,000 rows (`read_rows` = 1000000). A mutation costs in proportion to the size of the part and not to the number of changed rows.
- The lightweight delete `DELETE FROM … WHERE id < 1000` is recorded in `system.mutations` as `UPDATE _row_exists = 0`: rows are hidden by a hidden column, a query already shows 999,000 rows and they go physically on merges.
- `ReplacingMergeTree(version, is_deleted)`: two `INSERT` statements left five rows in the table. `FINAL` folded them to two: version 2 won over version 1 for `id` 1 and the row `id` 3 with `is_deleted = 1` disappeared completely.
- The same result is given by the aggregation `argMax(city, version)` with the filter `HAVING argMax(is_deleted, version) = 0` without `FINAL`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a rare data correction | `ALTER … UPDATE` | frequent updates: they rewrite parts |
| deleting a small share of rows | `DELETE FROM … WHERE` | `ALTER … DELETE` on a big table |
| the “current state” of a record that changes often | `ReplacingMergeTree` with a version | a mutation for every change |
| removing an old period | `DROP PARTITION` or TTL | `DELETE` by date |
| exact transactional updates | [PostgreSQL](../../../postgresql/overview.en.md) | ClickHouse |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) `UPDATE` creates a row version cheaply (MVCC) and atomically; in ClickHouse a change in place costs a part rewrite. The model “insert a new version” is closer to an event log and to log-based systems ([Kafka](../../../kafka/overview.en.md)); `FINAL` and `argMax` are needed to read the current state before a merge.

## Try it yourself

1. Why does `ALTER … UPDATE` of one row read a million rows?
2. What does `FINAL` do in a query to `ReplacingMergeTree`?
3. What is the fastest way to delete data of the previous month?

<details>
<summary>Answers</summary>

1. A part is immutable: the server rewrites the whole part that contains the row (scenario).
2. It folds versions with one key during the query without waiting for a merge (scenario).
3. `DROP PARTITION` when partitioned by months: parts are removed whole with no rewrite (section “Dropping a whole period”).

</details>

## Summary

- Parts are immutable: changing a row rewrites a part.
- Mutations run in the background; `mutations_sync` makes the command wait.
- A lightweight delete hides rows at once and they go physically on merges.
- `ReplacingMergeTree` keeps versions; the current one is read with `FINAL` or `argMax`.
- A data period is removed with `DROP PARTITION` or TTL and not with a mutation.

**Next:** how to split a table into partitions, set a retention period and find out where data lies is in [module 09](../09-partitioning-ttl-and-storage/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Loading data](../05-inserting-data/basics.en.md): repeated inserts and deduplication

## Sources

- [ClickHouse: Mutations](https://clickhouse.com/docs/sql-reference/statements/alter#mutations)
- [ClickHouse: Lightweight DELETE](https://clickhouse.com/docs/sql-reference/statements/delete)
- [ClickHouse: ReplacingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replacingmergetree)
