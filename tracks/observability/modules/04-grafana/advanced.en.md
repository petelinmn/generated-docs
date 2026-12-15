---
title: "Grafana: advanced"
lang: en
track: observability
kind: module
doc: advanced
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Grafana: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Variables

A variable turns a dashboard into a template: one dashboard for all services.

```console
$ # what the variable "service" shows: label_values(http_requests_total, service)
$ curl -s -u admin:learnpass localhost:3000/api/datasources/proxy/uid/prom/api/v1/label/service/values
{"status":"success","data":["api","web"]}
```

In the example the variable `service` of type `query` takes its values from `label_values(http_requests_total, service)`; panel queries substitute it as `$service`. The values `api` and `web` came from Prometheus. Variables can be `query`, `custom` (a fixed list), `interval`, `datasource` and others; `includeAll` adds an "All" value and `multi` allows choosing several.

## Provisioning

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

- Sources and dashboards are described by files that Grafana reads at startup; changes to the files are picked up.
- A provisioned dashboard is marked `provisioned: true` and cannot be deleted through the API (see below): edits go through the file.
- Folders in the UI correspond to `folder` in the configuration.

## HTTP API and access

```console
$ curl -s -o /dev/null -w '%{http_code}\n' localhost:3000/api/dashboards/uid/app-red     # no credentials
401
$ curl -s -u admin:learnpass -X DELETE localhost:3000/api/dashboards/uid/app-red
{"message":"provisioned dashboard cannot be deleted"}
$ curl -s -u admin:learnpass -X POST localhost:3000/api/serviceaccounts -H 'Content-Type: application/json' -d '{"name":"ci","role":"Viewer"}' | jq -r '[.name,.role] | join(" ")'
ci Viewer
```

- Without credentials the API answers `401`.
- For automation a **service account** with a role (`Viewer`, `Editor`, `Admin`) is created and issued a token; the administrator password is not used.
- Roles limit actions: viewing, editing, administering.

## Panel types

| Panel | What for |
|---|---|
| `timeseries` | values over time |
| `stat` | one number (for example the error share) |
| `gauge`, `bargauge` | a value relative to a threshold |
| `table` | a list of series |
| `heatmap` | a distribution (histograms) |
| `logs` | log records (a Loki source) |

## Best practices

- Dashboards and sources are code: JSON and YAML in Git, stable `uid`s.
- A service dashboard: RED at the top, resources (USE) and links to logs and traces below.
- Limit variables and time ranges so heavy queries do not bring Prometheus down.
- Set units and thresholds explicitly (`percentunit`, `s`, `bytes`).
- Do not expose Grafana without authentication.

## Related materials

- [Expert](expert.en.md)
- [03 · PromQL](../03-promql/advanced.en.md)

## Sources

- [Grafana: Variables](https://grafana.com/docs/grafana/latest/dashboards/variables/)
- [Grafana: HTTP API](https://grafana.com/docs/grafana/latest/developers/http_api/)
- [Grafana: Service accounts](https://grafana.com/docs/grafana/latest/administration/service-accounts/)
- [Grafana: Panels and visualizations](https://grafana.com/docs/grafana/latest/panels-visualizations/)
