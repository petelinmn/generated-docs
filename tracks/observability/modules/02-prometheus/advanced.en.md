---
title: "Prometheus: advanced"
lang: en
track: observability
kind: module
doc: advanced
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Prometheus: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Relabeling

Relabeling works in two places:

| Where | When | What for |
|---|---|---|
| `relabel_configs` | before the scrape, on the target's labels | choose targets, rename labels, change the address |
| `metric_relabel_configs` | after the scrape, on each sample | drop metrics, remove labels |

In the example `metric_relabel_configs` with `action: drop` removes the series `http_request_duration_seconds_sum`:

```console
$ # 90th percentile of latency from histogram buckets
$ curl -s localhost:9090/api/v1/query --data-urlencode 'query=histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))'
... "value":[...,"0.5"]
$ # the dropped series is really gone
$ curl -s localhost:9090/api/v1/query --data-urlencode 'query=http_request_duration_seconds_sum'
... "result":[]
```

The series is gone from the database although the target exposes it. The main actions: `keep`, `drop`, `replace`, `labelmap`, `labeldrop`, `labelkeep`.

## Service discovery

A static list is inconvenient where instances come and go. Prometheus can find targets through Kubernetes, Consul, DNS, clouds and files (`file_sd`). The targets file is re-read on change; this is the simplest way to plug in your own system (a script or a configuration manager generates the JSON).

## Recording rules

A heavy query that many dashboards need is computed in advance:

```yaml
groups:
  - name: demo
    interval: 2s
    rules:
      - record: job:http_requests:rate10s     # the name follows level:metric:operations
        expr: sum by (job) (rate(http_requests_total[10s]))
```

- The result is a new series `job:http_requests:rate10s`. The name is conventionally built as `level:metric:operations`.
- `interval` is how often the group is evaluated.
- Rules are checked with `promtool check rules` (see above).

## Histograms

```text
# HELP http_request_duration_seconds Request latency.
# TYPE http_request_duration_seconds histogram
http_request_duration_seconds_bucket{le="0.1"} 6
http_request_duration_seconds_bucket{le="0.5"} 9
http_request_duration_seconds_bucket{le="1"} 10
http_request_duration_seconds_bucket{le="+Inf"} 10
http_request_duration_seconds_sum 2.5
http_request_duration_seconds_count 10
```

A histogram stores cumulative counters per bucket (`le` means "less than or equal"), a sum and a count. A quantile is computed by the `histogram_quantile` query from the growth rate of the buckets; for the example data the 90th percentile is 0.5 s, because the ninth of ten values falls into the bucket up to 0.5 s. Accuracy depends on the bucket boundaries: choose them around the target latency.

## Pushgateway

```console
$ curl -s -X PUT --data-binary @metrics.txt http://pushgateway:9091/metrics/job/nightly_backup
$ curl -s http://pushgateway:9091/metrics | grep ^backup
backup_last_success_timestamp_seconds{instance="",job="nightly_backup"} 1.797326e+09
```

The Pushgateway keeps the last pushed value and serves it to Prometheus. It suits jobs that finish before they can be scraped (backups, migrations). It is not used for long-running services: data does not disappear by itself, and `up` shows the gateway's availability, not the job's.

## Operations

```console
$ curl -s localhost:9090/api/v1/status/flags | jq -c '.data | {retention: ."storage.tsdb.retention.time", path: ."storage.tsdb.path", lifecycle: ."web.enable-lifecycle"}'
{"retention":"15d","path":"/prometheus","lifecycle":"true"}
$ curl -s -X POST localhost:9090/-/reload -w '%{http_code}\n'      # needs --web.enable-lifecycle
200
$ curl -s localhost:9090/-/healthy
Prometheus Server is Healthy.
$ curl -s localhost:9090/-/ready
Prometheus Server is Ready.
```

- The default retention is 15 days (`--storage.tsdb.retention.time`), data lives in `--storage.tsdb.path`.
- `POST /-/reload` re-reads the configuration without a restart if `--web.enable-lifecycle` is enabled.
- `/-/healthy` and `/-/ready` are for Kubernetes probes and load balancers.

## Best practices

- One job per kind of target; set shared labels through `external_labels` and discovery.
- Drop unneeded metrics with `metric_relabel_configs` instead of keeping them "just in case".
- Use remote write for long-term storage.
- Keep the configuration in Git and check it with `promtool` in CI.

## Related materials

- [Expert](expert.en.md)
- [01 · Observability fundamentals](../01-fundamentals/advanced.en.md)

## Sources

- [Prometheus: relabel_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#relabel_config)
- [Prometheus: Recording rules](https://prometheus.io/docs/prometheus/latest/configuration/recording_rules/)
- [Prometheus: Histograms and summaries](https://prometheus.io/docs/practices/histograms/)
- [Pushgateway](https://github.com/prometheus/pushgateway)
- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
