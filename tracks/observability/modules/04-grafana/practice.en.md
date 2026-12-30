---
title: "Practicum: Grafana"
lang: en
track: observability
kind: module
doc: practice
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-30
---

# Practicum: Grafana

🌐 [Русский](practice.ru.md) · **English**

Grafana with a data source and a dashboard from files (provisioning) on top of Prometheus with test traffic. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Docker. Port 3000 must be free.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
export MSYS_NO_PATHCONV=1               # Git Bash on Windows: do not rewrite paths inside containers
W=$(pwd -W 2>/dev/null || pwd)          # the folder path in a form Docker understands
```

## Part 1. Traffic and Prometheus

`Dockerfile`:

```bash
cat > Dockerfile <<'EOF'
FROM python:3.13-slim
RUN pip install --no-cache-dir prometheus-client==0.22.1 requests
EOF
```

`traffic.py`:

```bash
cat > traffic.py <<'EOF'
import time
from prometheus_client import Counter, start_http_server

REQUESTS = Counter("http_requests", "Requests.", ["service", "code"])
start_http_server(8000)
while True:                                   # 45 successful and 5 failed requests a second
    REQUESTS.labels("api", "200").inc(45)
    REQUESTS.labels("api", "500").inc(5)
    time.sleep(1)
EOF
```

`prometheus.yml`:

```bash
cat > prometheus.yml <<'EOF'
global:
  scrape_interval: 1s
scrape_configs:
  - job_name: api
    static_configs:
      - targets: ["learn-obs-app:8000"]
EOF
```

```bash
docker build -q -t learn-obs-practice:py . > /dev/null && echo built
```

```text
built
```

```bash
docker network create learn-obs > /dev/null
docker run -d --name learn-obs-app --network learn-obs -v "$W:/w" -w /w learn-obs-practice:py python traffic.py > /dev/null
docker run -d --name learn-prom --network learn-obs -v "$W/prometheus.yml:/etc/prometheus/prometheus.yml:ro" prom/prometheus:v3.17.0 > /dev/null
echo started
```

```text
started
```

## Part 2. Provisioning files

```bash
mkdir -p prov/datasources prov/dashboards dash
```

`prov/datasources/ds.yaml`:

```bash
cat > prov/datasources/ds.yaml <<'EOF'
# prov/datasources/ds.yaml
apiVersion: 1
datasources:
  - name: Prometheus
    uid: prom                      # a stable id that dashboards refer to
    type: prometheus
    access: proxy                  # Grafana's server queries the data source, not the browser
    url: http://learn-prom:9090
    isDefault: true
EOF
```

`prov/dashboards/files.yaml`:

```bash
cat > prov/dashboards/files.yaml <<'EOF'
apiVersion: 1
providers:
  - name: demo
    folder: Demo
    type: file
    options:
      path: /var/lib/grafana/dashboards
EOF
```

`dash/app-red.json`:

```bash
cat > dash/app-red.json <<'EOF'
{
  "uid": "app-red",
  "title": "App RED",
  "schemaVersion": 39,
  "version": 1,
  "refresh": "5s",
  "time": {"from": "now-5m", "to": "now"},
  "templating": {"list": [
    {"name": "service", "type": "query", "datasource": {"type": "prometheus", "uid": "prom"},
     "query": "label_values(http_requests_total, service)", "refresh": 1, "includeAll": false}
  ]},
  "panels": [
    {"id": 1, "type": "timeseries", "title": "Request rate", "gridPos": {"h": 8, "w": 12, "x": 0, "y": 0},
     "datasource": {"type": "prometheus", "uid": "prom"},
     "targets": [{"refId": "A", "expr": "sum(rate(http_requests_total{service=\"$service\"}[10s]))", "legendFormat": "req/s"}]},
    {"id": 2, "type": "stat", "title": "Error share", "gridPos": {"h": 8, "w": 6, "x": 12, "y": 0},
     "datasource": {"type": "prometheus", "uid": "prom"},
     "fieldConfig": {"defaults": {"unit": "percentunit"}},
     "targets": [{"refId": "A", "expr": "sum(rate(http_requests_total{service=\"$service\",code=\"500\"}[10s])) / sum(rate(http_requests_total{service=\"$service\"}[10s]))"}]}
  ]
}
EOF
```

## Part 3. Starting Grafana

```bash
docker run -d --name learn-gf --network learn-obs -p 127.0.0.1:3000:3000 \
  -e GF_SECURITY_ADMIN_PASSWORD=learnpass -e GF_USERS_ALLOW_SIGN_UP=false \
  -v "$W/prov:/etc/grafana/provisioning:ro" -v "$W/dash:/var/lib/grafana/dashboards:ro" \
  grafana/grafana:13.4.0 > /dev/null
until curl -sf localhost:3000/api/health > /dev/null; do sleep 1; done; echo ready
sleep 10
curl -s localhost:3000/api/health
```

```text
ready
{
  "database": "ok",
  "version": "13.4.0",
  "commit": "e360c799eda31299e1a21c9c4054af28750ded35"
}
```

```bash
curl -s -u admin:learnpass localhost:3000/api/datasources; echo
curl -s -u admin:learnpass "localhost:3000/api/search?query=RED"; echo
```

```text
[{"id":1,"uid":"prom","orgId":1,"name":"Prometheus","type":"prometheus","typeName":"Prometheus","typeLogoUrl":"public/plugins/prometheus/img/prometheus_logo.svg","access":"proxy","url":"http://learn-p…
[{"id":3571402358824960,"uid":"app-red","orgId":1,"title":"App RED","uri":"db/app-red","url":"/d/app-red/app-red","slug":"","type":"dash-db","tags":[],"isStarred":false,"folderId":3571402059456512,"fo…
```

**Check:** The data source and the dashboard came from files, with no clicks in the UI. The same dashboard opens in a browser: <http://localhost:3000> (`admin` / `learnpass`).

```bash
curl -s -u admin:learnpass localhost:3000/api/datasources/uid/prom/health; echo
```

```text
{"details":{"application":"Prometheus","features":{"rulerApiEnabled":false}},"message":"Successfully queried the Prometheus API.","status":"OK"}
```

## Part 4. A panel's query

```bash
curl -s -u admin:learnpass -X POST localhost:3000/api/ds/query -H "Content-Type: application/json" \
  -d '{"queries":[{"refId":"A","datasource":{"type":"prometheus","uid":"prom"},"expr":"sum(rate(http_requests_total{service=\"api\"}[10s]))","instant":true}],"from":"now-5m","to":"now"}' \
  | grep -o '"values":\[[^}]*'; echo
```

```text
"values":[[1798640101117],[50.055617352614014]]
```

**Check:** About 50 requests a second: Grafana queried Prometheus itself.

## Cleaning up

```bash
docker rm -f -v learn-gf learn-prom learn-obs-app
docker network rm learn-obs
docker rmi learn-obs-practice:py
cd .. && rm -r obs-practice
```

## Related materials

- [Grafana](overview.en.md)
