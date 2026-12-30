---
title: "Distributed tracing"
lang: en
track: observability
kind: module
doc: overview
slug: 07-distributed-tracing
part: 2
levels: [1, 2, 3, 4]
tags: [observability, tracing, spans, context-propagation, sampling]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Distributed tracing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **trace** is the path of one request through services, assembled from **spans** with a common `trace_id`. The context travels between processes in the `traceparent` header, and **sampling** decides which traces to keep.

## Key ideas

- A trace is a tree of spans
- The context is in `traceparent`
- The sampling decision is consistent
- Low-cardinality names
- `trace_id` links signals

## Minimal example

```python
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
```

```text
traceparent: 00-cd613e30d8f16adf91b7584a2265b1f5-1e2feb89414c343c-01
POST /orders [SERVER] UNSET trace=cd613e30d8f16adf91b7584a2265b1f5
  call payment [CLIENT] UNSET trace=cd613e30d8f16adf91b7584a2265b1f5
    POST /pay [SERVER] ERROR trace=cd613e30d8f16adf91b7584a2265b1f5
```

## When you need this

- **Needed:** several services and unclear delays.
- **Less useful:** one monolith without external calls.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | spans, the tree, `traceparent` |
| [2. Advanced](advanced.en.md) | sampling, attributes |
| [3. Expert](expert.en.md) | context boundaries, storages, linking signals |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: OpenTelemetry](../08-opentelemetry/overview.en.md)
- [Logs](../05-logging/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [gRPC: metadata](../../../grpc-and-protobuf/overview.en.md)
- [Track glossary](../../glossary.en.md)
