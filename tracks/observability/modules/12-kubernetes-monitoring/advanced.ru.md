---
title: "Мониторинг Kubernetes: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Мониторинг Kubernetes: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Источники метрик кластера

| Источник | Что даёт |
|---|---|
| cAdvisor (в kubelet) | CPU, память, сеть контейнеров |
| node-exporter | ресурсы узла |
| kube-state-metrics | состояние объектов: реплики, рестарты, фазы |
| control plane | apiserver, scheduler, etcd |
| приложения | свои `/metrics` |

`metrics-server` обслуживает HPA и `kubectl top`, но это не система мониторинга.

## Prometheus Operator

Вместо ручных `relabel_configs` описывают объекты `ServiceMonitor`, `PodMonitor`, `PrometheusRule`; обычно ставят Helm-чартом `kube-prometheus-stack`.

> ⚠️ Проверить: в этом модуле кластер, Operator и kube-state-metrics не запускались.

## Что алертить

Рестарты в цикле, поды не в `Ready`, заполнение томов, нехватка ресурсов узлов, ошибки и задержки приложений.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Prometheus: kubernetes_sd_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#kubernetes_sd_config)
- [Prometheus: relabel_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#relabel_config)
- [Prometheus Operator](https://prometheus-operator.dev/docs/getting-started/introduction/)
- [kube-state-metrics](https://github.com/kubernetes/kube-state-metrics)
- [Kubernetes: Resource metrics pipeline](https://kubernetes.io/docs/tasks/debug/debug-cluster/resource-metrics-pipeline/)
