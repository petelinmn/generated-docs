---
title: "Scaling and cost: advanced theory"
lang: en
track: observability
kind: module
doc: advanced
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-16
---

# Scaling and cost: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Estimating the volume

`storage.py`:

```python
series, interval, retention_days, bytes_per_sample = 500_000, 15, 30, 1.5

samples_per_second = series / interval
total = samples_per_second * 86_400 * retention_days * bytes_per_sample
print(f"{samples_per_second:,.0f} samples/s")
print(f"{total / 1024**3:,.0f} GiB for {retention_days} days")

logs_gb_per_day, compression = 200, 10
print(f"logs: {logs_gb_per_day * retention_days / compression:,.0f} GB stored for {retention_days} days")
```

```text
33,333 samples/s
121 GiB for 30 days
logs: 600 GB stored for 30 days
```

The Prometheus documentation names 1–2 bytes per sample; the real figure depends on the data.

## How to reduce costs

| Signal | Levers |
|---|---|
| metrics | remove labels, `metric_relabel_configs`, scrape less often, recording rules |
| logs | levels, sampling repeats, fewer indexed labels, retention |
| traces | head or tail sampling |

## Finding the culprits

The TSDB Status page of Prometheus shows the metrics and labels with the most series.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Prometheus: Federation](https://prometheus.io/docs/prometheus/latest/federation/)
- [Thanos](https://thanos.io/tip/thanos/getting-started.md/)
- [Grafana Mimir](https://grafana.com/docs/mimir/latest/)
