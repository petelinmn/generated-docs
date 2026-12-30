---
title: "OpenTelemetry"
lang: en
track: observability
kind: module
doc: overview
slug: 08-opentelemetry
part: 2
levels: [1, 2, 3, 4]
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# OpenTelemetry

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**OpenTelemetry** is one set of APIs, SDKs and the **OTLP** protocol for traces, metrics and logs. Libraries depend on the API only, an application plugs in the SDK and an exporter, and the backend can be changed without rewriting code.

## Key ideas

- The API is separate from the SDK
- A resource names the source
- OTLP is the common protocol
- Conventions make data comparable
- The backend is replaceable

## Minimal example

```python
from opentelemetry.sdk.metrics import MeterProvider
from opentelemetry.sdk.metrics.export import InMemoryMetricReader
from opentelemetry.sdk.metrics.view import ExplicitBucketHistogramAggregation, View
from opentelemetry.sdk.resources import Resource

reader = InMemoryMetricReader()
provider = MeterProvider(
    resource=Resource.create({"service.name": "checkout", "service.version": "1.4.0"}),
    metric_readers=[reader],
    views=[View(instrument_name="http.server.request.duration",
                aggregation=ExplicitBucketHistogramAggregation([0.1, 0.5, 1.0]))])

meter = provider.get_meter("checkout")
orders = meter.create_counter("shop.orders", unit="{order}")
duration = meter.create_histogram("http.server.request.duration", unit="s")

orders.add(1, {"status": "paid"})
orders.add(2, {"status": "paid"})
orders.add(1, {"status": "failed"})
for seconds in (0.05, 0.3, 0.4, 2.0):
    duration.record(seconds, {"http.request.method": "POST"})

data = reader.get_metrics_data().resource_metrics[0]
print("service:", data.resource.attributes["service.name"], data.resource.attributes["service.version"])
for metric in data.scope_metrics[0].metrics:
    for point in metric.data.data_points:
        if hasattr(point, "value"):
            print(metric.name, dict(point.attributes), point.value)
        else:
            print(metric.name, "count", point.count, "bounds", list(point.explicit_bounds),
                  "buckets", list(point.bucket_counts))
```

```text
service: checkout 1.4.0
shop.orders {'status': 'paid'} 3
shop.orders {'status': 'failed'} 1
http.server.request.duration count 4 bounds [0.1, 0.5, 1.0] buckets [1, 2, 0, 1]
```

## When you need this

- **A new service:** instrument through OpenTelemetry.
- **A working Prometheus client:** it can stay, moving is not required.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | metrics, resource, view, no-op |
| [2. Advanced](advanced.en.md) | correlation, configuration |
| [3. Expert](expert.en.md) | OTLP, temporality, conventions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: instrumenting](../09-instrumenting-applications/overview.en.md)
- [OpenTelemetry Collector](../11-collector/overview.en.md)
- [Track glossary](../../glossary.en.md)
