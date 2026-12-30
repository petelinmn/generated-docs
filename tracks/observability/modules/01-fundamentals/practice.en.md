---
title: "Practicum: Observability fundamentals"
lang: en
track: observability
kind: module
doc: practice
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-30
---

# Practicum: Observability fundamentals

🌐 [Русский](practice.ru.md) · **English**

Checking the metrics format, structured logs and the three RED signals on a live Prometheus. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Docker, Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
export MSYS_NO_PATHCONV=1               # Git Bash on Windows: do not rewrite paths inside containers
W=$(pwd -W 2>/dev/null || pwd)          # the folder path in a form Docker understands
```

## Part 1. The metrics format

`metrics.txt`:

```bash
cat > metrics.txt <<'EOF'
# HELP http_requests_total Total HTTP requests.
# TYPE http_requests_total counter
http_requests_total{method="GET",code="200"} 9
http_requests_total{method="GET",code="500"} 1
# HELP app_queue_length Items waiting in the queue.
# TYPE app_queue_length gauge
app_queue_length 4
EOF
```

```bash
docker run --rm -i --entrypoint promtool prom/prometheus:v3.17.0 check metrics < metrics.txt; echo "exit=$?"
```

```text
exit=0
```

**Check:** A correct text passes silently with exit code 0.

```bash
printf '# TYPE http_requests counter\nhttp_requests 1\n' | docker run --rm -i --entrypoint promtool prom/prometheus:v3.17.0 check metrics; echo "exit=$?"
```

```text
exit=3
http_requests counter metrics should have "_total" suffix
http_requests no help text
```

**Check:** A counter without `_total` and without `HELP` gets linter remarks.

## Part 2. Structured logs

`logs.py`:

```bash
cat > logs.py <<'EOF'
import json, logging, sys

class J(logging.Formatter):
    def format(self, r):
        return json.dumps({"level": r.levelname, "msg": r.getMessage(),
                           **getattr(r, "ctx", {})}, sort_keys=True)

h = logging.StreamHandler(sys.stdout)
h.setFormatter(J())
log = logging.getLogger("app")
log.addHandler(h)
log.setLevel(logging.INFO)
log.info("order created", extra={"ctx": {"order_id": 42, "user": "ann", "duration_ms": 87,
                                         "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}})
log.error("payment failed", extra={"ctx": {"order_id": 42, "reason": "card_declined",
                                           "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}})
EOF
```

```bash
python logs.py
```

```text
{"duration_ms": 87, "level": "INFO", "msg": "order created", "order_id": 42, "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736", "user": "ann"}
{"level": "ERROR", "msg": "payment failed", "order_id": 42, "reason": "card_declined", "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}
```

**Check:** Every record is one JSON line with searchable fields.

## Part 3. Metrics in Prometheus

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
"""Order service model: fixed traffic is recorded at start-up, /metrics stays up."""
import time
from prometheus_client import Counter, Gauge, Histogram, start_http_server, generate_latest

REQUESTS = Counter("http_requests", "Total HTTP requests.", ["method", "code"])
QUEUE = Gauge("app_queue_length", "Items waiting in the queue.")
LATENCY = Histogram("http_request_duration_seconds", "Request latency.",
                    buckets=(0.05, 0.1, 0.25, 0.5, 1.0))

# 100 requests: 90 succeed, 10 fail; durations are fixed so the output is repeatable
for i in range(100):
    code = "500" if i % 10 == 9 else "200"
    REQUESTS.labels("GET", code).inc()
    LATENCY.observe(0.03 + (i % 10) * 0.04 + (0.5 if code == "500" else 0))
QUEUE.set(4)

text = generate_latest().decode()
print("\n".join(l for l in text.splitlines()
                if not l.startswith(("python_", "process_", "# HELP python_", "# TYPE python_",
                                     "# HELP process_", "# TYPE process_")) and "_created" not in l),
      flush=True)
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
  - job_name: orders
    static_configs:
      - targets: ["learn-obs-app:8000"]
EOF
```

`queries.py`:

```bash
cat > queries.py <<'EOF'
import sys
import time
import requests

BASE = "http://learn-obs-prom:9090/api/v1/query"

def q(expr):
    r = requests.get(BASE, params={"query": expr}, timeout=5).json()
    return r["data"]["result"]

for _ in range(30):                     # wait until the first scrape has landed
    try:
        if q("up"):
            break
    except requests.RequestException:
        pass
    time.sleep(1)
time.sleep(3)

up = q("up")[0]
print("up:", up["metric"]["job"], up["metric"]["instance"], "=", up["value"][1])
for row in q("sum by (code) (http_requests_total)"):
    print("requests with code", row["metric"]["code"], "=", row["value"][1])
ratio = q('sum(http_requests_total{code=~"5.."}) / sum(http_requests_total)')[0]["value"][1]
print("error ratio (RED: errors):", ratio)
print("queue length:", q("app_queue_length")[0]["value"][1])
p50 = q("histogram_quantile(0.5, sum by (le) (http_request_duration_seconds_bucket))")[0]["value"][1]
p95 = q("histogram_quantile(0.95, sum by (le) (http_request_duration_seconds_bucket))")[0]["value"][1]
print(f"p50 = {float(p50):.3f} s, p95 = {float(p95):.3f} s")
print("average:", f"{float(q('http_request_duration_seconds_sum / http_request_duration_seconds_count')[0]['value'][1]):.3f}", "s")
series = q('count({__name__=~"http_requests_total|app_queue_length|http_request_duration_seconds.*"})')[0]["value"][1]
print("time series for these metrics:", series)
EOF
```

```bash
docker build -q -t learn-obs-practice:py . > /dev/null && echo built
```

```text
built
```

```bash
docker network create learn-obsnet > /dev/null
docker run -d --name learn-obs-app --network learn-obsnet -v "$W:/w" -w /w learn-obs-practice:py python app.py > /dev/null
docker run -d --name learn-obs-prom --network learn-obsnet -v "$W/prometheus.yml:/etc/prometheus/prometheus.yml:ro" prom/prometheus:v3.17.0 > /dev/null
docker run --rm --network learn-obsnet -v "$W:/w" -w /w learn-obs-practice:py python queries.py
```

```text
up: orders learn-obs-app:8000 = 1
requests with code 200 = 90
requests with code 500 = 10
error ratio (RED: errors): 0.1
queue length: 4
p50 = 0.212 s, p95 = 0.750 s
average: 0.260 s
time series for these metrics: 12
```

**Check:** `up = 1`, the error ratio is 0.1, percentiles come from the histogram.

## Cleaning up

```bash
docker rm -f learn-obs-app learn-obs-prom
docker network rm learn-obsnet
docker rmi learn-obs-practice:py
deactivate
cd .. && rm -r obs-practice
```

## Related materials

- [Observability fundamentals](overview.en.md)
