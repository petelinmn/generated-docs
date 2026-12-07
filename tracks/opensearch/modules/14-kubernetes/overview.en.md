---
title: "OpenSearch on Kubernetes"
lang: en
track: opensearch
kind: module
doc: overview
slug: 14-kubernetes
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-07
---

# OpenSearch on Kubernetes

🌐 [Русский](overview.ru.md) · **English**

> Deploying a search cluster on Kubernetes: the operator, persistent volumes, memory, restarts without losing availability.

## In short

OpenSearch is a stateful application: nodes need stable names, their own disks and coordinated restarts. A StatefulSet and the opensearch-k8s-operator take care of that: from an `OpenSearchCluster` resource the operator creates nodes, certificates and Dashboards. The cluster API behaviour was run on a single OpenSearch 3.10.1 node; **the operator and the manifests were not run on Kubernetes** and follow the 3.0.0 documentation.

## Key ideas

- Data lives on persistent volumes, not in the pod.
- Three cluster-manager-eligible nodes survive the loss of one.
- The JVM heap is about half of the container memory.
- Restarts go one node at a time, waiting for `green`.
- Replicas and snapshots protect against different failures; you need both.

## Minimal example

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

## When to use and when not

| Option | When it fits |
|---|---|
| A managed service | no team ready to operate a cluster |
| The operator | your own Kubernetes, several clusters, regular upgrades |
| A Helm chart without the operator | a simple install, operations done by hand |
| Virtual machines | no experience with Kubernetes or its storage |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | what a search cluster needs and the operator manifest |
| [2. Advanced theory](advanced.en.md) | node pools, memory, disks, restarts and draining |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch 14-kubernetes level 5` |
| 6. Tests | not created yet — `/learn opensearch 14-kubernetes level 6` |

## Related materials

- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- [12 · Monitoring and snapshots](../../modules/12-monitoring-and-snapshots/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [Kubernetes: storage](../../../kubernetes/modules/08-storage/overview.en.md)
- [Kubernetes: workloads](../../../kubernetes/modules/12-workloads/overview.en.md)
- [Kubernetes: CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
