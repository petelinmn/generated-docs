---
title: "Exercises: monitoring Kubernetes"
lang: en
track: observability
kind: module
doc: exercises
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
status: draft
updated: 2026-12-16
---

# Exercises: monitoring Kubernetes

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A namespace

Scrape only from `shop`.

<details><summary>Hint</summary>

`keep`.

</details>

<details><summary>Solution</summary>

```yaml
- source_labels: [__meta_kubernetes_namespace]
  regex: shop
  action: keep
```

</details>

## 2. A port from an annotation

How to take the port from `prometheus.io/port`?

<details><summary>Hint</summary>

Replacing `__address__`.

</details>

<details><summary>Solution</summary>

```yaml
- source_labels: [__address__, __meta_kubernetes_pod_annotation_prometheus_io_port]
  regex: ([^:]+)(?::\d+)?;(\d+)
  replacement: $1:$2
  target_label: __address__
```

</details>

## 3. Restarts

An alert on frequent restarts.

<details><summary>Hint</summary>

`increase`.

</details>

<details><summary>Solution</summary>

```promql
increase(kube_pod_container_status_restarts_total[15m]) > 3
```

</details>
