---
title: "Monitoring Kubernetes: advanced theory"
lang: en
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

# Monitoring Kubernetes: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Sources of cluster metrics

| Source | What it gives |
|---|---|
| cAdvisor (in the kubelet) | CPU, memory, network of containers |
| node-exporter | node resources |
| kube-state-metrics | object state: replicas, restarts, phases |
| control plane | apiserver, scheduler, etcd |
| applications | their own `/metrics` |

`metrics-server` serves the HPA and `kubectl top`, but it is not a monitoring system.

## Prometheus Operator

Instead of manual `relabel_configs` one describes `ServiceMonitor`, `PodMonitor`, `PrometheusRule` objects; it is usually installed with the `kube-prometheus-stack` Helm chart.

> ⚠️ Verify: a cluster, the Operator and kube-state-metrics were not run in this module.

## What to alert on

Crash loops, pods not `Ready`, filling volumes, lack of node resources, application errors and latency.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Prometheus: kubernetes_sd_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#kubernetes_sd_config)
- [Prometheus: relabel_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#relabel_config)
- [Prometheus Operator](https://prometheus-operator.dev/docs/getting-started/introduction/)
- [kube-state-metrics](https://github.com/kubernetes/kube-state-metrics)
- [Kubernetes: Resource metrics pipeline](https://kubernetes.io/docs/tasks/debug/debug-cluster/resource-metrics-pipeline/)
