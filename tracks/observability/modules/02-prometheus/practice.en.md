---
title: "Practicum: Prometheus"
lang: en
track: observability
kind: module
doc: practice
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-30
---

# Practicum: Prometheus

🌐 [Русский](practice.ru.md) · **English**

File-based target discovery, dropping metrics and a stopped target on a live Prometheus. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Docker.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
export MSYS_NO_PATHCONV=1               # Git Bash on Windows: do not rewrite paths inside containers
W=$(pwd -W 2>/dev/null || pwd)          # the folder path in a form Docker understands
```

## Part 1. The application and the configuration

`Dockerfile`:

```bash
cat > Dockerfile <<'EOF'
FROM python:3.13-slim
RUN pip install --no-cache-dir prometheus-client==0.22.1 requests
EOF
```

`app.py`:

```bash
cat > app.py <<'EOF'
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
EOF
```

`prometheus.yml`:

```bash
cat > prometheus.yml <<'EOF'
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
EOF
```

`queries.py`:

```bash
cat > queries.py <<'EOF'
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
EOF
```

```bash
docker build -q -t learn-obs-practice:py . > /dev/null && echo built
```

```text
built
```

```bash
docker run --rm --entrypoint promtool -v "$W:/w" -w /w prom/prometheus:v3.17.0 check config --syntax-only prometheus.yml
```

```text
Checking prometheus.yml
 SUCCESS: prometheus.yml is valid prometheus config file syntax
```

**Check:** The configuration is syntactically valid.

## Part 2. Target discovery

```bash
mkdir targets
echo '[{"targets": ["learn-obs-a:8000"], "labels": {"team": "shop"}}]' > targets/targets.json
docker network create learn-obsnet > /dev/null
docker run -d --name learn-obs-a --network learn-obsnet -v "$W:/w" -w /w learn-obs-practice:py python app.py > /dev/null
docker run -d --name learn-obs-b --network learn-obsnet -v "$W:/w" -w /w learn-obs-practice:py python app.py > /dev/null
docker run -d --name learn-obs-prom --network learn-obsnet -v "$W/prometheus.yml:/etc/prometheus/prometheus.yml:ro" -v "$W/targets:/targets" prom/prometheus:v3.17.0 > /dev/null
docker run --rm --network learn-obsnet -v "$W:/w" -w /w learn-obs-practice:py python queries.py first
```

```text
--- first ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
series kept for job lean: ['job_duration_seconds_bucket', 'job_duration_seconds_count']
series kept for job workers: ['job_duration_seconds_bucket', 'job_duration_seconds_count', 'job_duration_seconds_created', 'job_duration_seconds_sum']
```

**Check:** Job `lean` has no `_sum` and `_created` series: `metric_relabel_configs` dropped them.

```bash
echo '[{"targets": ["learn-obs-a:8000"], "labels": {"team": "shop"}}, {"targets": ["learn-obs-b:8000"], "labels": {"team": "billing"}}]' > targets/targets.json
sleep 6
docker run --rm --network learn-obsnet -v "$W:/w" -w /w learn-obs-practice:py python queries.py added
```

```text
--- added ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
workers  learn-obs-b:8000   team=billing  up
```

**Check:** The second target appeared without restarting Prometheus.

```bash
docker stop learn-obs-b > /dev/null
docker run --rm --network learn-obsnet -v "$W:/w" -w /w learn-obs-practice:py python queries.py stopped
```

```text
--- stopped ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
workers  learn-obs-b:8000   team=billing  down
```

**Check:** The stopped target stays in the list with status `down`.

## Cleaning up

```bash
docker rm -f learn-obs-a learn-obs-b learn-obs-prom
docker network rm learn-obsnet
docker rmi learn-obs-practice:py
cd .. && rm -r obs-practice
```

## Related materials

- [Prometheus](overview.en.md)
