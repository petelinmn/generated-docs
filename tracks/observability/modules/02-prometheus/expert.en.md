---
title: "Prometheus: expert"
lang: en
track: observability
kind: module
doc: expert
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Prometheus: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Prometheus is one process. The scrape manager polls targets on a schedule, parses the response and writes the values into the TSDB. Fresh data lives in the "head block" in memory and is protected by a write-ahead log (WAL); roughly every two hours the head is flushed into an immutable block on disk, and blocks are merged periodically (compaction). Queries read both the head and the blocks.

The rule manager evaluates groups with the given `interval`; a recording rule writes its result back into the TSDB, and alerting rules (see the alerting module) create alerts. Prometheus does not cluster: for fault tolerance two identical copies are run, for scale targets are sharded or remote write is used.

A value's timestamp is the moment of the scrape (not the application's event time). If a scrape fails, Prometheus records `up 0` and the metric's values for that interval are missing.

## Reference

### Configuration sections

| Section | Purpose |
|---|---|
| `global` | `scrape_interval`, `scrape_timeout`, `evaluation_interval`, `external_labels` |
| `scrape_configs` | jobs and targets |
| `rule_files` | rule files |
| `alerting` | Alertmanager addresses |
| `remote_write`, `remote_read` | external storage |
| `storage` | storage parameters |

### Job parameters

| Parameter | Meaning |
|---|---|
| `job_name` | the job's name (the `job` label) |
| `scrape_interval`, `scrape_timeout` | override the global ones |
| `metrics_path` | the path (`/metrics` by default) |
| `scheme` | `http` or `https` |
| `honor_labels` | whose labels win, the target's or Prometheus's |
| `static_configs`, `file_sd_configs`, `kubernetes_sd_configs` | where targets come from |
| `relabel_configs`, `metric_relabel_configs` | label transformation |
| `sample_limit`, `label_limit` | protection against cardinality explosion |

### Flags

| Flag | Purpose |
|---|---|
| `--config.file` | the configuration file |
| `--storage.tsdb.path` | the data directory |
| `--storage.tsdb.retention.time` | retention (15d by default) |
| `--storage.tsdb.retention.size` | size limit |
| `--web.enable-lifecycle` | enables `/-/reload` and `/-/quit` |
| `--web.enable-remote-write-receiver` | accept remote write |

## Gotchas

### A configuration with an error is not applied

```console
$ promtool check config prometheus.yml
Checking prometheus.yml
  FAILED: "/etc/prometheus/rules.yml" does not point to an existing file

$ promtool check config prom2c.yml            # after fixing the path
Checking prom2c.yml
  SUCCESS: 1 rule files found
 SUCCESS: prom2c.yml is valid prometheus config file syntax

$ promtool check rules bad.yml                # a broken expression
Checking bad.yml
  FAILED:
bad.yml: 5:11: group "x", rule 1, "bad": could not parse expression: 1:18: parse error: unclosed left parenthesis
```

A wrong path to a rules file makes the configuration invalid. At startup Prometheus does not start; on `reload` it keeps the old configuration and logs the error. Check with `promtool` before applying.

### A label is dropped but the series remain

`metric_relabel_configs` with `drop` removes a series completely, while `labeldrop` removes only a label. If two series coincide after a label is removed, the values are mixed and the result is meaningless.

### The Pushgateway does not forget

```console
$ curl -s -X PUT --data-binary @metrics.txt http://pushgateway:9091/metrics/job/nightly_backup
$ curl -s http://pushgateway:9091/metrics | grep ^backup
backup_last_success_timestamp_seconds{instance="",job="nightly_backup"} 1.797326e+09
```

The value stays until it is deleted (`DELETE`). If a job stopped working, the gateway keeps serving the old success time, so alerts for "no success for a long time" must be built on the timestamp value.

### A histogram and bucket boundaries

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

If bucket boundaries are poorly chosen (all values in one bucket), quantiles are approximate: Prometheus interpolates linearly inside a bucket.

### Scrape interval and the `rate` window

The window in `rate(metric[w])` must contain at least two points: a rule of thumb is at least four scrape intervals. With a 2-second scrape the window `[10s]` is fine, while `[1s]` returns nothing.

## Trade-offs and alternatives

| Solution | Plus | Minus |
|---|---|---|
| A single Prometheus | simple, fast | one node, limited retention |
| Two copies | fault tolerance | duplicated data |
| Remote write (Mimir, Thanos, VictoriaMetrics) | long storage, scale | an extra system |
| Push (OTLP, StatsD) instead of pull | fits closed networks | less control over availability |
| An agent (Grafana Agent, OpenTelemetry Collector) | collect and ship outside the server | one more link |

## Interview questions

**1. How does Prometheus get metrics?**

<details><summary>Answer</summary>

It polls targets over HTTP (`/metrics`) on a schedule (pull).

</details>

**2. How does `relabel_configs` differ from `metric_relabel_configs`?**

<details><summary>Answer</summary>

The first changes the target's labels before the scrape (choosing targets, the address); the second changes labels and the values themselves after the scrape (metrics can be dropped).

</details>

**3. What is a recording rule and why use it?**

<details><summary>Answer</summary>

It computes a query in advance and stores the result as a new series: it speeds up dashboards and alerts.

</details>

**4. What is the Pushgateway for and what is the risk?**

<details><summary>Answer</summary>

For short jobs. The risk: data does not disappear by itself, and `up` reflects the gateway's availability.

</details>

**5. How is data stored?**

<details><summary>Answer</summary>

In a local TSDB: fresh data in memory with a WAL, then blocks on disk; retention is 15 days by default.

</details>

**6. How do you apply a changed configuration without a restart?**

<details><summary>Answer</summary>

`POST /-/reload` (with `--web.enable-lifecycle`) or SIGHUP.

</details>

**7. How do you compute the 90th percentile of latency?**

<details><summary>Answer</summary>

`histogram_quantile(0.9, sum by (le) (rate(..._bucket[5m])))`.

</details>

**8. Gotcha: a target shows `up 1` but there is no data. Why?**

<details><summary>Answer</summary>

The metrics may have been dropped by `metric_relabel_configs`, or the application does not expose the needed series; `up` says only that the scrape succeeded.

</details>

**9. How do you scale Prometheus?**

<details><summary>Answer</summary>

Shard targets across several servers and combine results (federation, remote write into Mimir/Thanos/VictoriaMetrics).

</details>

**10. What does `honor_labels` do?**

<details><summary>Answer</summary>

It decides whose labels win in a conflict: the target's (`true`) or Prometheus's own (`false`).

</details>

**11. What is `sample_limit` for?**

<details><summary>Answer</summary>

It limits the number of samples from a target: protection against cardinality explosion.

</details>

**12. What is `file_sd_configs`?**

<details><summary>Answer</summary>

Target discovery from JSON or YAML files that are re-read when they change.

</details>

## Cheat sheet

```bash
promtool check config prometheus.yml
promtool check rules rules.yml
curl -X POST localhost:9090/-/reload
curl localhost:9090/api/v1/targets
curl 'localhost:9090/api/v1/query?query=up'
```

## Related materials

- [Quiz](quiz.en.md)
- [01 · Observability fundamentals](../01-fundamentals/expert.en.md)

## Sources

- [Prometheus: Command-line flags](https://prometheus.io/docs/prometheus/latest/command-line/prometheus/)
- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Configuration](https://prometheus.io/docs/prometheus/latest/configuration/configuration/)
- [Prometheus: Federation](https://prometheus.io/docs/prometheus/latest/federation/)
