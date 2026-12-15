---
title: "Observability fundamentals: advanced"
lang: en
track: observability
kind: module
doc: advanced
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Observability fundamentals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Methods: RED, USE, golden signals

| Method | For what | What is measured |
|---|---|---|
| RED | services that handle requests | Rate (request rate), Errors (error share), Duration (latency) |
| USE | resources (CPU, disk, network) | Utilization (busy share), Saturation (queue, waiting), Errors |
| Four golden signals | any user-facing system | latency, traffic, errors, saturation |

RED and USE complement each other: RED shows what the user sees, USE shows why a resource cannot cope. For the example service:

```console
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=up'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"__name__":"up","instance":"learn-exp:8000","job":"demo"},"value":[1797326089.410,"1"]}]}}
$ # error ratio (RED: Errors) = 5xx rate / all requests rate
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=sum(rate(http_requests_total{code=~"5.."}[10s])) / sum(rate(http_requests_total[10s]))'
...  "value":[...,"0.1"]
```

## Pull and push

| Model | How | Pros | Cons |
|---|---|---|---|
| Pull (Prometheus) | the server polls `/metrics` itself | `up` shows that a target is unavailable; easy to check by hand (`curl`) | targets must be network-reachable |
| Push (OTLP, StatsD) | the application sends data | fits short jobs and closed networks | missing data is harder to notice |

For short jobs Prometheus uses the Pushgateway (more in the Prometheus module).

## Cardinality

Each unique combination of labels is a separate series in memory and on disk. The metric `http_requests_total{method, code}` yields a couple of dozen series, and with a `user_id` label, millions. Rules:

- a label takes a bounded, known-in-advance set of values;
- user ids, order ids and full URLs go into logs and traces, not labels;
- estimate the number of series as the product of the number of values of each label.

## Logs and correlation

A trace id (`trace_id`) in every record lets you jump from a log to a trace and back. The second link is identical labels on metrics and logs (`service`, `env`, `instance`).

## Best practices

- Start with RED for each service and USE for nodes.
- Name metrics by convention: `<what>_<unit>_total`, seconds and bytes in base units.
- Check endpoints with `promtool check metrics`.
- Logs are JSON on stdout, and the platform handles delivery.
- The three signals do not contradict each other: build a dashboard from metrics to logs.

## Related materials

- [Expert](expert.en.md)
- [Observability track](../../overview.en.md)

## Sources

- [Google SRE Book: Monitoring Distributed Systems](https://sre.google/sre-book/monitoring-distributed-systems/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Prometheus: Instrumentation practices](https://prometheus.io/docs/practices/instrumentation/)
- [The RED Method (Grafana)](https://grafana.com/blog/the-red-method-how-to-instrument-your-services/)
