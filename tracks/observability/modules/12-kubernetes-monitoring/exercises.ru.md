---
title: "Упражнения: мониторинг Kubernetes"
lang: ru
track: observability
kind: module
doc: exercises
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
status: draft
updated: 2026-12-16
---

# Упражнения: мониторинг Kubernetes

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Namespace

Собирайте только из `shop`.

<details><summary>Подсказка</summary>

`keep`.

</details>

<details><summary>Решение</summary>

```yaml
- source_labels: [__meta_kubernetes_namespace]
  regex: shop
  action: keep
```

</details>

## 2. Порт из аннотации

Как взять порт из `prometheus.io/port`?

<details><summary>Подсказка</summary>

Замена `__address__`.

</details>

<details><summary>Решение</summary>

```yaml
- source_labels: [__address__, __meta_kubernetes_pod_annotation_prometheus_io_port]
  regex: ([^:]+)(?::\d+)?;(\d+)
  replacement: $1:$2
  target_label: __address__
```

</details>

## 3. Рестарты

Алерт на частые рестарты.

<details><summary>Подсказка</summary>

`increase`.

</details>

<details><summary>Решение</summary>

```promql
increase(kube_pod_container_status_restarts_total[15m]) > 3
```

</details>
