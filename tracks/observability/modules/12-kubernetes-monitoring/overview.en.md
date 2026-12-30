---
title: "Monitoring Kubernetes"
lang: en
track: observability
kind: module
doc: overview
slug: 12-kubernetes-monitoring
part: 3
levels: [1, 2, 3, 4]
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Monitoring Kubernetes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Pods appear and disappear, so Prometheus finds targets through **service discovery** and transforms them with **relabeling**. The state of objects comes from **kube-state-metrics**, resource use from cAdvisor and node-exporter.

## Key ideas

- Targets are discovered by themselves
- Relabeling decides what to scrape
- Three main metric sources
- The Operator describes targets as objects
- Watch cardinality

## Minimal example

```bash
docker run -d --rm --name learn-prom -p 127.0.0.1:19090:9090 -v "$(pwd -W):/w:ro" prom/prometheus --config.file=/w/prometheus.yml >/dev/null
sleep 12
curl -s http://127.0.0.1:19090/api/v1/targets | python targets.py
docker stop learn-prom >/dev/null
```

```text
kept:    {"app": "api", "instance": "10.0.0.1:8080", "job": "pods", "namespace": "shop", "pod": "api-7d9f-x1"}
dropped: web-5c4b-p9
```

## When you need this

- **Needed:** any working cluster.
- **A managed variant:** the cloud's monitoring services.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | relabeling by example |
| [2. Advanced](advanced.en.md) | sources, the Operator, alerts |
| [3. Expert](expert.en.md) | discovery roles, actions, limits |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: scaling and cost](../13-scaling-and-cost/overview.en.md)
- [OpenTelemetry Collector](../11-collector/overview.en.md)
- [Linux](../../../linux/overview.en.md)
- [Cloud](../../../cloud/overview.en.md)
- [Track glossary](../../glossary.en.md)
