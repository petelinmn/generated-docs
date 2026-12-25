---
title: "Query performance: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# Query performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the primary key and granules](../03-mergetree-and-primary-key/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 03](../03-mergetree-and-primary-key/basics.en.md) the index cut off granules by the key and [module 09](../09-partitioning-ttl-and-storage/basics.en.md) showed that partitions do not speed queries up. Now it is explained how to measure a query and speed it up. By the end of the module the reader can:

- read `system.query_log` and find heavy queries;
- check index use through `EXPLAIN`;
- speed up a query by choosing columns, the form of the condition and a skipping index.

## The model: the cost of a query is the granules read

The time of a ClickHouse query is determined mostly by **how much data had to be read**: granules (8192 rows each) and columns. The analogy is looking up a word in an encyclopaedia: fast if you know which volume to open, slow if you page through all of them. Diagnostics rest on measuring: `system.query_log` stores read rows and bytes and peak memory for every query and `EXPLAIN` shows how many granules each index will cut off. A **skipping index** (data skipping index) stores a brief summary of a group of granules (for example a Bloom filter) to skip those where the sought value is absent.

```mermaid
flowchart LR
  Q["query"] --> K["primary key: cuts granules"]
  K --> S["skipping index: cuts more granules"]
  S --> R["read only the needed columns of the remaining granules"]
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

## What the query did

Every query is recorded in `system.query_log`: duration, rows and bytes read, peak memory. The log is written in batches; `SYSTEM FLUSH LOGS` flushes it at once. The `log_comment` setting helps to find your query.

```sql
CREATE TABLE logs
(
    ts         DateTime('UTC'),
    service    LowCardinality(String),
    status     UInt16,
    request_id UInt64
)
ENGINE = MergeTree ORDER BY (service, ts);

INSERT INTO logs
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number,
       ['api', 'web', 'job', 'db'][number % 4 + 1],
       if(number BETWEEN 500000 AND 500100, 500, 200),
       cityHash64(number)
FROM numbers(1000000);

SELECT sum(status) FROM logs WHERE service = 'api' FORMAT Null
SETTINGS log_comment = 'by-service';

SYSTEM FLUSH LOGS;

SELECT read_rows, result_rows, memory_usage > 0 AS used_memory
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase()
  AND log_comment = 'by-service'
ORDER BY event_time_microseconds DESC
LIMIT 1;
```

```text
┌─read_rows─┬─result_rows─┬─used_memory─┐
│    253952 │           1 │           1 │
└───────────┴─────────────┴─────────────┘
```

The heaviest queries of the last hour are found like this (the result depends on the server, so it is not shown):

```text
SELECT normalized_query_hash, any(query) AS example, count() AS runs,
       sum(read_bytes) AS bytes, max(memory_usage) AS peak
FROM system.query_log
WHERE type = 'QueryFinish' AND event_time > now() - INTERVAL 1 HOUR
GROUP BY normalized_query_hash
ORDER BY bytes DESC
LIMIT 10;
```

## What the query is going to read

`EXPLAIN ESTIMATE` shows how many parts, rows and marks will be read; `EXPLAIN indexes = 1` shows what each index filtered out.

```sql
SELECT * FROM (
    EXPLAIN indexes = 1 SELECT sum(status) FROM logs WHERE service = 'api'
) FORMAT TSVRaw;
```

```text
Output: sum(status)

Aggregating
│  Keys:
│  Aggregates: sum(status)
│  Skip merging: 0
└──ReadFromMergeTree (learn.logs)
      Read type: Default
      Parts: 1 | Granules: 31
      Output: status
      Prewhere filter
      Prewhere filter column:  service = 'api'
      Indexes:
        PrimaryKey
          Keys:
            service
          Condition: (service in ['api', 'api'])
          Parts: 1/1
          Granules: 31/123
          Search Algorithm: binary search
        Ranges: 1
```

The line `Granules: 31/123` means 31 granules of 123 are read. If a filter shows `123/123` everywhere, the key does not help it.

## Read fewer columns

Columns are stored apart, so `SELECT *` reads far more than a report needs. List the columns, keep numbers as numbers, dates as dates and repeating strings as `LowCardinality`.

```sql
SELECT sum(status) FROM logs FORMAT Null SETTINGS log_comment = 'one';
SELECT * FROM logs FORMAT Null SETTINGS log_comment = 'all';
SYSTEM FLUSH LOGS;

SELECT log_comment, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase()
  AND log_comment IN ('one', 'all')
ORDER BY event_time_microseconds DESC
LIMIT 2;
```

```text
┌─log_comment─┬─read──────┐
│ all         │ 14.31 MiB │
│ one         │ 1.91 MiB  │
└─────────────┴───────────┘
```

## Beginner mistakes

- Measuring a single run: the first reads from disk, later ones from the OS cache.
- Looking only at time, not at the volume read.
- Filtering on a column wrapped in a function and being surprised by a full read.
- Using `SELECT *` in dashboards.

## A scenario: from a full read to one granule

The table `logs` of a million rows with the key `ts`. Four queries are compared by the number of rows read from `system.query_log`: a range on the key, a condition with a function over the key, a lookup by a column outside the key and the same lookup after adding a `bloom_filter` skipping index.

```sql
CREATE TABLE logs (ts DateTime, service LowCardinality(String), request_id UInt64, ms UInt32)
ENGINE = MergeTree ORDER BY ts;

INSERT INTO logs SELECT toDateTime('2026-12-01 00:00:00') + number, ['api', 'web', 'job', 'db'][number % 4 + 1], cityHash64(number), number % 500 FROM numbers(1000000);

SELECT count() FROM logs WHERE ts >= '2026-12-02 00:00:00' AND ts < '2026-12-02 01:00:00' SETTINGS log_comment = 'range';

SELECT count() FROM logs WHERE toUInt32(ts) % 86400 < 3600 SETTINGS log_comment = 'wrapped';

SELECT count() FROM logs WHERE request_id = cityHash64(777777) SETTINGS log_comment = 'id_no_index';

ALTER TABLE logs ADD INDEX idx_request request_id TYPE bloom_filter(0.01) GRANULARITY 1;

ALTER TABLE logs MATERIALIZE INDEX idx_request SETTINGS mutations_sync = 2;

SELECT count() FROM logs WHERE request_id = cityHash64(777777) SETTINGS log_comment = 'id_with_index';

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn10' AND log_comment IN ('range', 'wrapped', 'id_no_index', 'id_with_index')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
```

```text
CREATE TABLE logs (ts DateTime, service LowCardinality(String), request_id UInt64, ms UInt32)
ENGINE = MergeTree ORDER BY ts;

INSERT INTO logs SELECT toDateTime('2026-12-01 00:00:00') + number, ['api', 'web', 'job', 'db'][number % 4 + 1], cityHash64(number), number % 500 FROM numbers(1000000);

SELECT count() FROM logs WHERE ts >= '2026-12-02 00:00:00' AND ts < '2026-12-02 01:00:00' SETTINGS log_comment = 'range';
   ┌─count()─┐
1. │    3600 │
   └─────────┘

SELECT count() FROM logs WHERE toUInt32(ts) % 86400 < 3600 SETTINGS log_comment = 'wrapped';
   ┌─count()─┐
1. │   43200 │
   └─────────┘

SELECT count() FROM logs WHERE request_id = cityHash64(777777) SETTINGS log_comment = 'id_no_index';
   ┌─count()─┐
1. │       1 │
   └─────────┘

ALTER TABLE logs ADD INDEX idx_request request_id TYPE bloom_filter(0.01) GRANULARITY 1;

ALTER TABLE logs MATERIALIZE INDEX idx_request SETTINGS mutations_sync = 2;

SELECT count() FROM logs WHERE request_id = cityHash64(777777) SETTINGS log_comment = 'id_with_index';
   ┌─count()─┐
1. │       1 │
   └─────────┘

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn10' AND log_comment IN ('range', 'wrapped', 'id_no_index', 'id_with_index')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
   ┌─query─────────┬─read_rows─┬─read───────┐
1. │ wrapped       │   1000000 │ 3.81 MiB   │
2. │ id_no_index   │   1000000 │ 7.63 MiB   │
3. │ id_with_index │     16384 │ 128.00 KiB │
4. │ range         │      8192 │ 32.00 KiB  │
   └───────────────┴───────────┴────────────┘
```

### Walkthrough

- The query for a range of `ts` reads 8192 rows, one granule of 123: the condition matches the start of the key and the index cuts off the rest.
- The condition `toUInt32(ts) % 86400 < 3600` cannot use the key: the server does not know which ranges of `ts` match it and reads all 1,000,000 rows (3.81 MiB). A function over a key column breaks index use if it is not monotonic.
- A lookup by `request_id` outside the key reads the whole million rows (7.63 MiB) and returns one row.
- After `ADD INDEX … TYPE bloom_filter` and `MATERIALIZE INDEX` the same query reads 16,384 rows (two granules of 123): the Bloom filter dropped the others by granule. A skipping index does not point at a row, it only excludes granules where the value is certainly absent.

## When to use what

| Task | Solution | Does not suit, better |
|---|---|---|
| a query for a time range | a key with `ts` | a function over `ts` that does not keep order |
| lookup by an identifier outside the key | a `bloom_filter` skipping index | a full read |
| a frequent query in another order | a projection (module 06) | many skipping indexes |
| a report over several columns | list the columns | `SELECT *` |
| finding a slow query | `system.query_log` by `normalized_query_hash` | guessing by the time of one run |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) the planner builds a plan from statistics and `EXPLAIN ANALYZE` runs the query; in ClickHouse `EXPLAIN` shows the read estimate without running and the actual read is taken from `system.query_log`. A skipping index differs from a PostgreSQL B-tree: it does not find a row but only cuts off granules. Reading plans is covered for SQL in the [PostgreSQL track](../../../postgresql/overview.en.md).

## Try it yourself

1. Why does the condition `toUInt32(ts) % 86400 < 3600` read the whole million rows?
2. What does a `bloom_filter` index store?
3. Which field of `system.query_log` helps tell an index read from a full read?

<details>
<summary>Answers</summary>

1. A function over the key is non-monotonic: the server cannot map the condition to key ranges (scenario).
2. A summary of a group of granules: the value is either certainly absent or possibly present; the index excludes granules (scenario).
3. `read_rows` (and `read_bytes`): 16,384 against 1,000,000 in the scenario.

</details>

## Summary

- Query speed is set by the volume of granules and columns read.
- `system.query_log` and `log_comment` allow any query to be measured.
- `EXPLAIN ESTIMATE` and `EXPLAIN indexes = 1` show the read without running the query.
- A condition must use the start of the key with no non-monotonic functions.
- A skipping index and a projection help to search outside the key.

**Next:** how data is spread over several servers is in [module 11](../11-replication-and-sharding/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [The primary key](../03-mergetree-and-primary-key/basics.en.md)

## Sources

- [ClickHouse: system.query_log](https://clickhouse.com/docs/operations/system-tables/query_log)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
- [ClickHouse: Query optimization guide](https://clickhouse.com/docs/optimize/query-optimization)
