---
title: "Grafana"
lang: en
track: observability
kind: module
doc: overview
slug: 04-grafana
part: 1
levels: [1, 2, 3, 4]
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-30
---

# Grafana

🌐 [Русский](overview.ru.md) · **English**

> Module: Grafana as a visualisation layer: data sources, dashboards, panels, variables and provisioning.

## In a nutshell

Grafana itself stores nothing about metrics: it **connects to data sources** (Prometheus, Loki, Tempo, databases) and draws queries against them as panels on dashboards. A dashboard is a JSON document with panels, queries and variables. Sources and dashboards can be described by files (provisioning) and kept in Git instead of being created by hand.

## Key ideas

- A data source is a connection to a store; it has a `uid` that dashboards refer to.
- A panel = a query + a visualisation (`timeseries`, `stat`, `table`, `gauge`); a dashboard is a layout of panels.
- Variables (`$service`) turn a dashboard into a template: the list of values comes from a query to the source.
- Provisioning is YAML and JSON files that Grafana reads at startup: sources and dashboards become code.
- Everything is managed through the HTTP API; automation uses service account tokens.
- A dashboard reads top-down: first the service's RED, then details.
- Alerts and correlation of logs, metrics and traces also live in Grafana, but the data stays in its own stores.

## Minimal example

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

## When to use it and when not

| Task | Choice |
|---|---|
| A shared dashboard over metrics, logs and traces | Grafana |
| A one-off question to metrics | a query in the Prometheus UI |
| Dashboards as code | provisioning + Git |
| Reports for management with exact figures | a BI system |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | running, a data source, a dashboard and panels |
| [2. Advanced](advanced.en.md) | variables, provisioning, the API, permissions and security |
| [3. Expert](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn observability 04-grafana level 5` |
| 6. Tests | not generated yet — `/learn observability 04-grafana level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Earlier: [03 · PromQL](../03-promql/overview.en.md), [02 · Prometheus](../02-prometheus/overview.en.md)
- Track: [Observability](../../overview.en.md)
- Environment: [Docker](../../../docker/overview.en.md)
- Next: [05 · Logging](../05-logging/overview.en.md)
- [09 · Visualization (pandas)](../../../pandas/modules/09-visualization/overview.en.md)
