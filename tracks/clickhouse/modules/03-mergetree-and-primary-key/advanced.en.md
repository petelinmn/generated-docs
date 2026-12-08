---
title: "MergeTree and the primary key: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# MergeTree and the primary key: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Column order in the key

Two tables with the same data and different key order: 4 sites and 50,000 users.

```sql
CREATE TABLE by_site (site String, user_id UInt32, v UInt32)
ENGINE = MergeTree ORDER BY (site, user_id);

CREATE TABLE by_user (site String, user_id UInt32, v UInt32)
ENGINE = MergeTree ORDER BY (user_id, site);

INSERT INTO by_site
SELECT ['shop', 'blog', 'docs', 'news'][number % 4 + 1], intDiv(number, 4) % 50000, 1
FROM numbers(1000000);
INSERT INTO by_user SELECT * FROM by_site;

OPTIMIZE TABLE by_site FINAL;
OPTIMIZE TABLE by_user FINAL;

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_site WHERE site = 'shop');
SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_user WHERE site = 'shop');
```

```text
┌─table───┬─parts─┬───rows─┬─marks─┐
│ by_site │     1 │ 254528 │    32 │
└─────────┴───────┴────────┴───────┘
┌─table───┬─parts─┬────rows─┬─marks─┐
│ by_user │     1 │ 1000000 │   123 │
└─────────┴───────┴─────────┴───────┘
```

Filtering by `site`: with `(site, user_id)` about a quarter is read, with `(user_id, site)` everything. Now a filter by user:

```sql
SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_site WHERE user_id = 7);
SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_user WHERE user_id = 7);
```

```text
┌─table───┬─parts─┬──rows─┬─marks─┐
│ by_site │     1 │ 32768 │     4 │
└─────────┴───────┴───────┴───────┘
┌─table───┬─parts─┬─rows─┬─marks─┐
│ by_user │     1 │ 8192 │     1 │
└─────────┴───────┴──────┴───────┘
```

The `(site, user_id)` key helps here too although `user_id` is not a prefix: the first column has only 4 values, and within each range the second one can be searched. The reverse order gives nothing of the kind for `site`. Hence the rule: put columns with fewer distinct values first, among those you actually filter by.

## PRIMARY KEY and ORDER BY

`PRIMARY KEY` may be a prefix of `ORDER BY`: a smaller in-memory index with a finer sort. This matters mainly for engines that combine rows with equal sorting keys.

```sql
CREATE TABLE totals (site String, day Date, page String, hits UInt64)
ENGINE = SummingMergeTree
PRIMARY KEY (site, day)
ORDER BY (site, day, page);
```

## Partitions

`PARTITION BY` splits a table into independent sets of parts: merges never cross partition borders. The main benefit is dropping or moving a whole period quickly. A query filtering on the partition key skips the irrelevant parts.

```sql
CREATE TABLE sales (day Date, amount UInt32)
ENGINE = MergeTree
PARTITION BY toYYYYMM(day)
ORDER BY day;

INSERT INTO sales VALUES ('2026-10-05', 10), ('2026-11-05', 20);
INSERT INTO sales VALUES ('2026-11-06', 30);
OPTIMIZE TABLE sales FINAL;

SELECT partition, count() AS parts, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND table = 'sales' AND active
GROUP BY partition
ORDER BY partition;

ALTER TABLE sales DROP PARTITION 202610;

SELECT count() AS rows, sum(amount) AS amount FROM sales;
```

```text
┌─partition─┬─parts─┬─rows─┐
│ 202610    │     1 │    1 │
│ 202611    │     1 │    2 │
└───────────┴───────┴──────┘
┌─rows─┬─amount─┐
│    2 │     50 │
└──────┴────────┘
```

`DROP PARTITION` removes whole parts, incomparably cheaper than deleting rows.

## Too many parts

Parts appear faster than they merge when inserts are small or there are too many partitions. The thresholds count active parts of one partition:

```sql
SELECT name, value
FROM system.merge_tree_settings
WHERE name IN ('parts_to_delay_insert', 'parts_to_throw_insert')
ORDER BY name;
```

```text
┌─name──────────────────┬─value─┐
│ parts_to_delay_insert │ 1000  │
│ parts_to_throw_insert │ 3000  │
└───────────────────────┴───────┘
```

Past the first threshold inserts are artificially slowed, past the second they are rejected with `TOO_MANY_PARTS`. Fix the cause: bigger batches, coarser partitioning.

## Best practices

- Write down the frequent queries before choosing the key.
- Two to four filter columns in the key, from low to high cardinality.
- Partition by month or not at all.
- Check `EXPLAIN indexes = 1` on data of realistic volume.
- Watch the number of active parts.

## Common mistakes

- Copying the primary key from a transactional database: `ORDER BY id`.
- Partitioning by a value with thousands of variants.
- Trying to "change the key" of an existing table with one command.
- Curing a slow query with a regular `OPTIMIZE FINAL`.

## Comparison with other tracks

| | ClickHouse | PostgreSQL |
|---|---|---|
| Primary index | sparse, per granule | B-tree, per row |
| Uniqueness | not guaranteed | guaranteed |
| Row order on disk | by the sorting key | arbitrary |
| Update | new parts, mutations | a new row version |

## Related materials

- Next: [expert theory](expert.en.md)
- [Partitioning in PostgreSQL](../../../postgresql/modules/10-partitioning/overview.en.md)

## Sources

- [ClickHouse: Choosing a primary key](https://clickhouse.com/docs/best-practices/choosing-a-primary-key)
- [ClickHouse: Sparse primary indexes](https://clickhouse.com/docs/guides/best-practices/sparse-primary-indexes)
- [ClickHouse: Custom partitioning key](https://clickhouse.com/docs/engines/table-engines/mergetree-family/custom-partitioning-key)
- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
