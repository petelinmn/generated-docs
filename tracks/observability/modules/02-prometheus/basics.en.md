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
updated: 2026-12-24
---

# Prometheus: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

[Module 01](../01-fundamentals/basics.en.md) showed the three signals and the metrics format; Prometheus is the system that collects and stores metrics. By the end of the module the reader can:

- describe the model “Prometheus polls targets itself” and write a configuration with jobs and targets;
- check the configuration and rules before starting with `promtool`;
- read the state of targets and add targets without a restart;
- understand when an exporter is needed.

## The model: a rounds-man with a logbook

**Prometheus** is a rounds-man: on a schedule (`scrape_interval`) it visits each **target** at the address `/metrics`, reads the metrics text and writes the values together with a timestamp into its time-series database. Targets are grouped into **jobs**; to each series Prometheus itself adds the labels `job` and `instance`. Where the list of targets comes from: the configuration (`static_configs`), a file (`file_sd_configs`), the API of Kubernetes or a cloud (**service discovery**). The series `up` is the target's own health flag (1 or 0). **Relabeling** changes target labels before polling, and `metric_relabel_configs` changes labels and series names after. An application that cannot give out metrics is connected through an **exporter** — a separate process translating system data into the Prometheus format (`node_exporter` — machine metrics).

```mermaid
flowchart LR
  SD["target discovery<br/>(config, file, Kubernetes)"] --> P["Prometheus<br/>polls /metrics"]
  A["service"] -->|/metrics| P
  X["exporter<br/>(node_exporter)"] -->|/metrics| P
  P --> DB[("time-series database")]
  P -->|up| H["target health"]
```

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

## A scenario: new targets without a restart, labels and dropping unneeded series

Two instances of a service work in the containers `learn-obs-a` and `learn-obs-b`. Prometheus is configured with two jobs: `workers` reads targets from the file `targets.json` (with the labels `team`), `lean` polls one instance directly and drops the series `job_duration_seconds_sum` and `_created`. First the file has one target; then a second is added to the file, and then the second instance is stopped. The state of targets is read from the HTTP API `/api/v1/targets`. The parameter `refresh_interval: 2s` makes Prometheus re-read the file every two seconds: on real servers file changes are usually picked up at once, but for checking in containers on Windows periodic reading is more reliable.

`app.py`:

```python
import os
import time
from prometheus_client import Counter, Histogram, start_http_server

JOBS = Counter("jobs_processed", "Jobs processed.")
LAT = Histogram("job_duration_seconds", "Job duration.", buckets=(0.1, 1.0))
JOBS.inc(int(os.environ.get("JOBS", "5")))
for _ in range(3):
    LAT.observe(0.2)
start_http_server(8000)
while True:
    time.sleep(1)
```

`prometheus.yml`:

```yaml
global:
  scrape_interval: 1s
scrape_configs:
  - job_name: workers
    file_sd_configs:
      - files: ["/targets/targets.json"]
        refresh_interval: 2s
  - job_name: lean
    static_configs:
      - targets: ["learn-obs-a:8000"]
    metric_relabel_configs:
      - source_labels: [__name__]
        regex: "job_duration_seconds_(sum|created)"
        action: drop
```

`queries.py`:

```python
import sys
import time
import requests

API = "http://learn-obs-prom:9090/api/v1"

def targets():
    rows = requests.get(f"{API}/targets", timeout=5).json()["data"]["activeTargets"]
    return sorted((r["scrapePool"], r["labels"]["instance"], r["labels"].get("team", "-"), r["health"])
                  for r in rows)

def query(expr):
    return requests.get(f"{API}/query", params={"query": expr}, timeout=5).json()["data"]["result"]

phase = sys.argv[1]
if phase == "first":
    for _ in range(30):
        try:
            if any(h == "up" for *_, h in targets()):
                break
        except requests.RequestException:
            pass
        time.sleep(1)
time.sleep(4)
print(f"--- {phase} ---")
for pool, instance, team, health in targets():
    print(f"{pool:8} {instance:18} team={team:8} {health}")
if phase == "first":
    names = sorted({r["metric"]["__name__"] for r in query('{job="lean"}')} - {"up"})
    print("series kept for job lean:", [n for n in names if n.startswith("job_")])
    names = sorted({r["metric"]["__name__"] for r in query('{job="workers"}')} - {"up"})
    print("series kept for job workers:", [n for n in names if n.startswith("job_")])
```

```console
mkdir targets
echo '[{"targets": ["learn-obs-a:8000"], "labels": {"team": "shop"}}]' > targets/targets.json
docker network create learn-obsnet
docker run -d --name learn-obs-a --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python app.py
docker run -d --name learn-obs-b --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python app.py
docker run -d --name learn-obs-prom --network learn-obsnet \
  -v "$PWD/prometheus.yml:/etc/prometheus/prometheus.yml:ro" -v "$PWD/targets:/targets" prom/prometheus:v3.17.0
docker run --rm --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python queries.py first
# add the second instance to the target file: no restart of Prometheus
echo '[{"targets": ["learn-obs-a:8000"], "labels": {"team": "shop"}}, {"targets": ["learn-obs-b:8000"], "labels": {"team": "billing"}}]' > targets/targets.json
docker run --rm --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python queries.py added
# stop the second instance
docker stop learn-obs-b
docker run --rm --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python queries.py stopped
# cleanup
docker rm -f learn-obs-a learn-obs-b learn-obs-prom
docker network rm learn-obsnet
```

```text
--- first ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
series kept for job lean: ['job_duration_seconds_bucket', 'job_duration_seconds_count']
series kept for job workers: ['job_duration_seconds_bucket', 'job_duration_seconds_count', 'job_duration_seconds_created', 'job_duration_seconds_sum']
--- added ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
workers  learn-obs-b:8000   team=billing  up
--- stopped ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
workers  learn-obs-b:8000   team=billing  down
```

### Walkthrough

- The job `workers` gave the target the label `team=shop` from the file, and `lean` got no label: target labels are set in the configuration and go to all series of the target, which later allows grouping queries by teams.
- The filter `metric_relabel_configs` worked after the poll: `lean` kept `_bucket` and `_count`, `workers` all four series of the histogram. Dropping unneeded series reduces memory use ([module 13](../13-scaling-and-cost/overview.en.md)); dropping must take queries into account (without `_sum` the average cannot be computed).
- After the second target was added to the file Prometheus started polling `learn-obs-b:8000` (`team=billing`, `up`) without a restart and without reloading the configuration: this is how service discovery through a file works. For Kubernetes and the cloud discovery through their APIs is used ([module 12](../12-kubernetes-monitoring/overview.en.md)).
- When the second container was stopped, the target stayed in the list with the health `down`: Prometheus remembers that the target should exist and shows its unavailability (`up` is 0) instead of silently forgetting it. This is the signal for the alert “target is down” ([module 06](../06-alerting/overview.en.md)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| permanently running services | polling (pull) | pushing from every process |
| targets change (scaling, containers) | service discovery: a file, Kubernetes | a manual list of targets in the config |
| metrics of hardware and OS, databases, brokers | ready exporters | own scripts without the format |
| short batch jobs living for seconds | Pushgateway or writing to a file | polling: the job ends earlier |
| reducing memory and disk use | `metric_relabel_configs`, dropping unneeded series | storing everything “just in case” |
| checking before a rollout | `promtool check config`, `check rules` | a restart with an error |

Comparison with analogues: Pull (polling) gives simple diagnostics (a target is unreachable — `up=0` is visible), control of load on the server side and one place for settings, but needs the server to reach the target; push suits short-lived jobs and closed networks. A single Prometheus does not scale without limit and does not store data for years: remote write and long-term stores are used for that ([module 13](../13-scaling-and-cost/overview.en.md)). In Kubernetes target discovery is done by an operator ([module 12](../12-kubernetes-monitoring/overview.en.md)). Machine metrics are the same notions as in [Linux](../../../linux/overview.en.md).

## Try it yourself

1. In the job `lean` replace the regular expression with `job_duration_seconds_.*`. Which `job_...` series remain for `lean`?
2. Remove the second target from `targets.json` instead of stopping the container. How does the state differ from a stop?
3. Which query finds all targets that are unavailable now?

<details>
<summary>Answers</summary>

1. No series `job_duration_seconds_*`: only the counter `jobs_processed_total` and the service `up` remain. The filter acts on series names after the poll, so a too broad expression erases the needed ones too.
2. The target disappears from the list altogether: it is no longer discovered. A stopped target stays in the list with `down`. Removal is an intentional exclusion, and a stop is a failure that must trigger an alert.
3. `up == 0`: the series `up` is created for every target, and the value 0 means the last poll failed.

</details>

## Summary

- Prometheus polls targets on a schedule and stores values with the labels `job` and `instance`.
- The list of targets is set in the configuration, a file or through service discovery; file changes are picked up without a restart.
- `up` shows target reachability; a stopped target stays in the list with `down`.
- Relabeling changes labels before polling, `metric_relabel_configs` after; unneeded series are dropped, but queries are taken into account.
- The configuration and rules are checked with `promtool` before starting; for systems without metrics an exporter is installed.

**Next:** how to ask questions of the collected series — the PromQL query language — is in [module 03](../03-promql/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [01 · Observability fundamentals](../01-fundamentals/basics.en.md)

## Sources

- [Prometheus: Configuration](https://prometheus.io/docs/prometheus/latest/configuration/configuration/)
- [Prometheus: Getting started](https://prometheus.io/docs/prometheus/latest/getting_started/)
- [Prometheus: HTTP API](https://prometheus.io/docs/prometheus/latest/querying/api/)
- [Node exporter](https://prometheus.io/docs/guides/node-exporter/)
