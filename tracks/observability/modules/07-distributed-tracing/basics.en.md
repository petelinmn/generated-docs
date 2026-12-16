---
title: "Distributed tracing: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Distributed tracing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Observability fundamentals](../01-fundamentals/overview.en.md) · **Time:** ~2 h

The module is about spans, context propagation and sampling. The output is copied from a run: `promtool` and `amtool` from the Prometheus 3.17 and Alertmanager 0.35 images, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Commands with `$(pwd -W)` are written for Git Bash; on Linux and macOS use `$(pwd)`.

## Spans and context

Two "services" in one script: the second gets only headers, as over a network.

`tracing.py`:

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

- `traceparent` is `version-trace_id-span_id-flags`.
- All spans of one trace have a common `trace_id`, and the parent sets the tree.
- The `ERROR` status is set explicitly; `UNSET` is an ordinary successful end.

## What to remember

- A trace is a tree of spans
- The context is in `traceparent`
- The sampling decision is consistent
- Low-cardinality names
- `trace_id` links signals

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [OpenTelemetry: Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [OpenTelemetry: Context propagation](https://opentelemetry.io/docs/concepts/context-propagation/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [OpenTelemetry: Sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Grafana Tempo](https://grafana.com/docs/tempo/latest/)
