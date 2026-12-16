---
title: "Instrumenting applications: advanced theory"
lang: en
track: observability
kind: module
doc: advanced
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27, .NET 11"
status: draft
updated: 2026-12-16
---

# Instrumenting applications: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What to measure

| Method | For | Metrics |
|---|---|---|
| RED | services | rate, errors, duration |
| USE | resources | utilization, saturation, errors |
| business | the product | orders, payments, queues |

## Names and labels

- the unit in the name: `_seconds`, `_bytes`, `_total`;
- labels with a bounded number of values: status, method, route template;
- do not create a metric per object.

## Where to put spans

Around operations that can be slow or fail: external calls, queue work, big computations. A span per function is noise and cost.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [.NET: distributed tracing instrumentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
- [.NET: creating metrics](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/metrics-instrumentation)
- [.NET observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
- [Prometheus Python client](https://prometheus.github.io/client_python/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
