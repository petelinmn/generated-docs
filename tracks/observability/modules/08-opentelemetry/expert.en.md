---
title: "OpenTelemetry: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## OTLP

A protobuf protocol: over gRPC (port 4317) or HTTP (port 4318, paths `/v1/traces`, `/v1/metrics`, `/v1/logs`). An application usually sends to the [Collector](../11-collector/basics.en.md) rather than straight to the storage.

## Temporality

Counters can be exported **cumulatively** (since the start) or as **deltas** (per interval). Prometheus expects cumulative ones; this is set on the exporter.

## Semantic conventions

Common names of attributes and metrics (`http.server.request.duration`, `http.request.method`) let shared dashboards work with different services. The conventions evolve: check the stability status.

## Reference

| Signal | Provider | Main object |
|---|---|---|
| traces | `TracerProvider` | span |
| metrics | `MeterProvider` | instrument |
| logs | `LoggerProvider` | log record |

| Instrument | Use |
|---|---|
| Counter | only grows |
| UpDownCounter | grows and falls |
| Histogram | a distribution |
| Gauge (and observable) | the current value |

## Gotchas

### Gotcha 1. No `service.name`

Data arrives as `unknown_service`.

### Gotcha 2. An attribute with unique values in a metric

The number of series grows without limit.

### Gotcha 3. No `shutdown`/flush

A short program ends before the batch leaves.

## Code review checklist

- [ ] `service.name` and version are set
- [ ] Libraries depend on the API only
- [ ] Metric attributes are bounded
- [ ] Semantic conventions are used
- [ ] There is a flush on shutdown
- [ ] Export goes through the Collector

## Interview questions

**1. What is OpenTelemetry?**

<details><summary>Answer</summary>

A standard and libraries for telemetry.

</details>

**2. API against SDK?**

<details><summary>Answer</summary>

The interface against the implementation and export.

</details>

**3. What is OTLP?**

<details><summary>Answer</summary>

A protocol of telemetry transfer.

</details>

**4. What is a resource?**

<details><summary>Answer</summary>

A description of the data source.

</details>

**5. Why a view?**

<details><summary>Answer</summary>

To change aggregation and the set of attributes.

</details>

**6. Trick: does OpenTelemetry store data?**

<details><summary>Answer</summary>

No, it is not a backend.

</details>

**7. What happens without the SDK?**

<details><summary>Answer</summary>

A no-op.

</details>

**8. Delta against cumulative?**

<details><summary>Answer</summary>

Per interval or since the start.

</details>

**9. What are semantic conventions?**

<details><summary>Answer</summary>

Common attribute names.

</details>

**10. How to connect logs and traces?**

<details><summary>Answer</summary>

`trace_id` and `span_id` in a record.

</details>

## Cheat sheet

```text
API (libraries) + SDK (application) + OTLP + Collector
resource = who; attributes = dimensions
OTLP: gRPC 4317, HTTP 4318
no SDK -> no-op
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [What is OpenTelemetry?](https://opentelemetry.io/docs/what-is-opentelemetry/)
- [OpenTelemetry Python](https://opentelemetry.io/docs/languages/python/)
- [OTLP specification](https://opentelemetry.io/docs/specs/otlp/)
- [Semantic conventions](https://opentelemetry.io/docs/specs/semconv/)
- [SDK environment variables](https://opentelemetry.io/docs/specs/otel/configuration/sdk-environment-variables/)
