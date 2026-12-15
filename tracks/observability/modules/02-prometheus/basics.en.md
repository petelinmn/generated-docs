---
title: "Prometheus: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Prometheus: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Prometheus 3.17.0, `promtool` 3.17.0, the Pushgateway and `node_exporter` from the official Docker images. The targets are small HTTP servers in Python.

## Configuration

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

- `global.scrape_interval` is how often to poll targets (1 minute by default; 2 s in the example so data appears quickly).
- `scrape_configs` is a list of jobs (`job_name`), each with its own targets.
- `static_configs` has targets right in the file; `file_sd_configs` reads them from a file that can be changed without a restart.
- `rule_files` are files with rules.

The targets file:

```json
[{"targets": ["learn-exp:8000"], "labels": {"team": "shop", "env": "dev"}}]
```

Labels from the file (`team`, `env`) are attached to all series of that target.

## Checking before start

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

`promtool check config` checks the syntax and that rule files exist; `promtool check rules` checks the expressions in rules.

## Target state

```console
$ curl -s localhost:9090/api/v1/targets | jq -c '.data.activeTargets[] | [.labels, .health]'
[{"env":"dev","instance":"learn-exp:8000","job":"file-sd","team":"shop"},"up"]
[{"instance":"learn-exp2:8001","job":"hist"},"up"]
$ curl -s localhost:9090/api/v1/label/job/values
{"status":"success","data":["file-sd","hist"]}
$ curl -s localhost:9090/api/v1/status/buildinfo | jq -r .data.version
3.17.0
```

- `targets` shows each target with labels and health (`up` or `down`, with `lastError` on failure).
- The `job` and `instance` labels are added by Prometheus; the rest came from configuration.
- The web interface usually shows the same information (the Status → Targets page).

## Exporters

If an application cannot expose metrics itself, an exporter is installed: a separate process that translates a system's data into the Prometheus format. `node_exporter` exposes machine metrics: `node_cpu_seconds_total` (a counter), `node_memory_MemAvailable_bytes` and `node_filesystem_avail_bytes` (gauges). Exporters exist for databases, brokers and hardware.

## Beginner mistakes

- ❌ Not checking the configuration before a restart → ✅ `promtool check config`.
- ❌ Expecting a file change to apply by itself → ✅ reload the configuration (`/-/reload` or SIGHUP); the `file_sd` targets file is picked up automatically.
- ❌ Taking a target's availability for service health → ✅ look at RED metrics (see [01 · Fundamentals](../01-fundamentals/advanced.en.md)).

## Related materials

- [Advanced](advanced.en.md)
- [01 · Observability fundamentals](../01-fundamentals/basics.en.md)

## Sources

- [Prometheus: Configuration](https://prometheus.io/docs/prometheus/latest/configuration/configuration/)
- [Prometheus: Getting started](https://prometheus.io/docs/prometheus/latest/getting_started/)
- [Prometheus: HTTP API](https://prometheus.io/docs/prometheus/latest/querying/api/)
- [Node exporter](https://prometheus.io/docs/guides/node-exporter/)
