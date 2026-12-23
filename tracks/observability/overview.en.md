---
title: "Observability"
lang: en
track: observability
kind: track
doc: overview
slug: observability
tags: [observability, monitoring, metrics, logging, tracing]
versions: "Prometheus 3, Grafana 13, OpenTelemetry"
default_level: 4
status: draft
updated: 2026-12-14
---

# Observability

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Observability is the ability to understand what happens inside a system from the data it emits. The main kinds of data are metrics, logs and traces. A typical open stack: Prometheus collects metrics, Loki stores logs, Tempo stores traces, Grafana displays all of it, and OpenTelemetry gives one way to instrument applications.

Unfamiliar terms are explained in the [glossary](glossary.en.md): the site highlights them, and a click opens the hint.

## Environment

| What | Tool |
|---|---|
| Where to practise | Docker and Docker Compose on your machine |
| Collectors and stores | Prometheus, Grafana, Loki, Tempo, OpenTelemetry Collector containers |
| Applications | small services in C# and Python |
| Module code | levels 1–4 have no `code/`; examples live in the documents |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** (theory and self-check, no code) by default, see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Observability fundamentals](modules/01-fundamentals/overview.en.md) — metrics, logs, traces; RED and USE
- [02 · Prometheus](modules/02-prometheus/overview.en.md) — scraping, metric types, exporters
- [03 · PromQL](modules/03-promql/overview.en.md) — queries, rate, aggregations, histograms
- [04 · Grafana](modules/04-grafana/overview.en.md) — dashboards, variables, data sources
- [05 · Logs](modules/05-logging/overview.en.md) — structured logging, Loki and LogQL

### Part 2. Advanced topics

- [06 · Alerting](modules/06-alerting/overview.en.md) — rules, Alertmanager, noise and routing
- [07 · Distributed tracing](modules/07-distributed-tracing/overview.en.md) — spans, context, sampling, Tempo
- [08 · OpenTelemetry](modules/08-opentelemetry/overview.en.md) — API and SDK, OTLP, semantic conventions
- [09 · Instrumenting applications](modules/09-instrumenting-applications/overview.en.md) — .NET and Python, custom metrics and spans
- [10 · SLI, SLO and error budgets](modules/10-slo/overview.en.md) — what to measure and when to wake people

### Part 3. Expert topics

- [11 · OpenTelemetry Collector](modules/11-collector/overview.en.md) — pipelines, processing, deployment
- [12 · Monitoring Kubernetes](modules/12-kubernetes-monitoring/overview.en.md) — cluster metrics, Operator, service discovery
- [13 · Scale and cost](modules/13-scaling-and-cost/overview.en.md) — cardinality, retention, long-term storage
- [14 · Continuous profiling](modules/14-profiling/overview.en.md) — where CPU and memory are spent
- [15 · Incident response](modules/15-incident-response/overview.en.md) — from alert to cause, postmortem

## Related tracks

- [Microservices](../microservices/modules/09-observability/overview.en.md) — observability of a distributed system (correlation id, tracing, SLO)
- [Linux](../linux/overview.en.md) — metrics and logs of the machine itself
- [Kubernetes](../kubernetes/overview.en.md) — the main environment where all this is deployed
- [System design](../system-design/overview.en.md) — reliability and targets
- [Infrastructure security: detection and monitoring](../infrastructure-security/modules/11-detection-and-monitoring/overview.en.md)
- [Testing](../testing/overview.en.md)
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Unity](../unity/overview.en.md)

## Sources

- [OpenTelemetry documentation](https://opentelemetry.io/docs/)
- [Prometheus documentation](https://prometheus.io/docs/introduction/overview/)
- [Grafana documentation](https://grafana.com/docs/)
