---
title: "OpenTelemetry Collector"
lang: en
track: observability
kind: module
doc: overview
slug: 11-collector
part: 3
levels: [1, 2, 3, 4]
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# OpenTelemetry Collector

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The **Collector** receives telemetry, processes it and sends it on. The configuration is **receivers**, **processors**, **exporters** and the **pipelines** that connect them.

## Key ideas

- A pipeline of three kinds of components
- A declaration without a pipeline does nothing
- Filter and clean data here
- Memory is limited
- The configuration is checked

## Minimal example

```bash
docker run -d --rm --name learn-otelcol -p 127.0.0.1:14318:4318 -v "$(pwd -W)/collector.yaml:/etc/otelcol-contrib/config.yaml:ro" otel/opentelemetry-collector-contrib >/dev/null
sleep 3
python send.py
sleep 3
docker logs learn-otelcol 2>&1 | grep -E "^ +(Name +:|-> )"
docker stop learn-otelcol >/dev/null
```

```text
sent 2 spans
     -> telemetry.sdk.language: Str(python)
     -> telemetry.sdk.name: Str(opentelemetry)
     -> telemetry.sdk.version: Str(1.46.1)
     -> service.instance.id: Str(36344fce-3fb8-4090-bd43-9da730374e07)
     -> service.name: Str(shop)
    Name           : GET /orders
     -> url.path: Str(/orders)
```

## When you need this

- **Needed:** several services, common processing rules.
- **Possible without:** one experiment with one backend.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the configuration and a check in action |
| [2. Advanced](advanced.en.md) | validate, order, batching |
| [3. Expert](expert.en.md) | deployment schemes, queues, connectors |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: Kubernetes monitoring](../12-kubernetes-monitoring/overview.en.md)
- [Scaling and cost](../13-scaling-and-cost/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Track glossary](../../glossary.en.md)
