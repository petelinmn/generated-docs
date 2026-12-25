---
title: "Partitions, TTL and storage: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# Partitions, TTL and storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [MergeTree: parts and merges](../03-mergetree-and-primary-key/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 08](../08-updates-deletes-and-engines/basics.en.md) old data was removed with `DROP PARTITION`. The module explains how to define partitions and the lifetime of data. By the end of the module the reader can:

- choose the `PARTITION BY` expression and understand what partitions are for;
- run `DETACH`, `ATTACH`, `DROP` for a partition;
- set TTL for rows and columns.

## The model: a partition is a unit of data management

A **partition** is a group of parts with one value of the `PARTITION BY` expression (usually a month). Parts of different partitions are not merged and operations on a partition (`DROP`, `DETACH`) work with whole files so they are fast. The analogy is folders by month in an archive: to remove a month take out the folder without sifting documents. Partitions are a tool for **managing** data and not for speeding queries up: fast lookup is provided by `ORDER BY`. **TTL** (time to live) is a rule by which data is deleted or cleared after a period; it works on merges.

```mermaid
flowchart LR
  I["insert"] --> P1["partition 202610"]
  I --> P2["partition 202611"]
  I --> P3["partition 202612"]
  P1 -->|"DROP PARTITION 202610"| X["removed whole"]
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

## What a partition is

`PARTITION BY` sets an expression. Rows with different values always go into different parts, and those parts are never merged together.

```sql
CREATE TABLE logs (ts DateTime('UTC'), level LowCardinality(String), msg String)
ENGINE = MergeTree
PARTITION BY toYYYYMM(ts)
ORDER BY (level, ts);

INSERT INTO logs VALUES
    ('2026-10-05 10:00:00', 'info', 'a'), ('2026-11-05 10:00:00', 'error', 'b'),
    ('2026-12-05 10:00:00', 'info', 'c');

SELECT partition, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active
GROUP BY partition
ORDER BY partition;
```

```text
┌─partition─┬─rows─┐
│ 202610    │    1 │
│ 202611    │    1 │
│ 202612    │    1 │
└───────────┴──────┘
```

Partitions need no creation in advance: they appear on insert. Without `PARTITION BY` the whole table is one partition.

## Drop, detach, attach

Partition operations work with whole files and are therefore fast.

```sql
ALTER TABLE logs DETACH PARTITION 202610;
SELECT count() AS visible FROM logs;
SELECT partition_id, name FROM system.detached_parts
WHERE database = currentDatabase() AND table = 'logs';

ALTER TABLE logs ATTACH PARTITION 202610;
SELECT count() AS visible FROM logs;

ALTER TABLE logs DROP PARTITION 202610;
SELECT count() AS visible FROM logs;
```

```text
┌─visible─┐
│       2 │
└─────────┘
┌─partition_id─┬─name─────────┐
│ 202610       │ 202610_1_1_0 │
└──────────────┴──────────────┘
┌─visible─┐
│       3 │
└─────────┘
┌─visible─┐
│       2 │
└─────────┘
```

`DETACH` removes data from the table but keeps it on disk in the `detached` folder; `DROP` deletes it.

## TTL: data ages by itself

**TTL (time to live)** is a rule for when a row expires. The expression must produce a date or a time.

```sql
CREATE TABLE sessions (started DateTime('UTC'), user_id UInt32)
ENGINE = MergeTree ORDER BY started
TTL started + INTERVAL 30 DAY;

INSERT INTO sessions VALUES ('2020-01-01 00:00:00', 1);
INSERT INTO sessions VALUES ('2100-01-01 00:00:00', 2);

OPTIMIZE TABLE sessions FINAL;
SELECT user_id FROM sessions;
```

```text
┌─user_id─┐
│       2 │
└─────────┘
```

Expired rows are removed **during a merge**. Here the merge is forced to show the result at once; normally it happens by itself, but later.

## Beginner mistakes

- Partitioning by day and hour "to make it faster".
- Partitioning by `user_id`: thousands of tiny parts.
- Expecting TTL to delete a row on time and not filtering by time in the query.
- Confusing `DETACH` with `DROP`.

## A scenario: monthly partitions and the error of over-partitioning

The table `logs` of a million rows is partitioned by months. `EXPLAIN ESTIMATE` shows how many parts a query reads with and without a time condition. Then the table with `PARTITION BY user_id` rejects an insert and a column TTL clears an expired IP address.

```sql
CREATE TABLE logs (ts DateTime, level LowCardinality(String), n UInt32)
ENGINE = MergeTree PARTITION BY toYYYYMM(ts) ORDER BY (level, ts);

INSERT INTO logs SELECT toDateTime('2026-10-01 00:00:00') + number * 7, ['info', 'warn', 'error'][1 + number % 3], number FROM numbers(1000000);

SELECT partition, sum(rows) AS rows, count() AS parts, formatReadableSize(sum(bytes_on_disk)) AS size
FROM system.parts
WHERE database = 'learn09' AND table = 'logs' AND active
GROUP BY partition
ORDER BY partition;

SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE ts >= '2026-11-10' AND ts < '2026-11-20');

SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE level = 'error');

CREATE TABLE per_user (user_id UInt32, v UInt8) ENGINE = MergeTree PARTITION BY user_id ORDER BY v;

INSERT INTO per_user SELECT number % 1000, 1 FROM numbers(100000);

SELECT value AS limit_partitions_per_insert FROM system.settings WHERE name = 'max_partitions_per_insert_block';

CREATE TABLE sessions (started DateTime, user_id UInt32, ip String TTL started + INTERVAL 30 DAY)
ENGINE = MergeTree ORDER BY started;

INSERT INTO sessions VALUES ('2020-01-01 00:00:00', 1, '10.0.0.1'), (now(), 2, '10.0.0.2');

OPTIMIZE TABLE sessions FINAL;

SELECT user_id, ip FROM sessions ORDER BY user_id;
```

```text
CREATE TABLE logs (ts DateTime, level LowCardinality(String), n UInt32)
ENGINE = MergeTree PARTITION BY toYYYYMM(ts) ORDER BY (level, ts);

INSERT INTO logs SELECT toDateTime('2026-10-01 00:00:00') + number * 7, ['info', 'warn', 'error'][1 + number % 3], number FROM numbers(1000000);

SELECT partition, sum(rows) AS rows, count() AS parts, formatReadableSize(sum(bytes_on_disk)) AS size
FROM system.parts
WHERE database = 'learn09' AND table = 'logs' AND active
GROUP BY partition
ORDER BY partition;
   ┌─partition─┬───rows─┬─parts─┬─size─────┐
1. │ 202610    │ 382629 │     1 │ 2.94 MiB │
2. │ 202611    │ 370286 │     1 │ 2.85 MiB │
3. │ 202612    │ 247085 │     1 │ 1.90 MiB │
   └───────────┴────────┴───────┴──────────┘

SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE ts >= '2026-11-10' AND ts < '2026-11-20');
   ┌─parts─┬──rows─┐
1. │     1 │ 65536 │
   └───────┴───────┘

SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE level = 'error');
   ┌─parts─┬──rows─┐
1. │     3 │ 24576 │
   └───────┴───────┘

CREATE TABLE per_user (user_id UInt32, v UInt8) ENGINE = MergeTree PARTITION BY user_id ORDER BY v;

INSERT INTO per_user SELECT number % 1000, 1 FROM numbers(100000);
Code: 252. DB::Exception: Too many partitions for single INSERT block (more than 100). The limit is controlled by 'max_partitions_per_insert_block' setting. Large number of partitions is a common misconception. It will lead to severe negative performance impact, including slow server startup, slow INSERT queries and slow SELECT queries. Recommended total number of partitions for a table is under 1000..10000. Please note, that partitioning is not intended to speed up SELECT queries (ORDER BY key is sufficient to make range queries fast). Partitions are intended for data manipulation (DROP PARTITION, etc).. (TOO_MANY_PARTS)

SELECT value AS limit_partitions_per_insert FROM system.settings WHERE name = 'max_partitions_per_insert_block';
   ┌─limit_partitions_per_insert─┐
1. │ 100                         │
   └─────────────────────────────┘

CREATE TABLE sessions (started DateTime, user_id UInt32, ip String TTL started + INTERVAL 30 DAY)
ENGINE = MergeTree ORDER BY started;

INSERT INTO sessions VALUES ('2020-01-01 00:00:00', 1, '10.0.0.1'), (now(), 2, '10.0.0.2');

OPTIMIZE TABLE sessions FINAL;

SELECT user_id, ip FROM sessions ORDER BY user_id;
   ┌─user_id─┬─ip───────┐
1. │       1 │          │
2. │       2 │ 10.0.0.2 │
   └─────────┴──────────┘
```

### Walkthrough

- A million rows split into three partitions (`202610`, `202611`, `202612`) with one part each: parts of different partitions are never merged.
- The query for the range 10–20 November reads one part and 65,536 rows: the other partitions are dropped by the condition. The query by `level = 'error'` is not bound to a partition so it reads three parts but few rows thanks to the primary key `(level, ts)`.
- Partitioning by `user_id` gave 1000 partitions in one block while the limit `max_partitions_per_insert_block` is 100: the insert was rejected with `TOO_MANY_PARTS` and the server message reminds that partitions are for data management (`DROP PARTITION`) and not for speeding queries up.
- The column TTL `ip … TTL started + INTERVAL 30 DAY` after a merge (`OPTIMIZE … FINAL`) cleared `ip` of the row of 2020 (the default is an empty string) and the row remained: a column TTL does not delete the row.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| deleting data by whole months | `PARTITION BY toYYYYMM(ts)` and `DROP PARTITION` | `DELETE` by date |
| a retention period | row TTL | a periodic delete script |
| clear personal fields but keep the row | column TTL | deleting the whole row |
| speed up selects by date | a primary key with the date in `ORDER BY` | hundreds of partitions |
| many tenants | `ORDER BY tenant_id` | `PARTITION BY tenant_id` with thousands of values |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) partitioning first of all speeds queries up by pruning and eases maintenance; in ClickHouse it serves data management and the key gives speed. In [MongoDB](../../../mongodb/overview.en.md) the lifetime is set by a TTL index that deletes documents with a background process; in ClickHouse TTL is applied on merges and is therefore not instant.

## Try it yourself

1. What happens with `PARTITION BY user_id` and an insert of data with 1000 different `user_id`s?
2. Does TTL delete rows at the moment the period expires?
3. How does `DETACH PARTITION` differ from `DROP PARTITION`?

<details>
<summary>Answers</summary>

1. The insert is rejected: more than 100 partitions in a block (`TOO_MANY_PARTS`, scenario).
2. No: data is removed on a merge; to check, a merge can be started with `OPTIMIZE … FINAL` (section “TTL”).
3. `DETACH` removes data from the table but keeps it on disk and `ATTACH` brings it back; `DROP` deletes it (section “Drop, detach, attach”).

</details>

## Summary

- A partition is a group of parts with one value of the expression; parts of different partitions are not merged.
- Partitions serve data management, the speed comes from `ORDER BY`.
- A month is a typical partition size; hundreds or thousands of partitions are harmful.
- `DROP PARTITION` removes a period without rewriting, `DETACH` keeps data on disk.
- TTL works on merges and can clear a column or delete rows.

**Next:** how to check and speed up the queries themselves is in [module 10](../10-query-performance/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Updates and deletes](../08-updates-deletes-and-engines/basics.en.md)

## Sources

- [ClickHouse: Table partitions](https://clickhouse.com/docs/partitions)
- [ClickHouse: Manipulating partitions and parts](https://clickhouse.com/docs/sql-reference/statements/alter/partition)
- [ClickHouse: Managing data with TTL](https://clickhouse.com/docs/guides/developer/ttl)
