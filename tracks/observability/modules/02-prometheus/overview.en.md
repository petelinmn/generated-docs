---
title: "Prometheus"
lang: en
track: observability
kind: module
doc: overview
slug: 02-prometheus
part: 1
levels: [1, 2, 3, 4]
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-30
---

# Prometheus

🌐 [Русский](overview.ru.md) · **English**

> Module: how Prometheus works: scraping metrics, storage, configuration, exporters and rules.

## In a nutshell

Prometheus is a monitoring system with a time-series database (TSDB). On a schedule it **polls** targets over HTTP (`/metrics`), stores the values, evaluates rules and answers queries in the PromQL language. Targets are found through configuration or service discovery mechanisms. Application metrics are exposed by applications themselves or by exporters (`node_exporter` for a machine).

## Key ideas

- Configuration is one YAML file: `global`, `scrape_configs`, `rule_files`, `alerting`.
- A series is defined by the metric name and labels; `job` and `instance` are added.
- Targets come from `static_configs`, a file (`file_sd_configs`) or service discovery (Kubernetes, Consul and others).
- `relabel_configs` change targets before the scrape, `metric_relabel_configs` change metrics after it (you can drop what is unneeded).
- Recording rules precompute heavy queries and store the result as a new series.
- Short jobs have the Pushgateway; machines have `node_exporter`.
- Data is stored locally, with a default retention of 15 days.

## Minimal example

```yaml
# prometheus.yml
global:
  scrape_interval: 2s            # how often to scrape (15s by default)
rule_files:
  - /etc/prometheus/rules.yml
scrape_configs:
  - job_name: file-sd            # targets come from a file that can change at runtime
    file_sd_configs:
      - files: ["/etc/prometheus/targets.json"]
  - job_name: hist
    static_configs:
      - targets: ["learn-exp2:8001"]
    metric_relabel_configs:      # applied to scraped samples: drop one metric
      - source_labels: [__name__]
        regex: "http_request_duration_seconds_sum"
        action: drop
```

## When to use it and when not

| Task | Choice |
|---|---|
| Metrics of services and infrastructure | Prometheus |
| Long-term storage and many clusters | Prometheus + remote write (Mimir, Thanos, VictoriaMetrics) |
| Detailed events and full-text search | logs (Loki, OpenSearch) |
| Business reports and exact accounting | a database, not Prometheus |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | configuration, targets, checking, exporters |
| [2. Advanced](advanced.en.md) | relabeling, service discovery, recording rules, Pushgateway, histograms |
| [3. Expert](expert.en.md) | reference, storage, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn observability 02-prometheus level 5` |
| 6. Tests | not generated yet — `/learn observability 02-prometheus level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Earlier: [01 · Observability fundamentals](../01-fundamentals/overview.en.md)
- Track: [Observability](../../overview.en.md)
- Environment: [Docker](../../../docker/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md)
- Next: [03 · PromQL](../03-promql/overview.en.md)
