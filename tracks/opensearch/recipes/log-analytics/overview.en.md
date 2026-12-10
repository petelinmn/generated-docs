---
title: "Log analytics"
lang: en
track: opensearch
kind: recipe
doc: overview
slug: log-analytics
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Log analytics

🌐 [Русский](overview.ru.md) · **English**

> Ingesting, searching and analysing application logs: a data stream, parsing lines, time aggregations, automatic removal of old data.

## In short

Logs are a stream of events that is only appended to and eventually removed index by index. A data stream with an index template, an ingest pipeline for parsing and an ISM policy for rollover and deletion do that. The examples ran on OpenSearch 3.10.1; the ISM policy was created but its time-based transitions were not waited for.

## Key ideas

- One data stream per kind of logs, not one index for everything.
- A fixed mapping: dynamic fields multiply.
- Old data is removed by dropping indices, not by queries.
- Percentiles beat averages.
- Delivery must survive the cluster being unavailable.

## Minimal example

```console
GET logs-app/_search
{"size": 0, "aggs": {"per_minute": {"date_histogram": {"field": "@timestamp", "fixed_interval": "1m"}}}}
```

## When to use and when not

| Need | Solution |
|---|---|
| Full-text search over logs, incident analysis | OpenSearch |
| Numeric metrics and alerts | Prometheus and similar |
| Request tracing | a tracing backend, including Trace Analytics |
| A long cheap archive | object storage |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a data stream, ingestion and time aggregations |
| [2. Advanced theory](advanced.en.md) | a parsing pipeline, rollover and ISM, percentiles and retention |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch log-analytics level 5` |
| 6. Tests | not created yet — `/learn opensearch log-analytics level 6` |

## Related materials

- [08 · Index lifecycle](../../modules/08-index-lifecycle/overview.en.md)
- [13 · Ingest pipelines](../../modules/13-ingest-pipelines/overview.en.md)
- [04 · Aggregations](../../modules/04-aggregations/overview.en.md)
- [OpenSearch Dashboards](../../tools/opensearch-dashboards/overview.en.md)
- [Kubernetes: observability](../../../kubernetes/modules/16-observability/overview.en.md)
- [Recipe: log analytics in ClickHouse](../../../clickhouse/recipes/log-analytics/overview.en.md)
