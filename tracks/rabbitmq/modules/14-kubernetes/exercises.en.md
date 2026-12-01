---
title: "Exercises: RabbitMQ on Kubernetes"
lang: en
track: rabbitmq
kind: module
doc: exercises
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# Exercises: RabbitMQ on Kubernetes

🌐 [Русский](exercises.ru.md) · **English**

> A disposable cluster only (kind, k3s). The operator installs CRDs and cluster-wide permissions.

## 1. 🟢 Deploy a cluster

**Task:** bring up three nodes.

<details><summary>Solution</summary>

The steps from [basics](basics.en.md). Check: `kubectl exec demo-server-0 -c rabbitmq -- rabbitmqctl cluster_status` — three nodes.

</details>

## 2. 🟡 Delete a pod

**Task:** make sure broker objects survive pod recreation.

<details><summary>Solution</summary>

Create a vhost, run `kubectl delete pod demo-server-0`, wait for `Ready` and check `rabbitmqctl list_vhosts`.

</details>

## 3. 🟡 Try to shrink the cluster

**Task:** find where the refusal reason shows up.

<details><summary>Solution</summary>

`kubectl patch rabbitmqcluster demo --type=merge -p '{"spec":{"replicas":1}}'`, then `kubectl get events`. Set `3` back.

</details>

## 4. 🔴 Protect against simultaneous stops

**Task:** write a PodDisruptionBudget for the cluster pods.

<details><summary>Solution</summary>

```yaml
apiVersion: policy/v1
kind: PodDisruptionBudget
metadata:
  name: demo
spec:
  maxUnavailable: 1
  selector:
    matchLabels:
      app.kubernetes.io/name: demo
```

</details>
