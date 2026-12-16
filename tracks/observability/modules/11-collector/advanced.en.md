---
title: "OpenTelemetry Collector: advanced theory"
lang: en
track: observability
kind: module
doc: advanced
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry Collector: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Checking a configuration

`broken.yaml` refers to an undeclared processor:

```yaml
receivers:
  otlp:
    protocols:
      http:
exporters:
  debug:
service:
  pipelines:
    traces:
      receivers: [otlp]
      processors: [batch]
      exporters: [debug]
```

```bash
docker run --rm -v "$(pwd -W):/w" otel/opentelemetry-collector-contrib validate --config=/w/collector.yaml && echo "collector.yaml is valid"
docker run --rm -v "$(pwd -W):/w" otel/opentelemetry-collector-contrib validate --config=/w/broken.yaml 2>&1 || echo "exit code $?"
```

```text
collector.yaml is valid
Error: service::pipelines::traces: references processor "batch" which is not configured
exit code 1
```

## The order of processors

They run in the listed order: `memory_limiter` first, then filtering and removing data so as not to spend resources on the excess.

## Batching

The `batch` processor found in many examples is declared deprecated in version 0.167 (a warning is printed at start): batching is configured in the exporter's queue (`sending_queue`).

## Distributions

`core` contains the minimum, `contrib` many components. For production your own set is built with the `ocb` tool.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [OpenTelemetry Collector](https://opentelemetry.io/docs/collector/)
- [Collector configuration](https://opentelemetry.io/docs/collector/configuration/)
- [Collector deployment patterns](https://opentelemetry.io/docs/collector/deployment/)
- [opentelemetry-collector-contrib](https://github.com/open-telemetry/opentelemetry-collector-contrib)
