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
updated: 2026-12-08
---

# Partitions, TTL and storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [MergeTree: parts and merges](../03-mergetree-and-primary-key/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Updates and deletes](../08-updates-deletes-and-engines/basics.en.md)

## Sources

- [ClickHouse: Table partitions](https://clickhouse.com/docs/partitions)
- [ClickHouse: Manipulating partitions and parts](https://clickhouse.com/docs/sql-reference/statements/alter/partition)
- [ClickHouse: Managing data with TTL](https://clickhouse.com/docs/guides/developer/ttl)
