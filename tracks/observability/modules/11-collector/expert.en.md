---
title: "OpenTelemetry Collector: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry Collector: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Where to deploy

| Scheme | Plus | Minus |
|---|---|---|
| no Collector | simpler | settings in each application |
| agent (next to the application or on the node) | local receiving, node attributes | more instances |
| gateway (central) | common rules, tail sampling | a single point, must be scaled |

## Backpressure

Exporters have a queue and retries. If the backend is slower than the flow, the queue overflows and data is lost; watch the internal `otelcol_exporter_*` metrics.

## Several pipelines

Separate pipelines for traces, metrics and logs; one receiver can feed several. **Connectors** join pipelines, for example to make metrics out of spans.

## Reference

| Section | Examples |
|---|---|
| receivers | `otlp`, `prometheus`, `filelog`, `hostmetrics` |
| processors | `memory_limiter`, `attributes`, `filter`, `resource`, `tail_sampling` |
| exporters | `debug`, `otlp`, `otlphttp`, `prometheusremotewrite` |
| extensions | `health_check`, `pprof` |

| Command | Action |
|---|---|
| `validate --config=...` | check the configuration |
| `components` | a list of components |

## Gotchas

### Gotcha 1. A component declared but not in a pipeline

It does not work and there is no error.

### Gotcha 2. `localhost` in a container

A receiver on `localhost` is unreachable from outside; here `0.0.0.0` is set and the port is published only on `127.0.0.1` of the host.

### Gotcha 3. No `memory_limiter`

A burst of data kills the process by memory.

## Code review checklist

- [ ] `memory_limiter` is first
- [ ] Sensitive attributes are removed
- [ ] The configuration is checked with `validate` in CI
- [ ] The receiver is not open to the whole internet
- [ ] There are metrics of the Collector itself
- [ ] Queues and retries are configured

## Interview questions

**1. Why a Collector?**

<details><summary>Answer</summary>

One place of receiving, processing and sending.

</details>

**2. What is a pipeline made of?**

<details><summary>Answer</summary>

Receivers, processors, exporters.

</details>

**3. Agent against gateway?**

<details><summary>Answer</summary>

Next to the source against central.

</details>

**4. Trick: does a declared but not enabled component work?**

<details><summary>Answer</summary>

No.

</details>

**5. Where to do tail sampling?**

<details><summary>Answer</summary>

In a gateway.

</details>

**6. What does `memory_limiter` do?**

<details><summary>Answer</summary>

Rejects data when memory is short.

</details>

**7. How to remove secrets?**

<details><summary>Answer</summary>

Attribute processors.

</details>

**8. What is contrib?**

<details><summary>Answer</summary>

The extended distribution.

</details>

**9. What is a connector?**

<details><summary>Answer</summary>

The output of one pipeline and the input of another.

</details>

**10. How to notice losses?**

<details><summary>Answer</summary>

Internal exporter metrics.

</details>

## Cheat sheet

```text
receivers -> processors -> exporters, wired by service.pipelines
memory_limiter first; drop secrets early
validate --config in CI
agent (near) / gateway (central)
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [OpenTelemetry Collector](https://opentelemetry.io/docs/collector/)
- [Collector configuration](https://opentelemetry.io/docs/collector/configuration/)
- [Collector deployment patterns](https://opentelemetry.io/docs/collector/deployment/)
- [opentelemetry-collector-contrib](https://github.com/open-telemetry/opentelemetry-collector-contrib)
