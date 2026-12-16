---
title: "Monitoring Kubernetes: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Monitoring Kubernetes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Prometheus](../02-prometheus/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md) · **Time:** ~3 h

The module is about target discovery and the sources of cluster metrics. The output is copied from a run: `promtool` and `amtool` from the Prometheus 3.17 and Alertmanager 0.35 images, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Commands with `$(pwd -W)` are written for Git Bash; on Linux and macOS use `$(pwd)`.

## Relabeling

There is no real cluster here: the `__meta_kubernetes_*` labels that `kubernetes_sd_configs` would give are fed from a file.

`pods.json`:

```json
[
  {"targets": ["10.0.0.1:8080"], "labels": {
    "__meta_kubernetes_namespace": "shop", "__meta_kubernetes_pod_name": "api-7d9f-x1",
    "__meta_kubernetes_pod_label_app": "api", "__meta_kubernetes_pod_annotation_prometheus_io_scrape": "true"}},
  {"targets": ["10.0.0.2:8080"], "labels": {
    "__meta_kubernetes_namespace": "shop", "__meta_kubernetes_pod_name": "web-5c4b-p9",
    "__meta_kubernetes_pod_label_app": "web", "__meta_kubernetes_pod_annotation_prometheus_io_scrape": "false"}}
]
```

`prometheus.yml`:

```yaml
scrape_configs:
  - job_name: pods
    file_sd_configs:                     # stands in for kubernetes_sd_configs: role: pod
      - files: [/w/pods.json]
    relabel_configs:
      - source_labels: [__meta_kubernetes_pod_annotation_prometheus_io_scrape]
        regex: "true"
        action: keep
      - source_labels: [__meta_kubernetes_namespace]
        target_label: namespace
      - source_labels: [__meta_kubernetes_pod_name]
        target_label: pod
      - source_labels: [__meta_kubernetes_pod_label_app]
        target_label: app
```

`targets.py` prints the answer of the targets API:

```python
import json, sys

data = json.load(sys.stdin)["data"]
for target in data["activeTargets"]:
    print("kept:   ", json.dumps(target["labels"], sort_keys=True))
for target in data["droppedTargets"]:
    print("dropped:", target["discoveredLabels"]["__meta_kubernetes_pod_name"])
```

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

The pod without the `scrape=true` annotation was dropped, and service labels turned into `namespace`, `pod`, `app`. All labels with the `__` prefix are removed after relabeling.

## What to remember

- Targets are discovered by themselves
- Relabeling decides what to scrape
- Three main metric sources
- The Operator describes targets as objects
- Watch cardinality

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Prometheus: kubernetes_sd_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#kubernetes_sd_config)
- [Prometheus: relabel_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#relabel_config)
- [Prometheus Operator](https://prometheus-operator.dev/docs/getting-started/introduction/)
- [kube-state-metrics](https://github.com/kubernetes/kube-state-metrics)
- [Kubernetes: Resource metrics pipeline](https://kubernetes.io/docs/tasks/debug/debug-cluster/resource-metrics-pipeline/)
