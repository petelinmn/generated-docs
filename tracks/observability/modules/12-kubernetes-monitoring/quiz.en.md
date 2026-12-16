---
title: "Quiz: monitoring Kubernetes"
lang: en
track: observability
kind: module
doc: quiz
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
status: draft
updated: 2026-12-16
---

# Quiz: monitoring Kubernetes

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many targets are left?

- A) Three
- B) One
- C) Two
- D) None

<details><summary>Answer</summary>

**B.** `web` was dropped.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `action: keep` do?

- A) Stores longer
- B) Duplicates
- C) Leaves only matching targets
- D) Renames

<details><summary>Answer</summary>

**C.** A filter.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does kube-state-metrics give?

- A) Logs
- B) Traces
- C) Node disks
- D) Object state

<details><summary>Answer</summary>

**D.** Replicas, phases.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens to `__meta_*`?

- A) Removed after relabeling
- B) Stored in all series
- C) Written to the log
- D) Encrypted

<details><summary>Answer</summary>

**A.** Service labels.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How to get the `namespace` label?

- A) From the port
- B) `target_label` from `__meta_kubernetes_namespace`
- C) It always appears by itself
- D) From the job name

<details><summary>Answer</summary>

**B.** As in the example.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What replaces manual configs in the Operator?

- A) `Ingress`
- B) `HPA`
- C) `ServiceMonitor` and `PodMonitor`
- D) The application's `ConfigMap`

<details><summary>Answer</summary>

**C.** CRDs.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `metrics-server` for?

- A) Long-term storage
- B) Alerts
- C) Dashboards
- D) HPA and `kubectl top`

<details><summary>Answer</summary>

**D.** Not monitoring.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What applies after scraping?

- A) `metric_relabel_configs`
- B) `relabel_configs`
- C) `scrape_interval`
- D) `sd_configs`

<details><summary>Answer</summary>

**A.** To series.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is a `labelmap` of all pod labels dangerous?

- A) It is not
- B) Cardinality growth
- C) Losing targets
- D) A TLS failure

<details><summary>Answer</summary>

**B.** Other people's values.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does Prometheus need for discovery?

- A) Access to etcd
- B) Nothing
- C) RBAC rights to read objects
- D) Root on nodes

<details><summary>Answer</summary>

**C.** The API server.
→ [Expert](expert.en.md)

</details>
