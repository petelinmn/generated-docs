---
title: "Scaling and cost: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-16
---

# Scaling and cost: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Prometheus](../02-prometheus/overview.en.md), [Logs](../05-logging/overview.en.md) · **Time:** ~2 h

The module is about where the volumes come from and how to limit them. The output is copied from a run: `promtool` and `amtool` from the Prometheus 3.17 and Alertmanager 0.35 images, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Commands with `$(pwd -W)` are written for Git Bash; on Linux and macOS use `$(pwd)`.

## Cardinality

The same 30,000 requests with different sets of labels:

`cardinality.py`:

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

The number of series is the number of different combinations of values. `route` with a template added nothing, while `path` and `user_id` multiplied the series thousands of times.

## What to remember

- Labels set the cost
- Identifiers belong in logs and spans
- Interval and retention are direct levers
- Long-term storage is separate
- Costs must be visible

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Prometheus: Federation](https://prometheus.io/docs/prometheus/latest/federation/)
- [Thanos](https://thanos.io/tip/thanos/getting-started.md/)
- [Grafana Mimir](https://grafana.com/docs/mimir/latest/)
