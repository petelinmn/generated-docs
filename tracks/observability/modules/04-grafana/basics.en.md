---
title: "Grafana: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Grafana: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Grafana 13.4.0 (the official image) and Prometheus 3.17.0 on a Docker network. The administrator password in the examples is for learning; in a real system it is supplied as a secret.

## Running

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

- `GF_SECURITY_ADMIN_PASSWORD` sets the administrator password (login `admin`).
- The provisioning directory holds YAML files for sources and dashboards, the `dash` directory the dashboards' JSON.
- `/api/health` returns the state and version.

## A data source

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

- `type: prometheus` is the source type; `url` is the address of Prometheus inside the container network.
- `access: proxy` means the Grafana server, not the browser, makes the requests to Prometheus; the browser needs no access to Prometheus.
- `uid` is a stable identifier: dashboards refer to it, not to the name.

The source's state:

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

## A dashboard and panels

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

- `panels` is a list of panels; each has a `type` (`timeseries` is a graph, `stat` one number), a `gridPos` (position) and `targets` (queries).
- `targets[].expr` is a PromQL expression; `legendFormat` sets the series label.
- `fieldConfig.defaults.unit: percentunit` shows 0.1 as 10%.
- `refresh` is auto-refresh, `time` is the default window.

What the panel query returns for the service `api`:

```console
$ # a panel's query goes through Grafana to the data source; here with $service = api
$ curl -s -u admin:learnpass -X POST localhost:3000/api/ds/query -H 'Content-Type: application/json' \
    -d '{"queries":[{"refId":"A","datasource":{"type":"prometheus","uid":"prom"},"expr":"sum(rate(http_requests_total{service=\"api\"}[10s]))","instant":true}],"from":"now-5m","to":"now"}' \
  | jq -c '.results.A.frames[0].data.values[1]'
[50]
$ # the same with the error share
... "expr":"sum(rate(http_requests_total{service=\"api\",code=\"500\"}[10s])) / sum(rate(http_requests_total{service=\"api\"}[10s]))" ...
[0.1]
```

50 requests per second and an error share of 0.1 (10%): the same as we computed in [03 · PromQL](../03-promql/basics.en.md).

## Beginner mistakes

- ❌ Binding a dashboard to a data source's name → ✅ refer to the `uid`.
- ❌ Creating dashboards by hand in the UI and losing them → ✅ keep JSON in Git and attach it through provisioning.
- ❌ Putting dozens of panels on a dashboard without a system → ✅ start with RED and link to details for the rest.

## Related materials

- [Advanced](advanced.en.md)
- [03 · PromQL](../03-promql/basics.en.md)

## Sources

- [Grafana: Data sources](https://grafana.com/docs/grafana/latest/datasources/)
- [Grafana: Dashboards](https://grafana.com/docs/grafana/latest/dashboards/)
- [Grafana: Provision Grafana](https://grafana.com/docs/grafana/latest/administration/provisioning/)
- [Grafana: Run with Docker](https://grafana.com/docs/grafana/latest/setup-grafana/installation/docker/)
