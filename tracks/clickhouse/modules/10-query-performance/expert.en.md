---
title: "Query performance: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Query performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A MergeTree read filters data in steps: parts by the minimum and maximum of the partitioning key, then granules by the sparse primary index, then blocks by skipping indexes. The remaining granules are read by threads, the `PREWHERE` columns first, then the rest.

A query runs as a pipeline of processors that handle column blocks in a vectorized way. `EXPLAIN PIPELINE` shows the stages and the degree of parallelism.

```sql
CREATE TABLE p (k UInt8) ENGINE = MergeTree ORDER BY tuple();
INSERT INTO p SELECT number % 10 FROM numbers(100000);

SELECT * FROM (EXPLAIN PIPELINE SELECT k, count() FROM p GROUP BY k SETTINGS max_threads = 2)
FORMAT TSVRaw;
```

```text
(Expression)
ExpressionTransform
  (Aggregating)
  AggregatingTransform
    (Expression)
    ExpressionTransform
      (ReadFromMergeTree)
      MergeTreeSelect(pool: ReadPoolInOrder, algorithm: InOrder) 0 → 1
```

Aggregation builds a hash table of states in every thread and then merges them. With external aggregation the intermediate states are written to disk and merged bucket by bucket.

A skipping index works only when the value correlates with the physical order. If the sought value occurs in every block, the index drops zero granules yet is still read and checked.

## Reference

### Tools

| Tool | What it shows |
|---|---|
| `EXPLAIN` | the plan steps |
| `EXPLAIN indexes = 1` | filtering by partitions and indexes |
| `EXPLAIN projections = 1` | projection choice |
| `EXPLAIN ESTIMATE` | parts, rows, marks to read |
| `EXPLAIN PIPELINE` | the pipeline and threads |
| `EXPLAIN SYNTAX` | the query after rewriting |
| `system.query_log` | facts about executed queries |
| `system.processes` | what is running now |
| `KILL QUERY WHERE query_id = …` | abort a query |
| `clickhouse-benchmark` | repeated runs with percentiles |

### Settings

| Setting | Default | Meaning |
|---|---|---|
| `max_threads` | `auto` (number of cores) | threads per query |
| `max_memory_usage` | 0 | query memory limit |
| `max_bytes_ratio_before_external_group_by` | 0.5 | aggregation spill threshold |
| `max_bytes_ratio_before_external_sort` | 0.5 | sort spill threshold |
| `max_execution_time` | 0 | time limit, s |
| `max_rows_to_read` | 0 | read limit |
| `optimize_move_to_prewhere` | 1 | moving into `PREWHERE` |
| `optimize_read_in_order` | 1 | read in key order |
| `use_skip_indexes` | 1 | use skipping indexes |
| `use_query_condition_cache` | 1 | condition cache |
| `use_query_cache` | 0 | result cache |
| `force_primary_key` | 0 | error if the key is not used |
| `force_data_skipping_indices` | empty | error if the named index is not used |

### Full-text index

The `text` index is inverted: "word → row numbers". To count a single word 26.8 may not read the column at all:

```sql
CREATE TABLE messages (id UInt64, msg String,
    INDEX msg_text msg TYPE text(tokenizer = splitByNonAlpha))
ENGINE = MergeTree ORDER BY id;
INSERT INTO messages
SELECT number, concat('user ', toString(number % 1000), ' logged in') FROM numbers(100000);

SELECT count() AS found FROM messages WHERE hasToken(msg, '777');

SELECT * FROM (EXPLAIN SELECT count() FROM messages WHERE hasToken(msg, '777'))
FORMAT TSVRaw;
```

```text
┌─found─┐
│   100 │
└───────┘
Output: count()

Aggregating
│  Keys:
│  Aggregates: count()
│  Skip merging: 0
└──ReadFromTextIndexCount (Trivial count from text index (msg_text, token = '777'))
```

## Gotchas

### A function over a key column

```sql
CREATE TABLE f (id UInt64) ENGINE = MergeTree ORDER BY id;
INSERT INTO f SELECT number FROM numbers(1000000);

SELECT sum(rows) AS plain FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM f WHERE id = 500000);
SELECT sum(rows) AS wrapped
FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM f WHERE cityHash64(id) = cityHash64(500000));
```

```text
┌─plain─┐
│  8192 │
└───────┘
┌─wrapped─┐
│ 1000000 │
└─────────┘
```

Through an arbitrary function the index cannot "see" the column. It understands some monotonic functions (such as `toDate` over a time in the key), but check with `EXPLAIN`.

### A skipping index that skips nothing

```sql
CREATE TABLE s (id UInt64, bucket UInt8, INDEX bucket_set bucket TYPE set(100) GRANULARITY 1)
ENGINE = MergeTree ORDER BY id;
INSERT INTO s SELECT number, number % 10 FROM numbers(1000000);

SELECT sum(rows) AS rows_to_read
FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM s WHERE bucket = 3);
```

```text
┌─rows_to_read─┐
│      1000000 │
└──────────────┘
```

Each of the ten values is present in every granule, so there is nothing to drop.

### The result cache and non-deterministic functions

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
try:
    client.query("SELECT count() FROM numbers(1) WHERE now() > 0", settings={"use_query_cache": 1})
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
QUERY_CACHE_USED_WITH_NONDETERMINISTIC_FUNCTIONS
```

A query with `now()` raises an error by default instead of being cached silently. Pass the time boundary as a constant.

### A substring does not use a word index

```sql
SELECT count() AS substring FROM messages WHERE msg LIKE '%ser 7%';
SELECT count() AS token FROM messages WHERE hasToken(msg, 'ser');
```

```text
┌─substring─┐
│     11100 │
└───────────┘
┌─token─┐
│     0 │
└───────┘
```

Word search and substring search are different queries with different results. `hasToken` finds whole words only.

## Trade-offs and alternatives

- Skipping indexes cost almost no space, but their benefit depends on the data and is not guaranteed.
- More threads speed up one query and take resources from the others.
- Spilling to disk saves a query at the cost of speed.
- Pre-aggregation wins the most but answers only questions known in advance.

## Interview questions

**1. Where do you start with a slow query?**

<details><summary>Answer</summary>

With `system.query_log` (rows, bytes, memory) and `EXPLAIN indexes = 1`: find out what is read and why.

</details>

**2. How does a skipping index differ from a B-tree?**

<details><summary>Answer</summary>

It does not point at rows; it lets blocks of granules be excluded.

</details>

**3. When is a Bloom filter wrong?**

<details><summary>Answer</summary>

It gives false positives: a block is read in vain. There are no false negatives, so the query result is correct.

</details>

**4. What does `PREWHERE` do?**

<details><summary>Answer</summary>

It reads the condition columns and filters first, then reads the other columns only for the needed granules.

</details>

**5. A query exceeded memory in `GROUP BY`. Options?**

<details><summary>Answer</summary>

Reduce the number of groups or columns, enable spilling, pre-aggregate, group by a sorting key prefix (`optimize_aggregation_in_order`).

</details>

**6. Why is the first run slower than the second?**

<details><summary>Answer</summary>

Data is read from disk; then it sits in the OS page cache. Mark and condition caches matter too.

</details>

**7. When does `optimize_read_in_order` help?**

<details><summary>Answer</summary>

When `ORDER BY` matches a key prefix and there is a `LIMIT`: no need to sort everything.

</details>

**8. How do you find the queries loading the server most?**

<details><summary>Answer</summary>

Group `query_log` by `normalized_query_hash` and sort by total bytes, time or memory.

</details>

**9. How do you stop a user from taking the server down?**

<details><summary>Answer</summary>

A profile with memory, time and read limits; quotas; separate users for dashboards and ad hoc queries.

</details>

**10. What do you check after adding an index?**

<details><summary>Answer</summary>

Whether it is materialized, used in `EXPLAIN` and how many granules it drops on real data.

</details>

## Cheat sheet

| I want | How |
|---|---|
| What a query read | `system.query_log` |
| What it will read | `EXPLAIN ESTIMATE` |
| Which indexes helped | `EXPLAIN indexes = 1` |
| A rare value outside the key | `ADD INDEX … TYPE bloom_filter` + `MATERIALIZE` |
| Word search | `INDEX … TYPE text(tokenizer = splitByNonAlpha)` |
| Out of memory | `max_bytes_before_external_group_by` |
| Abort | `KILL QUERY WHERE query_id = …` |

## Related materials

- [Columnar storage and CPU caches](../../../computer-architecture/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
- [ClickHouse: Data skipping indexes](https://clickhouse.com/docs/optimize/skipping-indexes)
- [ClickHouse: Text indexes](https://clickhouse.com/docs/engines/table-engines/mergetree-family/textindexes)
- [ClickHouse: system.query_log](https://clickhouse.com/docs/operations/system-tables/query_log)
- [ClickHouse: Query cache](https://clickhouse.com/docs/operations/query-cache)
