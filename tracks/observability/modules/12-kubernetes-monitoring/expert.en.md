---
title: "Monitoring Kubernetes: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Monitoring Kubernetes: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Service discovery roles

`node`, `pod`, `service`, `endpoints`, `endpointslice`, `ingress`. The role defines which `__meta_*` labels are available. Prometheus needs RBAC rights to read these objects.

## Relabeling actions

`replace` (the default), `keep`, `drop`, `labelmap`, `labeldrop`, `labelkeep`, `hashmod`. `relabel_configs` apply to targets before scraping, `metric_relabel_configs` to series after.

## Use and limits

CPU throttling is visible in cAdvisor metrics about throttled periods, and OOM in the termination reason of a container in kube-state-metrics. Alerts on "percent of the limit" that ignore throttling mislead.

## Reference

| Metric | Meaning |
|---|---|
| `kube_pod_status_phase` | pod phase |
| `kube_pod_container_status_restarts_total` | restarts |
| `kube_deployment_status_replicas_available` | available replicas |
| `container_memory_working_set_bytes` | working memory of a container |
| `container_cpu_usage_seconds_total` | container CPU |

## Gotchas

### Gotcha 1. The `pod` label as a permanent identifier

Each release brings new series; aggregate by application.

### Gotcha 2. All annotations into labels (`labelmap`)

Cardinality grows with other people's labels.

### Gotcha 3. Prometheus without a persistent volume

History vanishes when the pod restarts.

## Code review checklist

- [ ] Targets are found automatically
- [ ] Relabeling keeps what is needed
- [ ] RBAC rights are minimal
- [ ] There are kube-state-metrics and node-exporter
- [ ] Storage is persistent
- [ ] Monitoring is itself monitored

## Interview questions

**1. How does Prometheus learn about pods?**

<details><summary>Answer</summary>

Through the Kubernetes API.

</details>

**2. What is relabeling?**

<details><summary>Answer</summary>

Transforming labels of targets and series.

</details>

**3. `relabel_configs` against `metric_relabel_configs`?**

<details><summary>Answer</summary>

Before scraping and after.

</details>

**4. What does kube-state-metrics give?**

<details><summary>Answer</summary>

The state of API objects.

</details>

**5. And cAdvisor?**

<details><summary>Answer</summary>

Resource use of containers.

</details>

**6. Trick: does metrics-server replace monitoring?**

<details><summary>Answer</summary>

No.

</details>

**7. What is a ServiceMonitor?**

<details><summary>Answer</summary>

An Operator object describing targets.

</details>

**8. What about `__*` labels?**

<details><summary>Answer</summary>

Removed after relabeling.

</details>

**9. How to notice OOM?**

<details><summary>Answer</summary>

The termination reason and restarts.

</details>

**10. Who monitors Prometheus?**

<details><summary>Answer</summary>

An external check or a second instance and a watchdog alert.

</details>

## Cheat sheet

```text
kubernetes_sd -> __meta_* -> relabel_configs -> target labels
keep/drop/replace/labelmap
cAdvisor, node-exporter, kube-state-metrics
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Prometheus: kubernetes_sd_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#kubernetes_sd_config)
- [Prometheus: relabel_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#relabel_config)
- [Prometheus Operator](https://prometheus-operator.dev/docs/getting-started/introduction/)
- [kube-state-metrics](https://github.com/kubernetes/kube-state-metrics)
- [Kubernetes: Resource metrics pipeline](https://kubernetes.io/docs/tasks/debug/debug-cluster/resource-metrics-pipeline/)
