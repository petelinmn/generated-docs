---
title: "OpenTelemetry: advanced theory"
lang: en
track: observability
kind: module
doc: advanced
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Logs and traces together

`correlation.py` adds the `trace_id` of the current span to each record (only its presence is printed):

```python
import json
import logging
import sys

from opentelemetry import trace
from opentelemetry.sdk.trace import TracerProvider


class TraceContext(logging.Filter):                 # adds the current ids to every record
    def filter(self, record):
        context = trace.get_current_span().get_span_context()
        record.trace_id = f"{context.trace_id:032x}" if context.is_valid else None
        return True


class Json(logging.Formatter):
    def format(self, record):
        return json.dumps({"level": record.levelname, "msg": record.getMessage(),
                           "has_trace_id": record.trace_id is not None})


handler = logging.StreamHandler(sys.stdout)
handler.addFilter(TraceContext())
handler.setFormatter(Json())
log = logging.getLogger("shop")
log.addHandler(handler)
log.setLevel(logging.INFO)

tracer = TracerProvider().get_tracer("shop")
log.info("started")
with tracer.start_as_current_span("charge"):
    log.info("charging the card")
```

```text
{"level": "INFO", "msg": "started", "has_trace_id": false}
{"level": "INFO", "msg": "charging the card", "has_trace_id": true}
```

## Configuration without code

| Variable | Purpose |
|---|---|
| `OTEL_SERVICE_NAME` | the service name |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | where to send |
| `OTEL_TRACES_SAMPLER`, `OTEL_TRACES_SAMPLER_ARG` | sampling |
| `OTEL_RESOURCE_ATTRIBUTES` | other resource attributes |

## Auto-instrumentation

Ready packages for web frameworks, HTTP and database clients create spans and metrics without code changes; business meaning is added by hand.

> ⚠️ Verify: the environment variables and auto-instrumentation were not run here.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [What is OpenTelemetry?](https://opentelemetry.io/docs/what-is-opentelemetry/)
- [OpenTelemetry Python](https://opentelemetry.io/docs/languages/python/)
- [OTLP specification](https://opentelemetry.io/docs/specs/otlp/)
- [Semantic conventions](https://opentelemetry.io/docs/specs/semconv/)
- [SDK environment variables](https://opentelemetry.io/docs/specs/otel/configuration/sdk-environment-variables/)
