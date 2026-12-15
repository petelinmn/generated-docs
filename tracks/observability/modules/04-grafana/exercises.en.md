---
title: "Exercises: Grafana"
lang: en
track: observability
kind: module
doc: exercises
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Exercises: Grafana

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Run Grafana

**Task:** run Grafana in a container and check its state.

**Expected result:** `/api/health` returns `"database": "ok"` and the version.

<details><summary>Hint</summary>

The `grafana/grafana` image, the `GF_SECURITY_ADMIN_PASSWORD` variable.

</details>

<details><summary>Solution</summary>

```console
$ docker run -d --name learn-gf --network learn-obs -p 3000:3000 \
    -e GF_SECURITY_ADMIN_PASSWORD=learnpass -e GF_USERS_ALLOW_SIGN_UP=false \
    -v ./prov:/etc/grafana/provisioning:ro -v ./dash:/var/lib/grafana/dashboards:ro \
    grafana/grafana:latest
$ curl -s localhost:3000/api/health
{
  "database": "ok",
  "version": "13.4.0",
  "commit": "e360c799eda31299e1a21c9c4054af28750ded35"
}
```

</details>

## 2. 🟡 A data source as code

**Task:** describe Prometheus as a source through provisioning with `uid: prom`.

**Expected result:** `/api/datasources` shows the source with `isDefault: true`.

<details><summary>Hint</summary>

YAML in `provisioning/datasources`.

</details>

<details><summary>Solution</summary>

```yaml
# prov/datasources/ds.yaml
apiVersion: 1
datasources:
  - name: Prometheus
    uid: prom                      # a stable id that dashboards refer to
    type: prometheus
    access: proxy                  # Grafana's server queries the data source, not the browser
    url: http://learn-prom:9090
    isDefault: true
```

```console
$ curl -s -u admin:learnpass localhost:3000/api/datasources | jq -c '.[] | {name,type,uid,url,isDefault,access}'
{"name":"Prometheus","type":"prometheus","uid":"prom","url":"http://learn-prom:9090","isDefault":true,"access":"proxy"}
$ curl -s -u admin:learnpass 'localhost:3000/api/search?query=RED' | jq -c '.[] | {uid,title,type,folderTitle}'
{"uid":"app-red","title":"App RED","type":"dash-db","folderTitle":"Demo"}
$ curl -s -u admin:learnpass localhost:3000/api/dashboards/uid/app-red | jq -c '[.meta.provisioned, [.dashboard.panels[].title], .dashboard.templating.list[0].name]'
[true,["Request rate","Error share"],"service"]
$ curl -s -u admin:learnpass localhost:3000/api/datasources/uid/prom/health
{"details":{"application":"Prometheus","features":{"rulerApiEnabled":false}},"message":"Successfully queried the Prometheus API.","status":"OK"}
```

</details>

## 3. 🟡 A dashboard as code

**Task:** attach a JSON dashboard through provisioning.

**Expected result:** the dashboard is found by search and marked `provisioned: true`.

<details><summary>Hint</summary>

A `file` provider and a directory with JSON.

</details>

<details><summary>Solution</summary>

```yaml
# prov/dashboards/db.yaml
apiVersion: 1
providers:
  - name: demo
    folder: Demo
    type: file
    options:
      path: /var/lib/grafana/dashboards     # JSON files are read from here
```

```json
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
```

</details>

## 4. 🔴 A variable

**Task:** add a variable `service` whose values come from Prometheus.

**Expected result:** the values `api` and `web`.

<details><summary>Hint</summary>

`label_values(metric, label)`.

</details>

<details><summary>Solution</summary>

```console
$ # what the variable "service" shows: label_values(http_requests_total, service)
$ curl -s -u admin:learnpass localhost:3000/api/datasources/proxy/uid/prom/api/v1/label/service/values
{"status":"success","data":["api","web"]}
```

</details>

## 5. 🔴 Access

**Task:** make sure the API without a password is closed, a provisioned dashboard cannot be deleted, and create a service account for viewing.

**Expected result:** `401`, a refusal message, an account with the `Viewer` role.

<details><summary>Hint</summary>

`/api/serviceaccounts`.

</details>

<details><summary>Solution</summary>

```console
$ curl -s -o /dev/null -w '%{http_code}\n' localhost:3000/api/dashboards/uid/app-red     # no credentials
401
$ curl -s -u admin:learnpass -X DELETE localhost:3000/api/dashboards/uid/app-red
{"message":"provisioned dashboard cannot be deleted"}
$ curl -s -u admin:learnpass -X POST localhost:3000/api/serviceaccounts -H 'Content-Type: application/json' -d '{"name":"ci","role":"Viewer"}' | jq -r '[.name,.role] | join(" ")'
ci Viewer
```

</details>
