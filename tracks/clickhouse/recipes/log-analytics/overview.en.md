---
title: "Log analytics"
lang: en
track: clickhouse
kind: recipe
doc: overview
slug: log-analytics
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, log-analytics, mergetree, ttl, observability]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Log analytics

🌐 [Русский](overview.ru.md) · **English**

> Storing and analyzing application logs in ClickHouse: schema, loading, error charts, text search, dashboard summaries and retention.

## In short

Logs are a stream of events that is only appended to, aggregated over time and deleted a whole day at a time. ClickHouse fits this well: columnar storage compresses logs 10–20 times, and aggregates over billions of rows take seconds. The recipe builds the solution from a minimal table up to a production schema with codecs, a full-text index, `JSON` context, materialized summaries and TTL. All queries were run on ClickHouse 26.8.

## Key ideas

- The sorting key is the filter fields, then time: `(service, level, ts)`.
- A partition per day; old data is removed with `TTL` or `DROP PARTITION`, not `DELETE`.
- Response time percentiles are more useful than the average.
- Word search is a `text` index and `hasToken`.
- Dashboards read a summary table, not raw logs.
- Inserts go in batches; asynchronous inserts protect against small batches.

## Minimal example

```sql
CREATE TABLE logs (ts DateTime, service LowCardinality(String), status UInt16)
ENGINE = MergeTree PARTITION BY toDate(ts) ORDER BY (service, ts);

INSERT INTO logs
SELECT toDateTime('2026-12-07 10:00:00') + number, 'orders',
       if(number BETWEEN 1800 AND 2399 AND number % 12 = 0, 500, 200)
FROM numbers(3600);

SELECT toStartOfInterval(ts, INTERVAL 20 MINUTE) AS t, count() AS total, countIf(status >= 500) AS errors
FROM logs
WHERE service = 'orders'
GROUP BY t
ORDER BY t;
```

```text
┌───────────────────t─┬─total─┬─errors─┐
│ 2026-12-07 10:00:00 │  1200 │      0 │
│ 2026-12-07 10:20:00 │  1200 │     50 │
│ 2026-12-07 10:40:00 │  1200 │      0 │
└─────────────────────┴───────┴────────┘
```

## When to use it and when not

| Need | Tool |
|---|---|
| Error and latency charts, analytics over logs, long retention | ClickHouse |
| Full-text search with relevance | [OpenSearch](../../../opensearch/recipes/log-analytics/overview.en.md) |
| Cheap storage with label-based search | Grafana Loki |
| Numeric metrics and alerts | Prometheus and similar |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | table, loading, errors over time, percentiles, search, storage |
| [2. Advanced](advanced.en.md) | codecs, the `text` index, `JSON` context, a summary table, retention per level, ingestion |
| [3. Expert](expert.en.md) | decision reference, how a query finds rows, pitfalls, volume estimates, alternatives, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn clickhouse log-analytics level 5` |
| 6. Tests | not created yet — `/learn clickhouse log-analytics level 6` |

## Related materials

- [03 · MergeTree and the primary key](../../modules/03-mergetree-and-primary-key/overview.en.md); [06 · Materialized views and projections](../../modules/06-materialized-views-and-projections/overview.en.md); [09 · Partitioning, TTL and storage](../../modules/09-partitioning-ttl-and-storage/overview.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md).
- Nearby: [product analytics](../product-analytics/overview.en.md); [clickhouse-client](../../tools/clickhouse-client/overview.en.md).
- The same recipe in OpenSearch: [log analytics](../../../opensearch/recipes/log-analytics/overview.en.md).
