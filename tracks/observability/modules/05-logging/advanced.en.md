---
title: "Logging: advanced"
lang: en
track: observability
kind: module
doc: advanced
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Logging: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Parsers

After the selector and filters a line can be parsed and filtered by fields:

```logql
{service="api"} | json | level="error"
  # the fields became labels: level, msg, order_id, reason, trace_id
{service="api"} | json | duration_ms > 50
  # numeric comparison: order 3 (60) and order 2 (95)
{service="api"} | json | level="error" | line_format "{{.order_id}} {{.reason}}"
  2 card_declined
  3 timeout
{service="api"} | json | trace_id="aaa2"
  # both lines of one request: "order created" and "payment failed"
```

- `| json` extracts JSON fields into query labels (`level`, `order_id`, `trace_id`, …); the values are strings, but a numeric comparison (`duration_ms > 50`) works.
- `| line_format "{{.order_id}} {{.reason}}"` changes the line's output.
- Other parsers: `logfmt`, `pattern`, `regexp`. For JSON and logfmt they are the simplest.
- A filter on `trace_id` finds all records of one request: "order created" and "payment failed" with `aaa2`.

## Metrics from logs

```logql
sum by (service) (count_over_time({env="dev"}[10m]))
  {service="api"} 5     {service="web"} 2
sum by (level) (count_over_time({service="api"} | json [10m]))
  {level="error"} 2     {level="info"} 3
rate({service="api"} |= "failed" [5m])
  0.00667                # 2 lines per 300 seconds
avg_over_time({service="api"} | json | unwrap duration_ms [10m])
  # one value per stream after parsing: 40, 95, 60 (the fields are labels, so each line is its own series)
```

- `count_over_time(... [10m])` is the number of records over a window; `rate(...)` is per second.
- `sum by (...)` aggregates as in PromQL (see [03 · PromQL](../03-promql/basics.en.md)).
- `unwrap` takes a number from a field (`duration_ms`) for `avg_over_time`, `quantile_over_time`.
- Such queries read all records of the window, so they are **expensive**: for permanent graphs and alerts create metrics (or Loki recording rules).

## Labels and cardinality

Each unique combination of labels is a separate stream. Thousands of streams with short records make the index and storage inefficient.

| A good label | A bad label |
|---|---|
| `service`, `env`, `cluster`, `namespace` | `order_id`, `user_id`, `trace_id` |
| a bounded known set | a unique value per record |

A label is for "where"; fields inside the line are for "what".

## Delivering logs

The application writes JSON to stdout. The container platform stores the output in files; a **collector** reads them, adds labels (`service`, `namespace`, `pod`) and sends them to Loki.

> ⚠️ Verify: Promtail is deprecated in favour of Grafana Alloy; configuring Alloy was not run in this lab, check the Grafana Alloy documentation.

## Best practices

- JSON on stdout, one object per line, a `trace_id` in every record.
- Use levels (`debug`, `info`, `warn`, `error`) consistently; turn `debug` off in production.
- Do not log secrets and personal data; mask them in the application.
- Limit the number of labels (usually 5–10) and keep their values bounded.
- For known questions (errors per minute) create a metric.

## Related materials

- [Expert](expert.en.md)
- [04 · Grafana](../04-grafana/advanced.en.md)

## Sources

- [LogQL: Log queries](https://grafana.com/docs/loki/latest/query/log_queries/)
- [LogQL: Metric queries](https://grafana.com/docs/loki/latest/query/metric_queries/)
- [Loki: Best practices](https://grafana.com/docs/loki/latest/get-started/labels/bp-labels/)
- [Grafana Alloy](https://grafana.com/docs/alloy/latest/)
