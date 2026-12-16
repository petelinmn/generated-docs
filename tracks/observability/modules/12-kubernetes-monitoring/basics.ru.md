---
title: "Мониторинг Kubernetes: базовая теория"
lang: ru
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

# Мониторинг Kubernetes: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Prometheus](../02-prometheus/overview.ru.md), [Kubernetes](../../../kubernetes/overview.ru.md) · **Время:** ~3 ч

Модуль об обнаружении целей и источниках метрик кластера. Вывод скопирован из запуска: `promtool` и `amtool` из образов Prometheus 3.17 и Alertmanager 0.35, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Команды с `$(pwd -W)` записаны для Git Bash; в Linux и macOS пишите `$(pwd)`.

## Relabeling

Настоящего кластера здесь нет: метки `__meta_kubernetes_*`, которые дал бы `kubernetes_sd_configs`, подставлены из файла.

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

`targets.py` печатает ответ API целей:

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

Под без аннотации `scrape=true` отброшен, а служебные метки превратились в `namespace`, `pod`, `app`. Все метки с префиксом `__` после relabeling удаляются.

## Что запомнить

- Цели обнаруживаются сами
- Relabeling решает, что собирать
- Три главных источника метрик
- Operator описывает цели объектами
- Следите за кардинальностью

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Prometheus: kubernetes_sd_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#kubernetes_sd_config)
- [Prometheus: relabel_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#relabel_config)
- [Prometheus Operator](https://prometheus-operator.dev/docs/getting-started/introduction/)
- [kube-state-metrics](https://github.com/kubernetes/kube-state-metrics)
- [Kubernetes: Resource metrics pipeline](https://kubernetes.io/docs/tasks/debug/debug-cluster/resource-metrics-pipeline/)
