---
title: "Query performance: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Query performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## PREWHERE

`PREWHERE` is a condition checked before the other columns are read. The optimizer moves suitable `WHERE` conditions there itself (`optimize_move_to_prewhere = 1`). The effect shows when few rows match and the other columns are heavy:

```sql
CREATE TABLE docs (id UInt64, flag UInt8, body String) ENGINE = MergeTree ORDER BY id;
INSERT INTO docs SELECT number, number = 150000, repeat('x', 500) FROM numbers(200000);

SELECT sum(cityHash64(body)) FROM docs WHERE flag = 1 FORMAT Null
SETTINGS use_query_condition_cache = 0, log_comment = 'prewhere';

SELECT sum(cityHash64(body)) FROM docs WHERE flag = 1 FORMAT Null
SETTINGS use_query_condition_cache = 0, optimize_move_to_prewhere = 0,
         log_comment = 'where';

SYSTEM FLUSH LOGS;

SELECT log_comment, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase()
  AND log_comment IN ('prewhere', 'where')
ORDER BY event_time_microseconds DESC
LIMIT 2;
```

```text
┌─log_comment─┬─read_rows─┬─read──────┐
│ where       │    200000 │ 96.13 MiB │
│ prewhere    │    200000 │ 1.22 MiB  │
└─────────────┴───────────┴───────────┘
```

The number of rows read is the same while the bytes differ by dozens of times: `body` was read only where `flag = 1`.

## Data skipping indexes

A **data skipping index** keeps a short description of the values of every block of `GRANULARITY` granules: minimum and maximum, a set or a Bloom filter. If the description guarantees the value is absent, the block is not read.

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

ALTER TABLE logs ADD INDEX status_set status TYPE set(100) GRANULARITY 4;
ALTER TABLE logs ADD INDEX request_bf request_id TYPE bloom_filter(0.01) GRANULARITY 1;
ALTER TABLE logs MATERIALIZE INDEX status_set SETTINGS mutations_sync = 2;
ALTER TABLE logs MATERIALIZE INDEX request_bf SETTINGS mutations_sync = 2;

SELECT * FROM (
    EXPLAIN indexes = 1 SELECT sum(request_id) FROM logs WHERE status = 500
) FORMAT TSVRaw;

SELECT count() AS errors FROM logs WHERE status = 500;
```

```text
Output: sum(request_id)

Aggregating
│  Keys:
│  Aggregates: sum(request_id)
│  Skip merging: 0
└──ReadFromMergeTree (learn.logs)
      Read type: Default
      Parts: 1 | Granules: 16
      Output: request_id
      Prewhere filter
      Prewhere filter column:  status = 500
      Indexes:
        PrimaryKey
          Condition: true
          Parts: 1/1
          Granules: 123/123
        Skip
          Name: status_set
          Description: set GRANULARITY 4
          Condition: (status in [500, 500])
          Parts: 1/1
          Granules: 16/123
        Ranges: 4
┌─errors─┐
│    101 │
└────────┘
```

A new index applies to new parts; `MATERIALIZE INDEX` builds it for existing ones.

| Type | Stores | For conditions |
|---|---|---|
| `minmax` | minimum and maximum | ranges on a column correlated with the order |
| `set(N)` | up to N distinct values | equality, few values per block |
| `bloom_filter(p)` | a Bloom filter | `=`, `IN`, `has` over many values |
| `tokenbf_v1`, `ngrambf_v1` | a Bloom filter of tokens or n-grams | string search (the older way) |
| `text(tokenizer = …)` | an inverted index | full-text search |

## Query memory

Memory goes mostly into `GROUP BY` with many keys, sorting and the right side of a `JOIN`. When the limit is exceeded the query is aborted; aggregation and sorting can be made to spill to disk. By default in 26.8 this happens when the query approaches half of the available memory (`max_bytes_ratio_before_external_group_by = 0.5`).

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
query = ("SELECT count() FROM "
         "(SELECT number, count() FROM numbers(10000000) GROUP BY number)")
base = {"max_memory_usage": 200_000_000, "max_threads": 2,
        "max_bytes_ratio_before_external_group_by": 0}

for spill_after in [0, 50_000_000]:
    settings = {**base, "max_bytes_before_external_group_by": spill_after}
    try:
        print(spill_after, client.query(query, settings=settings).result_rows[0][0])
    except Exception as error:
        print(spill_after, re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
0 MEMORY_LIMIT_EXCEEDED
50000000 10000000
```

## Query limits

Set limits in the profile of users who write queries by hand: `max_execution_time`, `max_rows_to_read`, `max_bytes_to_read`, `max_memory_usage`. By default they are unlimited.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
try:
    client.query("SELECT count() FROM numbers(10000000)", settings={"max_rows_to_read": 1000})
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
TOO_MANY_ROWS
```

## Caches

Besides the OS page cache there is the **query condition cache** (`use_query_condition_cache = 1`): the server remembers in which granules a condition matched nothing. And the **query cache** of results: it is off and enabled per query; a result may be stale for up to `query_cache_ttl` (60 seconds).

```sql
SYSTEM DROP QUERY CACHE;

SELECT sum(number) FROM numbers(1000000) FORMAT Null
SETTINGS use_query_cache = 1, log_comment = 'cache';
SELECT sum(number) FROM numbers(1000000) FORMAT Null
SETTINGS use_query_cache = 1, log_comment = 'cache';
SYSTEM FLUSH LOGS;

SELECT query_cache_usage, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase() AND log_comment = 'cache'
ORDER BY event_time_microseconds DESC
LIMIT 2;
```

```text
┌─query_cache_usage─┬─read_rows─┐
│ Read              │         1 │
│ Write             │   1000000 │
└───────────────────┴───────────┘
```

The bottom row is the first run (writing into the cache), the top one the second, which did not read the source rows. Keep the result cache off while benchmarking.

## Best practices

- First `query_log` and `EXPLAIN`, then changes; compare by `read_rows`, `read_bytes`, memory and several runs.
- Dashboard filters should hit a prefix of the sorting key.
- Check every skipping index: does it drop granules on real data.
- Repeated heavy aggregates go into materialized views or projections.
- Set limits for interactive users.

## Common mistakes

- A `set` index on a column with evenly shuffled values: it drops nothing.
- Raising `max_threads` and memory instead of reading less.
- Writing `FINAL` and `SELECT *` in a hot query.
- Comparing variants with the result cache on.

## Comparison with other tracks

| Technique | Speeds up | Cost |
|---|---|---|
| Sorting key | filters on a prefix | chosen once |
| Projection | a second order or an aggregate | space and inserts |
| Materialized view | a fixed report | a separate table |
| Skipping index | rare values outside the key | little space; not always helpful |
| Result cache | identical queries | staleness |

## Related materials

- Next: [expert theory](expert.en.md)
- [Projections](../06-materialized-views-and-projections/advanced.en.md), [join algorithms](../07-joins-and-dictionaries/advanced.en.md)

## Sources

- [ClickHouse: Query optimization guide](https://clickhouse.com/docs/optimize/query-optimization)
- [ClickHouse: PREWHERE](https://clickhouse.com/docs/sql-reference/statements/select/prewhere)
- [ClickHouse: Data skipping indexes](https://clickhouse.com/docs/optimize/skipping-indexes)
- [ClickHouse: GROUP BY in external memory](https://clickhouse.com/docs/sql-reference/statements/select/group-by)
- [ClickHouse: Query cache](https://clickhouse.com/docs/operations/query-cache)
