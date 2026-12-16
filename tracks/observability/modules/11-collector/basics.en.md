---
title: "OpenTelemetry Collector: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry Collector: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [OpenTelemetry](../08-opentelemetry/overview.en.md) · **Time:** ~2 h

The module is about pipelines, processing and deployment of the Collector. The output is copied from a run: `promtool` and `amtool` from the Prometheus 3.17 and Alertmanager 0.35 images, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Commands with `$(pwd -W)` are written for Git Bash; on Linux and macOS use `$(pwd)`.

## The configuration

`collector.yaml`:

```yaml
receivers:
  otlp:
    protocols:
      http:
        endpoint: 0.0.0.0:4318

processors:
  memory_limiter:
    check_interval: 1s
    limit_mib: 200
  filter/health:
    error_mode: ignore
    traces:
      span:
        - attributes["url.path"] == "/health"
  attributes/secrets:
    actions:
      - key: user.email
        action: delete

exporters:
  debug:
    verbosity: detailed

service:
  pipelines:
    traces:
      receivers: [otlp]
      processors: [memory_limiter, filter/health, attributes/secrets]
      exporters: [debug]
```

Receiving OTLP over HTTP, memory protection, dropping health check spans, removing email, printing to the log. A component is declared in its section and switched on only through `pipelines`.

## A check in action

`send.py` sends two spans:

```python
from opentelemetry.exporter.otlp.proto.http.trace_exporter import OTLPSpanExporter
from opentelemetry.sdk.resources import Resource
from opentelemetry.sdk.trace import TracerProvider
from opentelemetry.sdk.trace.export import BatchSpanProcessor

provider = TracerProvider(resource=Resource.create({"service.name": "shop"}))
provider.add_span_processor(BatchSpanProcessor(OTLPSpanExporter("http://127.0.0.1:14318/v1/traces")))
tracer = provider.get_tracer("demo")

with tracer.start_as_current_span("GET /orders", attributes={"url.path": "/orders", "user.email": "ann@example.com"}):
    pass
with tracer.start_as_current_span("GET /health", attributes={"url.path": "/health"}):
    pass
provider.shutdown()                      # flushes the batch
print("sent 2 spans")
```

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

One span reached the exporter: `/health` was filtered out and `user.email` removed.

## What to remember

- A pipeline of three kinds of components
- A declaration without a pipeline does nothing
- Filter and clean data here
- Memory is limited
- The configuration is checked

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [OpenTelemetry Collector](https://opentelemetry.io/docs/collector/)
- [Collector configuration](https://opentelemetry.io/docs/collector/configuration/)
- [Collector deployment patterns](https://opentelemetry.io/docs/collector/deployment/)
- [opentelemetry-collector-contrib](https://github.com/open-telemetry/opentelemetry-collector-contrib)
