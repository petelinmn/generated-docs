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
updated: 2026-12-08
---

# Query performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the primary key and granules](../03-mergetree-and-primary-key/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [The primary key](../03-mergetree-and-primary-key/basics.en.md)

## Sources

- [ClickHouse: system.query_log](https://clickhouse.com/docs/operations/system-tables/query_log)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
- [ClickHouse: Query optimization guide](https://clickhouse.com/docs/optimize/query-optimization)
