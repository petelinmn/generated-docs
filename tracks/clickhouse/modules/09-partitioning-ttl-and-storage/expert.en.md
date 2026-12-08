---
title: "Partitions, TTL and storage: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Partitions, TTL and storage: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The partition ID is part of the part name: `202610_1_1_0` is the partition, the minimum and maximum block number and the merge level. Every part keeps the minimum and maximum of the partitioning key columns, and a query filtering on them skips whole parts.

```sql
CREATE TABLE m (d Date, v UInt32) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY v;
INSERT INTO m SELECT toDate('2026-01-01') + number % 90, number FROM numbers(90000);

SELECT * FROM (EXPLAIN indexes = 1 SELECT count(v) FROM m WHERE d = '2026-02-10')
FORMAT TSVRaw;
```

```text
Output: count(v)

Aggregating
│  Keys:
│  Aggregates: count(v)
│  Skip merging: 0
└──ReadFromMergeTree (learn.m)
      Read type: Default
      Parts: 1 | Granules: 3
      Output: v
      Prewhere filter
      Prewhere filter column:  d = '2026-02-10'
      Indexes:
        Min-Max
          Keys:
            d
          Condition: (d in [20494, 20494])
          Parts: 1/3
          Granules: 3/11
        Partition
          Keys:
            toYYYYMM(d)
          Condition: (toYYYYMM(d) in [202602, 202602])
          Parts: 1/1
          Granules: 3/3
        PrimaryKey
          Condition: true
          Parts: 1/1
          Granules: 3/3
        Ranges: 1
```

TTL deadlines are also precomputed for every part. Background merges pick parts with a passed deadline no more often than once per `merge_with_ttl_timeout` (4 hours by default) per partition, so that TTL does not take all resources.

Moving a part between disks is a copy followed by an atomic switch. When free space on the first volume falls below the `move_factor` share (0.1 by default), parts are moved to the next volume automatically.

## Reference

### Partition operations

| `ALTER TABLE t …` | Meaning |
|---|---|
| `DROP PARTITION p` | delete |
| `DETACH PARTITION p` | move to `detached` |
| `ATTACH PARTITION p` | bring back |
| `ATTACH PARTITION p FROM t2` | add a copy from another table |
| `REPLACE PARTITION p FROM t2` | replace with a copy |
| `MOVE PARTITION p TO TABLE t2` | move into a table |
| `MOVE PARTITION p TO DISK/VOLUME` | move to a disk or volume |
| `FREEZE PARTITION p WITH NAME 'x'` | a local snapshot with hard links |
| `FETCH PARTITION p FROM 'path'` | download from another replica |
| `DROP DETACHED PARTITION p` | delete detached data |

A partition is given by the value of the expression or by its `ID '…'`.

```sql
CREATE TABLE f (d Date) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
INSERT INTO f VALUES ('2026-10-01'), ('2026-11-01');

ALTER TABLE f FREEZE PARTITION 202610 WITH NAME 'learn' FORMAT Null;
ALTER TABLE f DROP PARTITION ID '202611';
SELECT * FROM f;
```

```text
┌──────────d─┐
│ 2026-10-01 │
└────────────┘
```

### TTL

| Form | Action |
|---|---|
| `col Type TTL expr` | column value → default |
| `TTL expr` / `TTL expr DELETE` | delete rows |
| `TTL expr DELETE WHERE …` | delete some rows |
| `TTL expr GROUP BY … SET …` | rollup |
| `TTL expr RECOMPRESS CODEC(…)` | recompress |
| `TTL expr TO DISK 'd'` / `TO VOLUME 'v'` | move |
| `ALTER TABLE … MODIFY TTL …` | change |
| `ALTER TABLE … REMOVE TTL` | remove |
| `ALTER TABLE … MATERIALIZE TTL` | apply to existing parts |

### Settings and system tables

| Setting | Default | Meaning |
|---|---|---|
| `merge_with_ttl_timeout` | 14400 | pause between TTL merges, s |
| `merge_with_recompression_ttl_timeout` | 14400 | the same for recompression |
| `ttl_only_drop_parts` | 0 | TTL does not rewrite parts, it drops fully expired ones |
| `materialize_ttl_after_modify` | 1 | apply a new TTL to old data |
| `max_partitions_per_insert_block` | 100 | partition limit of one insert |
| `max_table_size_to_drop`, `max_partition_size_to_drop` | 50 GB | protection against dropping big data |

System tables: `system.parts`, `system.detached_parts`, `system.disks`, `system.storage_policies`, `system.moves`, `system.part_log`, `system.dropped_tables`.

A table of an ordinary (`Atomic`) database dropped by mistake can be brought back for a while:

```sql
CREATE TABLE precious (x UInt8) ENGINE = MergeTree ORDER BY x;
INSERT INTO precious VALUES (42);
DROP TABLE precious;
UNDROP TABLE precious;
SELECT x FROM precious;
```

```text
┌──x─┐
│ 42 │
└────┘
```

## Gotchas

### Expired rows are still visible

```sql
CREATE TABLE lazy (ts DateTime('UTC')) ENGINE = MergeTree ORDER BY ts
TTL ts + INTERVAL 1 DAY;

SYSTEM STOP MERGES lazy;
INSERT INTO lazy VALUES ('2020-01-01 00:00:00'), ('2100-01-01 00:00:00');
SELECT count() AS visible, countIf(ts + INTERVAL 1 DAY > now()) AS alive FROM lazy;
```

```text
┌─visible─┬─alive─┐
│       2 │     1 │
└─────────┴───────┘
```

Merges are stopped here on purpose, but even without that time passes between the deadline and the removal. If expired data must not show up, add a condition to the query.

### `ttl_only_drop_parts` does not forbid removing rows

```sql
CREATE TABLE mixed (ts DateTime('UTC')) ENGINE = MergeTree ORDER BY ts
TTL ts + INTERVAL 1 DAY
SETTINGS ttl_only_drop_parts = 1;

INSERT INTO mixed VALUES ('2020-01-01 00:00:00'), ('2100-01-01 00:00:00');
SELECT sleep(1) FORMAT Null;
SELECT count() AS rows FROM mixed;

OPTIMIZE TABLE mixed FINAL;
SELECT count() AS rows FROM mixed;
```

```text
┌─rows─┐
│    2 │
└──────┘
┌─rows─┐
│    1 │
└──────┘
```

With this setting TTL by itself does not rewrite a part where not everything has expired: it waits and drops it whole. But any ordinary merge of such a part still filters the expired rows out. The setting controls resource use, not row lifetime, and works well with partitions by the same time as the TTL.

### A partition does not replace the sorting key

```sql
CREATE TABLE by_user (user_id UInt32, d Date)
ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
INSERT INTO by_user SELECT number % 1000, toDate('2026-01-01') + number % 90 FROM numbers(300000);

SELECT sum(rows) AS rows_to_read
FROM (EXPLAIN ESTIMATE SELECT count(d) FROM by_user WHERE user_id = 7);
```

```text
┌─rows_to_read─┐
│       300000 │
└──────────────┘
```

A `user_id` filter reads everything: the column is in neither the partition key nor the sorting key.

### A typo in a partition number raises no error

```sql
ALTER TABLE by_user DROP PARTITION 999999;
SELECT count() AS rows FROM by_user;
```

```text
┌───rows─┐
│ 300000 │
└────────┘
```

The command silently did nothing. In cleanup scripts check `system.parts` before and after.

## Trade-offs and alternatives

- Fine partitions give precise deletion but more parts, slower merges and queries.
- Rollup saves space and loses detail for good.
- Object storage is cheaper and decouples volume from servers but adds latency and a network dependency.
- `FREEZE` is a quick local snapshot, not a backup: it is on the same disks.

## Interview questions

**1. What is partitioning for?**

<details><summary>Answer</summary>

For managing data in large chunks: dropping, moving, replacing periods. Skipping parts in queries is a side benefit.

</details>

**2. Why are many partitions bad?**

<details><summary>Answer</summary>

Parts of different partitions never merge: their number, the metadata, query time and server startup grow.

</details>

**3. When is TTL executed?**

<details><summary>Answer</summary>

During background merges, not exactly on time; force it with `OPTIMIZE` or `MATERIALIZE TTL`.

</details>

**4. What does `ttl_only_drop_parts` do?**

<details><summary>Answer</summary>

TTL does not rewrite parts for individual rows: by deadline only fully expired parts are dropped. Ordinary merges still discard expired rows.

</details>

**5. How do you fix last month in a table of billions of rows?**

<details><summary>Answer</summary>

Build the corrected month in a side table and run `REPLACE PARTITION`.

</details>

**6. How does `DETACH` differ from `DROP`?**

<details><summary>Answer</summary>

The data stays in `detached` and can be attached back.

</details>

**7. What are a volume and a storage policy?**

<details><summary>Answer</summary>

A volume is a group of disks; a policy is an ordered list of volumes assigned to a table.

</details>

**8. How do you set up hot and cold storage?**

<details><summary>Answer</summary>

A two-volume policy and `TTL … TO VOLUME 'cold'`.

</details>

**9. Is `FREEZE` a backup?**

<details><summary>Answer</summary>

No: it is hard links on the same disks. A backup needs `BACKUP` or shipping to other storage.

</details>

**10. What happens on `MODIFY TTL` of a big table?**

<details><summary>Answer</summary>

By default the new TTL is applied to existing data by a mutation, which can be heavy.

</details>

## Cheat sheet

| I want | How |
|---|---|
| Delete a month | `DROP PARTITION 202610` |
| Take it away for a while | `DETACH` / `ATTACH` |
| Swap a period | `REPLACE PARTITION … FROM` |
| Keep 90 days | `TTL ts + INTERVAL 90 DAY` |
| Anonymize a column | a column TTL |
| Squeeze history | `RECOMPRESS CODEC(ZSTD(9))` |
| Cheap disk | `TTL … TO VOLUME 'cold'` |
| List partitions | `system.parts` with `active` |

## Related materials

- [Partitioning in PostgreSQL](../../../postgresql/modules/10-partitioning/expert.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: Manipulating partitions and parts](https://clickhouse.com/docs/sql-reference/statements/alter/partition)
- [ClickHouse: Managing data with TTL](https://clickhouse.com/docs/guides/developer/ttl)
- [ClickHouse: MergeTree, multiple volumes and TTL](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: External disks for storing data](https://clickhouse.com/docs/operations/storing-data)
- [ClickHouse: Table partitions](https://clickhouse.com/docs/partitions)
