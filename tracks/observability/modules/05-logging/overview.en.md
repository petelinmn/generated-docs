---
title: "Logging"
lang: en
track: observability
kind: module
doc: overview
slug: 05-logging
part: 1
levels: [1, 2, 3, 4]
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-30
---

# Logging

🌐 [Русский](overview.ru.md) · **English**

> Module: how to collect and search logs: structured records, Loki, labels and the LogQL language.

## In a nutshell

A log is a record of an event. In a distributed system logs must be **gathered in one place** and searched. Grafana Loki is a log store built like "Prometheus for logs": it indexes only the stream's **labels** (`service`, `env`) and stores the line content in compressed chunks. That is cheap, but text search is a scan. Queries are written in LogQL.

## Key ideas

- Write **structured** logs (JSON) to stdout; the platform handles delivery.
- Labels in Loki identify a stream: there are few (`service`, `env`) and their values are bounded; everything else stays in the line.
- A query consists of a stream selector `{service="api"}` and a pipeline of filters and parsers (`|= "text"`, `| json`).
- `| json` turns a line's fields into temporary labels you can filter on.
- Metrics from logs (`count_over_time`, `rate`, `unwrap`) are for one-off questions; permanent indicators are better kept as metrics.
- A record should carry a `trace_id`: it ties the log to a trace.
- Secrets and personal data do not go into logs.

## Minimal example

```logql
{service="api"}                       # a stream selector: all 5 lines of the api service
{service="api"} |= "failed"           # lines that contain the text
  {"level": "error", "msg": "payment failed", "order_id": 2, "reason": "card_declined", "trace_id": "aaa2"}
  {"level": "error", "msg": "payment failed", "order_id": 3, "reason": "timeout", "trace_id": "aaa3"}
{service="api"} |~ "card|timeout"     # a regular expression: the same two lines
{env="dev"} != "order"                # lines without the text: the two web lines
```

## When to use it and when not

| Task | Choice |
|---|---|
| Find the cause of a specific error | logs |
| An alert "errors increased" | a metric, not logs |
| Full-text search with a word index | OpenSearch/Elasticsearch |
| Cheap storage of large volumes | Loki |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | structured logs, running Loki, first queries |
| [2. Advanced](advanced.en.md) | parsers, metrics from logs, labels and cardinality, delivery |
| [3. Expert](expert.en.md) | internals, LogQL reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn observability 05-logging level 5` |
| 6. Tests | not generated yet — `/learn observability 05-logging level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Earlier: [04 · Grafana](../04-grafana/overview.en.md), [01 · Observability fundamentals](../01-fundamentals/overview.en.md)
- Track: [Observability](../../overview.en.md)
- Environment: [Linux](../../../linux/overview.en.md), [Docker](../../../docker/overview.en.md)
- Alternative: [OpenSearch](../../../opensearch/overview.en.md)
