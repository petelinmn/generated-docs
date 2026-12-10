---
title: "Log analytics: advanced"
lang: en
track: clickhouse
kind: recipe
doc: advanced
slug: log-analytics
part: 2
tags: [clickhouse, log-analytics, codecs, text-index, materialized-view, ttl, json]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Log analytics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md); [06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md); [09 · Partitioning, TTL and storage](../../modules/09-partitioning-ttl-and-storage/overview.en.md) · **Time:** ~1.5 h

A production solution: compression codecs, a full-text index, arbitrary context in `JSON`, a summary table for dashboards and different retention periods per level. The queries were run on ClickHouse 26.8 in a separate database.

## Production table

```sql
CREATE TABLE logs
(
    ts      DateTime64(3, 'UTC') CODEC(Delta, ZSTD(1)),
    service LowCardinality(String),
    level   LowCardinality(String),
    status  UInt16,
    ms      UInt32 CODEC(T64, ZSTD(1)),
    path    LowCardinality(String),
    message String CODEC(ZSTD(3)),
    context JSON(max_dynamic_paths = 64),
    INDEX message_text message TYPE text(tokenizer = splitByNonAlpha)
)
ENGINE = MergeTree
PARTITION BY toDate(ts)
ORDER BY (service, level, ts);
```

Differences from the [basic schema](basics.en.md#table):

- **Codecs.** `Delta` stores the difference between neighboring timestamps — nearly identical small numbers that `ZSTD` compresses several times better. `T64` packs integers into the minimum number of bits. Message text is compressed harder at `ZSTD(3)`.
- **`level` in the sorting key.** "Service errors in the last hour" queries read fewer granules, and rows of one level sit together and compress better.
- **A full-text index** `text` on `message` — for `hasToken` and word search.
- **`context JSON`** — arbitrary request fields (user, region, version) without schema changes; each path is stored as a separate column.
- **Retention periods** per level are added below, in the ["Different retention periods"](#different-retention-periods) section: the examples have fixed dates, and a TTL in `CREATE TABLE` would eventually delete them right after the insert.

A day of logs, one event per second, an incident in `orders` from 10:30 to 10:40:

```sql
INSERT INTO logs
SELECT
    addSeconds(toDateTime64('2026-12-07 00:00:00', 3, 'UTC'), number) AS ts,
    ['orders', 'catalog', 'auth'][number % 3 + 1] AS service,
    multiIf(failing, 'error', number % 97 = 0, 'warn', 'info') AS level,
    multiIf(failing, 500, number % 97 = 0, 404, 200) AS status,
    if(failing, 900 + number % 100, 20 + number % 50) AS ms,
    ['/api/orders', '/api/items', '/login'][number % 3 + 1] AS path,
    multiIf(failing, 'db timeout after 900 ms on orders-db',
            number % 97 = 0, concat('not found: item ', toString(number)), 'ok') AS message,
    concat('{"user":{"id":', toString(number % 500), '},"region":"', ['eu', 'us', 'asia'][number % 7 % 3 + 1],
           '","version":"1.', toString(number % 4), '"}') AS context
FROM numbers(86400)
ARRAY JOIN [number BETWEEN 37800 AND 38399 AND number % 12 = 0] AS failing;

SELECT count(), countIf(level = 'error') AS errors FROM logs;
```

```text
┌─count()─┬─errors─┐
│   86400 │     50 │
└─────────┴────────┘
```

## Codecs: how much space the logs take

```sql
SELECT
    part_type,
    sum(rows) AS rows,
    formatReadableSize(sum(data_compressed_bytes)) AS on_disk,
    formatReadableSize(sum(data_uncompressed_bytes)) AS raw,
    round(sum(data_uncompressed_bytes) / sum(data_compressed_bytes), 1) AS ratio
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active
GROUP BY part_type;
```

```text
┌─part_type─┬──rows─┬─on_disk────┬─raw──────┬─ratio─┐
│ Compact   │ 86400 │ 219.21 KiB │ 9.95 MiB │  46.5 │
└───────────┴───────┴────────────┴──────────┴───────┘
```

A day of logs shrank dozens of times: timestamps after `Delta` and repeated messages take almost nothing. Real logs are more varied, and their ratio is lower — usually 10–20 times smaller than the raw size. Small parts are stored in the `Compact` format — all columns in one file; per-column sizes in `system.columns` appear for `Wide` parts, which the server switches to at larger volumes (`min_bytes_for_wide_part`, 10 MiB by default).

## Index for text search

The full-text index splits `message` into words and, for each word, stores which granules contain it. A query with `hasToken` reads only those granules:

```sql
SELECT max(ms) FROM logs WHERE hasToken(message, 'timeout');

SELECT trim(explain) AS line
FROM (EXPLAIN indexes = 1 SELECT max(ms) FROM logs WHERE hasToken(message, 'timeout'))
WHERE line LIKE 'Granules:%';
```

```text
┌─max(ms)─┐
│     996 │
└─────────┘
┌─line────────────┐
│ Granules: 11/11 │
│ Granules: 11/11 │
│ Granules: 11/11 │
│ Granules: 1/11  │
└─────────────────┘
```

The first three lines are the MinMax, partition and primary key indexes: they did not help, all 11 granules remained. The last one is the `message_text` index: only 1 granule out of 11 has to be read. And `count()` with such a condition the server computes from the index alone, without reading the column at all. The index works with `hasToken`, `hasAnyTokens`, `hasAllTokens` and `=`. Do not count on it for `LIKE`: search for words with the functions above and check with `EXPLAIN indexes = 1` whether the index helped.

## Context in JSON

```sql
SELECT
    context.region::String AS region,
    count() AS errors,
    uniqExact(context.user.id::UInt32) AS users
FROM logs
WHERE level = 'error'
GROUP BY region
ORDER BY errors DESC, region;
```

```text
┌─region─┬─errors─┬─users─┐
│ eu     │     22 │    22 │
│ asia   │     14 │    14 │
│ us     │     14 │    14 │
└────────┴────────┴───────┘
```

The path `context.user.id` is read as a separate column, without parsing the whole JSON. The path's type is inferred on insert, and the path itself has the `Dynamic` type — for `GROUP BY` and comparisons it is cast to a concrete type (`::String`), otherwise the server refuses to group; `max_dynamic_paths` limits the number of paths stored as separate columns, the rest go to shared storage and are read more slowly.

## Summary table for dashboards

A dashboard with a weekly chart should not scan raw logs every time. A materialized view folds rows into per-minute aggregates on every insert:

```sql
CREATE TABLE logs_1m
(
    minute  DateTime,
    service LowCardinality(String),
    total   AggregateFunction(count),
    errors  AggregateFunction(countIf, UInt8),
    latency AggregateFunction(quantiles(0.5, 0.95), UInt32)
)
ENGINE = AggregatingMergeTree
ORDER BY (service, minute);

CREATE MATERIALIZED VIEW logs_1m_mv TO logs_1m AS
SELECT
    toStartOfMinute(ts) AS minute,
    service,
    countState() AS total,
    countIfState(status >= 500) AS errors,
    quantilesState(0.5, 0.95)(ms) AS latency
FROM logs
GROUP BY minute, service;

INSERT INTO logs_1m
SELECT toStartOfMinute(ts), service, countState(), countIfState(status >= 500), quantilesState(0.5, 0.95)(ms)
FROM logs
GROUP BY 1, 2;

SELECT
    toStartOfInterval(minute, INTERVAL 10 MINUTE) AS t,
    countMerge(total) AS total,
    countIfMerge(errors) AS errors,
    arrayMap(x -> round(x), quantilesMerge(0.5, 0.95)(latency)) AS p50_p95
FROM logs_1m
WHERE service = 'orders' AND minute >= '2026-12-07 10:20:00' AND minute < '2026-12-07 10:50:00'
GROUP BY t
ORDER BY t;
```

```text
┌───────────────────t─┬─total─┬─errors─┬─p50_p95──┐
│ 2026-12-07 10:20:00 │   200 │      0 │ [44,67]  │
│ 2026-12-07 10:30:00 │   200 │     50 │ [53,976] │
│ 2026-12-07 10:40:00 │   200 │      0 │ [44,67]  │
└─────────────────────┴───────┴────────┴──────────┘
```

The view processes only **new** inserts, so already loaded data was moved into `logs_1m` with a separate `INSERT ... SELECT`. The `-State` states hold an intermediate result (for quantiles, a sample), and `-Merge` combines them on read: from per-minute aggregates you can get 10-minute, hourly and daily ones.

## Different retention periods

There can be several TTL rules, each with its own condition. Keep `info` and `debug` for 7 days and everything else for 30:

```sql
ALTER TABLE logs MODIFY TTL
    toDateTime(ts) + INTERVAL 7 DAY DELETE WHERE level IN ('debug', 'info'),
    toDateTime(ts) + INTERVAL 30 DAY
SETTINGS materialize_ttl_after_modify = 0;
```

`materialize_ttl_after_modify = 0` does not recompute TTL for already written parts right away — otherwise the change would start a mutation over the whole table. Let us check the rules on rows written 20 days ago:

```sql
INSERT INTO logs (ts, service, level, status, ms, path, message)
VALUES (now() - INTERVAL 20 DAY, 'billing', 'info', 200, 25, '/api/pay', 'ok'),
       (now() - INTERVAL 20 DAY, 'billing', 'error', 500, 950, '/api/pay', 'db timeout');

OPTIMIZE TABLE logs FINAL;

SELECT level, count() FROM logs WHERE service = 'billing' GROUP BY level;
```

```text
┌─level─┬─count()─┐
│ error │       1 │
└───────┴─────────┘
```

The `info` row older than 7 days was deleted, the error younger than 30 days stayed. TTL fires during merges: for a freshly inserted part with expired rows the server schedules a merge almost immediately, and repeated TTL merges no more often than once every 4 hours (`merge_with_ttl_timeout`). `OPTIMIZE ... FINAL` here only makes the example deterministic — in production it is not run for TTL's sake.

## Ingestion

- **Shipping agents** (Vector, Fluent Bit, OpenTelemetry Collector) read files or container stdout and write to ClickHouse in batches over HTTP. This is the main path.
- **Asynchronous inserts** are on by default in ClickHouse 26.8 (`async_insert = 1`): if there are many agents and the batches are small, the server glues them into large parts itself ([05 · Inserting data](../../modules/05-inserting-data/overview.en.md)).
- **Through Kafka**: the agent writes to a topic, and a `Kafka` engine table with a materialized view moves the messages into `logs` ([13 · Integrations](../../modules/13-integrations/overview.en.md)). Kafka smooths out peaks and survives ClickHouse being unavailable.

## Common mistakes

- ❌ Every context field as a separate column in the schema → ✅ `JSON` for arbitrary fields, separate columns for those you filter on constantly.
- ❌ A dashboard built on raw logs → ✅ a summary table via a materialized view.
- ❌ Expecting a materialized view to process old data → ✅ move it with `INSERT ... SELECT`.
- ❌ Scheduled `OPTIMIZE ... FINAL` "so that TTL fires" → ✅ TTL fires during regular merges; there is `ttl_only_drop_parts` for dropping whole partitions.
- ❌ `LIKE '%...%'` search over a large table without an index → ✅ a `text` index and `hasToken`.

## Related materials

- Back: [basics](basics.en.md). Next: [expert theory](expert.en.md).
- [06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md); [09 · Partitioning, TTL and storage](../../modules/09-partitioning-ttl-and-storage/overview.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md).
- [OpenSearch: log analytics](../../../opensearch/recipes/log-analytics/overview.en.md).

## Sources

- [Column compression codecs](https://clickhouse.com/docs/sql-reference/statements/create/table#column_compression_codec)
- [Full-text search with text indexes](https://clickhouse.com/docs/engines/table-engines/mergetree-family/invertedindexes)
- [JSON data type](https://clickhouse.com/docs/sql-reference/data-types/newjson)
- [TTL for columns and tables](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree#table_engine-mergetree-ttl)
- [AggregatingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/aggregatingmergetree)
