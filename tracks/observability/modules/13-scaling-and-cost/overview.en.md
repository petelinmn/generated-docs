---
title: "Scaling and cost"
lang: en
track: observability
kind: module
doc: overview
slug: 13-scaling-and-cost
part: 3
levels: [1, 2, 3, 4]
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-30
---

# Scaling and cost

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The cost of metrics is set by **cardinality** (the number of series), of logs by volume and indexing, of traces by the share kept. Long-term storage is moved to systems like Thanos and Mimir.

## Key ideas

- Labels set the cost
- Identifiers belong in logs and spans
- Interval and retention are direct levers
- Long-term storage is separate
- Costs must be visible

## Minimal example

```python
from prometheus_client import CollectorRegistry, Counter, generate_latest


def series(label_names, rows):
    registry = CollectorRegistry()
    counter = Counter("http_requests", "Requests", label_names, registry=registry)
    for row in rows:
        counter.labels(*[row[name] for name in label_names]).inc()
    text = generate_latest(registry).decode()
    return sum(line.startswith("http_requests_total") for line in text.splitlines())


rows = [{"method": ("GET", "POST")[i % 2], "status": ("200", "404", "500")[i % 3],
         "user_id": str(i % 5000), "path": f"/orders/{i % 2000}", "route": "/orders/{id}"}
        for i in range(30_000)]

for labels in (["method"], ["method", "status"], ["method", "status", "route"],
               ["method", "status", "path"], ["method", "status", "user_id"]):
    print(f"{'+'.join(labels):26}{series(labels, rows):6} series")
```

```text
method                         2 series
method+status                  6 series
method+status+route            6 series
method+status+path          6000 series
method+status+user_id      15000 series
```

## When you need this

- **Count in advance:** before a new label and a new source.
- **Do not save:** on data without which an incident cannot be investigated.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | cardinality by example |
| [2. Advanced](advanced.en.md) | volume and levers |
| [3. Expert](expert.en.md) | long-term storage, scale |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: profiling](../14-profiling/overview.en.md)
- [Tracing: sampling](../07-distributed-tracing/overview.en.md)
- [Architecture and system design](../../../system-design/overview.en.md)
- [Cloud](../../../cloud/overview.en.md)
- [Track glossary](../../glossary.en.md)
