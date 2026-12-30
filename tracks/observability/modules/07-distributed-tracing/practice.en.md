---
title: "Practicum: Distributed tracing"
lang: en
track: observability
kind: module
doc: practice
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Practicum: Distributed tracing

🌐 [Русский](practice.ru.md) · **English**

A trace of two "services" in one script: spans and context propagation through headers. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install -q "opentelemetry-sdk==1.46.*"
```

## Part 1. Spans and context

`tracing.py`:

```bash
cat > tracing.py <<'EOF'
from opentelemetry import trace
from opentelemetry.propagate import extract, inject
from opentelemetry.sdk.trace import TracerProvider
from opentelemetry.sdk.trace.export import SimpleSpanProcessor
from opentelemetry.sdk.trace.export.in_memory_span_exporter import InMemorySpanExporter
from opentelemetry.sdk.trace.id_generator import IdGenerator
from opentelemetry.trace import SpanKind, Status, StatusCode
import random


class SeededIds(IdGenerator):                      # repeatable ids, only for the example
    def __init__(self):
        self.random = random.Random(1)

    def generate_span_id(self):
        return self.random.getrandbits(64)

    def generate_trace_id(self):
        return self.random.getrandbits(128)


exporter = InMemorySpanExporter()
provider = TracerProvider(id_generator=SeededIds())
provider.add_span_processor(SimpleSpanProcessor(exporter))
tracer = provider.get_tracer("shop")


def payment_service(headers):                      # "another process": only headers arrive
    context = extract(headers)
    with tracer.start_as_current_span("POST /pay", context=context, kind=SpanKind.SERVER) as span:
        span.set_attribute("payment.method", "card")
        span.set_status(Status(StatusCode.ERROR, "card declined"))


with tracer.start_as_current_span("POST /orders", kind=SpanKind.SERVER):
    with tracer.start_as_current_span("call payment", kind=SpanKind.CLIENT):
        headers = {}
        inject(headers)
        print("traceparent:", headers["traceparent"])
        payment_service(headers)

spans = {s.context.span_id: s for s in exporter.get_finished_spans()}
def show(parent=None, depth=0):
    for s in spans.values():
        if (s.parent.span_id if s.parent else None) == parent:
            print("  " * depth + f"{s.name} [{s.kind.name}] {s.status.status_code.name} trace={s.context.trace_id:032x}"[:90])
            show(s.context.span_id, depth + 1)
show()
EOF
```

```bash
python tracing.py
```

```text
traceparent: 00-cd613e30d8f16adf91b7584a2265b1f5-1e2feb89414c343c-01
POST /orders [SERVER] UNSET trace=cd613e30d8f16adf91b7584a2265b1f5
  call payment [CLIENT] UNSET trace=cd613e30d8f16adf91b7584a2265b1f5
    POST /pay [SERVER] ERROR trace=cd613e30d8f16adf91b7584a2265b1f5
```

**Check:** All spans share one `trace`: the context travelled in the `traceparent` header.

## Cleaning up

```bash
deactivate
cd .. && rm -r obs-practice
```

## Related materials

- [Distributed tracing](overview.en.md)
