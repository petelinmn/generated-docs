---
title: "Log analytics: expert"
lang: en
track: clickhouse
kind: recipe
doc: expert
slug: log-analytics
part: 2
tags: [clickhouse, log-analytics, skip-index, ttl, partitioning, observability]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Log analytics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md) · **Time:** ~1.5 h

Scale, edge cases and alternatives. The queries were run on ClickHouse 26.8; the server time zone is UTC.

```sql
CREATE TABLE logs
(
    ts      DateTime64(3, 'UTC') CODEC(Delta, ZSTD(1)),
    service LowCardinality(String),
    level   LowCardinality(String),
    status  UInt16,
    ms      UInt32 CODEC(T64, ZSTD(1)),
    message String CODEC(ZSTD(3))
)
ENGINE = MergeTree
PARTITION BY toDate(ts)
ORDER BY (service, level, ts);

INSERT INTO logs
SELECT
    addSeconds(toDateTime64('2026-12-07 00:00:00', 3, 'UTC'), number),
    ['orders', 'catalog', 'auth'][number % 3 + 1],
    if(number % 97 = 0, 'warn', 'info'),
    if(number % 97 = 0, 404, 200),
    20 + number % 50,
    'ok'
FROM numbers(86400);
```

## Decision reference

| Decision | Options | Recommendation for logs |
|---|---|---|
| Sorting key | filter fields from low to high cardinality, then time | `(service, level, ts)` or `(service, toStartOfHour(ts), ts)` |
| Partitioning | `toDate`, `toYYYYMM`, `toMonday` | a day for retention up to a few weeks, a month for years |
| Time | `DateTime` (seconds), `DateTime64(3)` (ms), `DateTime64(6)` | `DateTime64(3, 'UTC')` |
| Codecs | `Delta`, `DoubleDelta`, `T64`, `Gorilla`, `ZSTD(n)`, `LZ4` (the default) | `Delta + ZSTD` for time, `ZSTD(3)` for text |
| Skip indexes | `minmax`, `set(N)`, `bloom_filter`, `tokenbf_v1`, `ngrambf_v1`, `text` | `text` for words in messages, `bloom_filter` for `trace_id` |
| Arbitrary fields | `JSON`, `Map(String, String)`, separate columns | `JSON` for context, columns for frequent filters |
| TTL | `DELETE`, `DELETE WHERE`, `TO DISK`/`TO VOLUME`, `RECOMPRESS`, `GROUP BY` | periods per level, moving old data to a cheap disk |
| Summaries | materialized view → `AggregatingMergeTree`/`SummingMergeTree`, projections | per-minute aggregates for dashboards |

## How a query finds the rows it needs

A query `WHERE service = 'orders' AND level = 'error' AND ts >= … AND hasToken(message, 'timeout')` prunes data in four steps:

1. **Partitions** by `toDate(ts)` and the minmax index: days outside the interval are not opened.
2. **Primary index**: in each part, marks of the key `(service, level, ts)` are stored for every granule (8192 rows); binary search keeps the granule ranges with the right service, level and time.
3. **Skip indexes**: `text` checks the remaining granules for the word.
4. **PREWHERE**: the condition columns are read first, and the rest only for matching rows.

That is why the order of key columns matters: a filter on a field that is not at the start of the key does not narrow the range through the primary index.

## Pitfalls

### 1. Days in another time zone

```sql
SELECT toDate(ts) AS utc_day, toDate(ts, 'America/New_York') AS ny_day, count() AS rows
FROM logs
GROUP BY ALL
ORDER BY ALL;
```

```text
┌────utc_day─┬─────ny_day─┬──rows─┐
│ 2026-12-07 │ 2026-12-06 │ 18000 │
│ 2026-12-07 │ 2026-12-07 │ 68400 │
└────────────┴────────────┴───────┘
```

**Why:** `toDate(ts)` takes the date in the column's time zone (UTC), while a day in New York starts 5 hours later. A "yesterday in local time" report must compute the date in the right time zone explicitly, otherwise the first hours of the day land in the previous day. Partitions remain by UTC — a filter on the local date touches two partitions.

### 2. Loading half a year of archive in one query

```sql
INSERT INTO logs (ts, service, level, status, ms, message)
SELECT addDays(toDateTime64('2026-06-01 00:00:00', 3, 'UTC'), number), 'orders', 'info', 200, 1, 'ok'
FROM numbers(150);
```

```text
Received exception from server (version 26.8.54):
Code: 252. DB::Exception: Received from localhost:9000. DB::Exception: Too many partitions for single INSERT block (more than 100). The limit is controlled by 'max_partitions_per_insert_block' setting. Large number of partitions is a common misconception. It will lead to severe negative performance impact, including slow server startup, slow INSERT queries and slow SELECT queries. Recommended total number of partitions for a table is under 1000..10000. Please note, that partitioning is not intended to speed up SELECT queries (ORDER BY key is sufficient to make range queries fast). Partitions are intended for data manipulation (DROP PARTITION, etc).. (TOO_MANY_PARTS)
(query: INSERT INTO logs (ts, service, level, status, ms, message)
SELECT addDays(toDateTime64('2026-06-01 00:00:00', 3, 'UTC'), number), 'orders', 'info', 200, 1, 'ok'
FROM numbers(150);)
```

**Why:** one insert block hit 150 daily partitions, and the `max_partitions_per_insert_block` limit is 100. Each partition is a separate part, and such an insert creates hundreds of small parts. Load an archive in chunks by day or week; the limit can be raised for a one-off load but should not be turned off for good.

### 3. Too many parts

Every synchronous insert creates a part in every partition it touches. At 1000 active parts in a partition (`parts_to_delay_insert`) the server starts slowing inserts down, and at 3000 (`parts_to_throw_insert`) it rejects them with `TOO_MANY_PARTS`. Hundreds of agents sending ten rows each create exactly this load. The protection is batching on the agent side and asynchronous inserts (the default in 26.8).

### 4. `LowCardinality` is not for everything

`LowCardinality(String)` pays off while there are few distinct values (up to tens of thousands). A path with identifiers like `/api/orders/81723` or a `trace_id` turns the dictionary into a copy of the data and slows down inserts. Such fields are a plain `String`, and searching by `trace_id` uses a `bloom_filter` index.

### 5. Logs do not need `FINAL` and `OPTIMIZE`

Logs are append-only, and duplicates from resending are usually acceptable. `ReplacingMergeTree` with `FINAL` on every query or a regular `OPTIMIZE ... FINAL` rewrites terabytes for the sake of rare duplicates. If duplicates are critical, use idempotent inserts (`insert_deduplication_token`) on the delivery side.

### 6. Old logs disappear right after loading

```sql
CREATE TABLE logs_ttl (ts DateTime, message String)
ENGINE = MergeTree ORDER BY ts
TTL ts + INTERVAL 30 DAY;

INSERT INTO logs_ttl VALUES (now() - INTERVAL 40 DAY, 'backfill'), (now() - INTERVAL 1 DAY, 'fresh');
OPTIMIZE TABLE logs_ttl FINAL;   -- the server does the same in the background within seconds

SELECT message FROM logs_ttl;
```

```text
┌─message─┐
│ fresh   │
└─────────┘
```

**Why:** for a new part with expired rows the server schedules a TTL merge almost immediately, and rows whose time has passed disappear seconds after a "successful" insert. Loading an archive older than the retention period effectively loads nothing. For a one-off archive load, change the TTL temporarily (`ALTER TABLE ... MODIFY TTL`) or load the archive into a separate table without TTL.

## Estimating volume

```sql
SELECT
    formatReadableSize(sum(data_uncompressed_bytes) / sum(rows)) AS raw_per_row,
    formatReadableSize(sum(data_compressed_bytes) / sum(rows)) AS disk_per_row
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active;
```

```text
┌─raw_per_row─┬─disk_per_row─┐
│ 26.01 B     │ 0.33 B       │
└─────────────┴──────────────┘
```

A production estimate is made on your own data: load an hour of real logs and take `disk_per_row`. For example, 2 billion rows a day at 25 bytes on disk is about 50 GB a day and 1.5 TB for 30 days per replica. The synthetic logs here compress much better than real ones.

## Trade-offs and alternatives

| System | Strengths | Weaknesses |
|---|---|---|
| ClickHouse | aggregates over billions of rows in seconds, 10–20× compression, SQL | full-text search is simpler than in search engines; no relevance ranking |
| [OpenSearch](../../../opensearch/recipes/log-analytics/overview.en.md) | full-text search with relevance, Dashboards | indexes take more space, aggregates over huge volumes cost more |
| Grafana Loki | cheap storage, only labels are indexed | text search is a full scan of the streams; weak analytics |
| Object storage (S3) + Parquet | the cheapest archive | no fast queries; read through ClickHouse `s3()` or data lake engines |

A common setup: hot data in ClickHouse on SSD, data older than N days moved with `TTL ... TO VOLUME 'cold'` to HDD or an S3 disk.

## Interview questions

<details><summary>1. Why does a log sorting key start with the service rather than the time?</summary>

Almost all queries filter by service (and level), and time is a range. With `(service, ts)` the primary index immediately narrows reading to one service's range; with `(ts, service)` the service filter within the interval barely helps. Besides, rows of one service are similar and compress better.

</details>

<details><summary>2. Why partitions if there is a primary index?</summary>

For data management: drop or move a whole day (`DROP PARTITION`, part-level TTL). The sorting key is enough to speed up queries; small partitions hurt.

</details>

<details><summary>3. How do you delete logs older than 30 days?</summary>

`TTL ts + INTERVAL 30 DAY` on the table or a scheduled `DROP PARTITION`. Not `DELETE`: row-by-row deletion rewrites parts.

</details>

<details><summary>4. How do you keep `info` for a week and errors for a month?</summary>

Two TTL rules: `ts + INTERVAL 7 DAY DELETE WHERE level IN ('debug', 'info'), ts + INTERVAL 30 DAY`.

</details>

<details><summary>5. How do you speed up searching for a word in messages?</summary>

A `text` index on the message column and `hasToken`/`hasAnyTokens`. Before it appeared, `tokenbf_v1` (a token Bloom filter) was used — it gives false positives and needs its sizes tuned.

</details>

<details><summary>6. Why is a dashboard on raw logs slow, and what do you do?</summary>

Every refresh scans billions of rows. You need a summary table: a materialized view folds per-minute `-State` aggregates into an `AggregatingMergeTree`, and the dashboard reads them with `-Merge`.

</details>

<details><summary>7. You created a materialized view, but the summary table has no data from yesterday. Why?</summary>

The view processes only new inserts. History is moved manually with `INSERT ... SELECT` from the source table.

</details>

<details><summary>8. What happens if 500 agents send 10 rows per second each?</summary>

Without buffering — thousands of small parts and `TOO_MANY_PARTS`. Solutions: batching in the agent, asynchronous inserts (the default in 26.8), an intermediate Kafka.

</details>

<details><summary>9. How do you store arbitrary request context?</summary>

A `JSON` column: each path is stored as a separate subcolumn with an inferred type, and `max_dynamic_paths` limits their number. Frequent filters are moved into regular columns.

</details>

<details><summary>10. Trap: a daily report in local time does not match UTC. Why?</summary>

`toDate(ts)` computes the date in the column's time zone. For local days you need `toDate(ts, 'Europe/…')`, and such a filter touches two UTC partitions.

</details>

<details><summary>11. When would you choose OpenSearch over ClickHouse for logs?</summary>

When the main need is full-text search with relevance and investigating incidents by text. When the main need is aggregates, metrics from logs and long, cheap storage — ClickHouse.

</details>

<details><summary>12. How do you estimate how much space logs will take?</summary>

Load a representative volume of real logs, take `data_compressed_bytes / rows` from `system.parts`, and multiply by the row rate, retention period and number of replicas.

</details>

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [03 · MergeTree and the primary key](../../modules/03-mergetree-and-primary-key/overview.en.md); [09 · Partitioning, TTL and storage](../../modules/09-partitioning-ttl-and-storage/overview.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md).
- [OpenSearch: log analytics](../../../opensearch/recipes/log-analytics/overview.en.md).

## Sources

- [Choosing a primary key](https://clickhouse.com/docs/best-practices/choosing-a-primary-key)
- [Choosing a partitioning key](https://clickhouse.com/docs/best-practices/choosing-a-partitioning-key)
- [Data skipping indexes](https://clickhouse.com/docs/optimize/skipping-indexes)
- [max_partitions_per_insert_block](https://clickhouse.com/docs/operations/settings/settings#max_partitions_per_insert_block)
- [MergeTree settings: parts_to_throw_insert](https://clickhouse.com/docs/operations/settings/merge-tree-settings#parts_to_throw_insert)
