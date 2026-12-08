---
title: "MergeTree and the primary key: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# MergeTree and the primary key: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A part is a directory on disk. In the `Wide` format every column has its own data and mark files; in the `Compact` one all columns sit together, which is how small parts are stored (below `min_bytes_for_wide_part`, 10 MiB by default). A mark says where a granule starts in the compressed file. The primary index is kept in memory, marks are loaded and cached.

Granularity is adaptive: a granule ends after `index_granularity` rows (8192) or after `index_granularity_bytes` (10 MiB), whichever comes first.

A filter on a key prefix uses binary search; a filter on a later column uses an exclusion search that is the more effective, the fewer distinct values the preceding columns have. [Sorted parts and merging](../../../algorithms/modules/05-sorting/expert.en.md) make the structure a relative of LSM trees.

## Reference

### Parts of a table definition

| Clause | Purpose | Can it be changed |
|---|---|---|
| `ORDER BY` | sorting and (by default) the index | only by appending columns added in the same `ALTER` |
| `PRIMARY KEY` | a prefix of the sorting key used as the index | no |
| `PARTITION BY` | independent sets of parts | no |
| `SAMPLE BY` | sampled reads with `SAMPLE` | limited |
| `TTL` | deletion and movement by time | yes |
| `SETTINGS` | storage settings | most |

### Default settings

| Setting | Value |
|---|---|
| `index_granularity` | 8192 |
| `index_granularity_bytes` | 10,485,760 |
| `min_bytes_for_wide_part` | 10,485,760 |
| `parts_to_delay_insert` | 1000 |
| `parts_to_throw_insert` | 3000 |
| `max_bytes_to_merge_at_max_space_in_pool` | 150 GiB |

### Engine family

| Engine | What a merge does with equal sorting keys |
|---|---|
| `MergeTree` | nothing |
| `ReplacingMergeTree` | keeps one version |
| `SummingMergeTree` | sums numeric columns |
| `AggregatingMergeTree` | combines aggregate states |
| `CollapsingMergeTree`, `VersionedCollapsingMergeTree` | cancels "undo and row" pairs |
| `Replicated…` | the same with replication |

## Gotchas

### Combining by key happens some time or other

```sql
CREATE TABLE balance (account UInt32, amount Int64)
ENGINE = SummingMergeTree ORDER BY account;
SYSTEM STOP MERGES balance;

INSERT INTO balance VALUES (1, 100);
INSERT INTO balance VALUES (1, -30);

SELECT account, amount FROM balance ORDER BY amount;
SELECT account, sum(amount) AS amount FROM balance GROUP BY account;
```

```text
┌─account─┬─amount─┐
│       1 │    -30 │
│       1 │    100 │
└─────────┴────────┘
┌─account─┬─amount─┐
│       1 │     70 │
└─────────┴────────┘
```

Until the parts are merged there are two rows. A merge is not guaranteed by any moment, so queries must always aggregate (`sum … GROUP BY`) or use `FINAL`.

### Too many partitions in one insert

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_partitions (id UInt32) "
               "ENGINE = MergeTree PARTITION BY id ORDER BY id")
try:
    client.command("INSERT INTO demo_partitions SELECT number FROM numbers(101)")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
TOO_MANY_PARTS
```

The `max_partitions_per_insert_block` setting (100 by default) protects against a bad partition key. The error code is the same, `TOO_MANY_PARTS`. Raising the setting is almost always the wrong answer.

### The key cannot be rewritten

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_alter (a UInt8, b UInt8) "
               "ENGINE = MergeTree ORDER BY (a, b)")
try:
    client.command("ALTER TABLE demo_alter MODIFY ORDER BY (b, a)")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
BAD_ARGUMENTS
```

To change the order, create a new table, move the data with `INSERT … SELECT` and swap the names with `EXCHANGE TABLES`. For a second access order there are projections.

### The key helps beyond its prefix

The claim "the index works only on the first column" is wrong: in the experiment of the [advanced theory](advanced.en.md) a filter on the second column read 4 granules of 123. With a high-cardinality first column, however, the gain for the second almost disappears.

## Trade-offs and alternatives

- A smaller granule means more precise lookups but a larger index and more marks.
- Partitions simplify dropping old data but increase the number of parts.
- A long key helps more queries and improves compression but slows inserts and takes memory.
- For a second way of searching choose between a projection, a data skipping index and a copy of the table fed by a materialized view.

## Interview questions

**1. Why is the index called sparse?**

<details><summary>Answer</summary>

It stores the key not of every row but of the start of every granule, so it fits in memory even for billions of rows.

</details>

**2. What is a granule?**

<details><summary>Answer</summary>

The smallest block of rows that is read: 8192 rows or 10 MiB by default.

</details>

**3. What does the part name `202611_2_5_1` mean?**

<details><summary>Answer</summary>

Partition 202611, insert blocks 2 to 5, merge level 1.

</details>

**4. How do you choose the column order in the key?**

<details><summary>Answer</summary>

Take the columns of frequent filters and put those with fewer distinct values first.

</details>

**5. How does `PRIMARY KEY` differ from `ORDER BY`?**

<details><summary>Answer</summary>

`ORDER BY` sets the sorting, `PRIMARY KEY` what goes into the index; it must be a prefix of the sorting key and equals it by default.

</details>

**6. What are partitions for?**

<details><summary>Answer</summary>

For data management: dropping, moving, TTL by whole parts. Query speedup is a side effect.

</details>

**7. What does `TOO_MANY_PARTS` indicate?**

<details><summary>Answer</summary>

Inserts are rejected because merges cannot keep up; enlarge batches and rethink partitioning.

</details>

**8. When are rows merged in `ReplacingMergeTree`?**

<details><summary>Answer</summary>

At an unspecified moment of a background merge and only within one partition. `FINAL` or aggregation gives a guaranteed result.

</details>

**9. Can `ORDER BY` be changed?**

<details><summary>Answer</summary>

Only by appending columns added in the same `ALTER`. Otherwise a new table and a data move.

</details>

**10. What does `EXPLAIN ESTIMATE` show?**

<details><summary>Answer</summary>

How many parts, rows and marks will be read from the tables, without running the query.

</details>

## Cheat sheet

| I want | How |
|---|---|
| What a query will read | `EXPLAIN ESTIMATE …` |
| Which indexes applied | `EXPLAIN indexes = 1 …` |
| Active parts | `system.parts WHERE active` |
| Drop a month | `ALTER TABLE t DROP PARTITION 202610` |
| Change the key | new table, `INSERT … SELECT`, `EXCHANGE TABLES` |

## Related materials

- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/expert.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: Sparse primary indexes](https://clickhouse.com/docs/guides/best-practices/sparse-primary-indexes)
- [ClickHouse: Custom partitioning key](https://clickhouse.com/docs/engines/table-engines/mergetree-family/custom-partitioning-key)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
