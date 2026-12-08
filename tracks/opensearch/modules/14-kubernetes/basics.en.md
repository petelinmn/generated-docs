---
title: "OpenSearch on Kubernetes: basics"
lang: en
track: opensearch
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-08
---

# OpenSearch on Kubernetes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What the cluster needs and how to describe it with the operator's resource.

## What the cluster needs from Kubernetes

| Need | Mechanism |
|---|---|
| Stable node names | a StatefulSet and a headless Service |
| A disk per node | a PersistentVolumeClaim from a template |
| `vm.max_map_count` of at least 262144 | an OS node setting or a privileged init container |
| Nodes on different machines and zones | pod anti-affinity, topology spread |
| A limit on simultaneous stops | a PodDisruptionBudget |

By default the operator sets `vm.max_map_count` with an init container; `general.setVMMaxMapCount: false` turns that off when the nodes are already configured.

> ⚠️ Check: the operator behaviour follows the 3.0.0 documentation and was not tried in a cluster.

## Installing the operator

The version 3 chart installs a validating webhook whose certificate is issued by cert-manager, so cert-manager goes first.

```bash
helm repo add jetstack https://charts.jetstack.io
helm install cert-manager jetstack/cert-manager --namespace cert-manager --create-namespace --set crds.enabled=true

helm repo add opensearch-operator https://opensearch-project.github.io/opensearch-k8s-operator/
helm install opensearch-operator opensearch-operator/opensearch-operator
```

> ⚠️ Check: the commands are taken from the documentation and were not executed.

## A minimal cluster

```yaml
apiVersion: opensearch.org/v1
kind: OpenSearchCluster
metadata:
  name: search
  namespace: learn-os
spec:
  general:
    serviceName: search
    version: "3.10.1"
  dashboards:
    enable: true
    version: "3.10.0"
    replicas: 1
  nodePools:
    - component: nodes
      replicas: 3
      diskSize: "30Gi"
      resources:
        requests: {cpu: "1", memory: "4Gi"}
        limits: {memory: "4Gi"}
      roles: ["cluster_manager", "data"]
```

The three nodes combine the manager and data roles. The operator does not support single-node clusters. Without TLS settings in the manifest the demo certificates are used — fine for learning only. Take the OpenSearch and Dashboards versions from the list of published images.

> ⚠️ Check: the manifest was only checked to be valid YAML; it was not applied to a cluster.

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- [12 · Monitoring and snapshots](../../modules/12-monitoring-and-snapshots/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [Kubernetes: storage](../../../kubernetes/modules/08-storage/overview.en.md)
- [Kubernetes: workloads](../../../kubernetes/modules/12-workloads/overview.en.md)
- [Kubernetes: CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)

## Sources

- [OpenSearch operator user guide 3.0.0](https://github.com/opensearch-project/opensearch-k8s-operator/blob/v3.0.0/docs/userguide/main.md)
- [OpenSearch Kubernetes Operator 3.0 GA](https://opensearch.org/blog/opensearch-kubernetes-operator-3-0-is-now-generally-available/)
- [Cluster formation: voting and quorums](https://docs.opensearch.org/latest/tuning-your-cluster/index/)
- [Rolling upgrade](https://docs.opensearch.org/latest/install-and-configure/upgrade-opensearch/rolling-upgrade/)
