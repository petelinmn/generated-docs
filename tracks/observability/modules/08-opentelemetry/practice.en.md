---
title: "Practicum: OpenTelemetry"
lang: en
track: observability
kind: module
doc: practice
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Practicum: OpenTelemetry

🌐 [Русский](practice.ru.md) · **English**

Metrics through the OpenTelemetry SDK and how a library behaves when no SDK is set up. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install -q "opentelemetry-sdk==1.46.*"
```

## Part 1. Metrics with the SDK

`metrics.py`:

```bash
cat > metrics.py <<'EOF'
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
EOF
```

```bash
python metrics.py
```

```text
service: checkout 1.4.0
shop.orders {'status': 'paid'} 3
shop.orders {'status': 'failed'} 1
http.server.request.duration count 4 bounds [0.1, 0.5, 1.0] buckets [1, 2, 0, 1]
```

**Check:** Values are grouped by attributes, the histogram by the given bounds.

## Part 2. API only

`api_only.py`:

```bash
cat > api_only.py <<'EOF'
from opentelemetry import trace

tracer = trace.get_tracer("library")                # a library depends only on the API
with tracer.start_as_current_span("work") as span:
    print(type(span).__name__, span.get_span_context().is_valid, span.is_recording())
EOF
```

```bash
python api_only.py
```

```text
NonRecordingSpan False False
```

**Check:** Without an SDK the span records nothing and costs almost nothing.

## Cleaning up

```bash
deactivate
cd .. && rm -r obs-practice
```

## Related materials

- [OpenTelemetry](overview.en.md)
