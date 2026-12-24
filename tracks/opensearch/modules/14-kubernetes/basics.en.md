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
updated: 2026-12-24
---

# OpenSearch on Kubernetes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 07](../07-cluster-and-shards/basics.en.md) a cluster of three nodes was started with Docker commands and in [module 12](../12-monitoring-and-snapshots/basics.en.md) the snapshot directory was created by hand. In a company nodes usually live in Kubernetes where a process can be restarted at any moment and the disk must remain. The module explains what an OpenSearch cluster needs from Kubernetes and how the operator describes it. By the end of the module the reader can:

- name the Kubernetes mechanisms a stateful cluster stands on (StatefulSet, PersistentVolumeClaim, PodDisruptionBudget);
- explain why an operator is needed and what `OpenSearchCluster` is;
- read a cluster manifest and understand what node pools and roles mean;
- know about `vm.max_map_count` and self-signed demo certificates.

## The model: a manager who remembers the order

OpenSearch is a **stateful** application: each node needs a permanent name and its own disk and they must be restarted one at a time. An ordinary Deployment does not suit this. A **StatefulSet** gives nodes stable names and volumes and an **operator** is a program in the cluster that knows how to correctly create and update such a cluster: from the description in the `OpenSearchCluster` resource it creates the StatefulSet, services and certificates and performs a rolling update. An analogy: a dispatcher who does not just start vehicles but makes sure that no more than one leaves on a trip at a time.

```mermaid
flowchart LR
  YAML["OpenSearchCluster manifest"] --> OP[operator]
  OP --> STS["StatefulSet: search-nodes-0..2"]
  STS --> PVC["PersistentVolumeClaim per node"]
  OP --> PDB[PodDisruptionBudget]
  OP --> SVC[Service search]
  CM[cert-manager] -.->|webhook certificate| OP
```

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

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| development and learning | one node in Docker ([track overview](../../overview.en.md#environment)) | an operator: it does not support single-node clusters |
| a production cluster in Kubernetes | an operator and `OpenSearchCluster` | a hand-written StatefulSet |
| a managed service, nodes need no maintenance | a cloud OpenSearch Service ([cloud](../../../cloud/overview.en.md)) | an operator: updates and disks are yours |
| a shared directory for snapshots is needed | object storage | a local directory of a pod |
| nodes in different zones | topology spread and pod anti-affinity | all nodes on one machine |

Comparison with analogues: for [Kafka](../../../kafka/overview.en.md) and [PostgreSQL](../../../postgresql/overview.en.md) in Kubernetes operators with the same range of tasks (disks, rolling updates, certificates) are also used; general notions are in the [Kubernetes](../../../kubernetes/modules/19-crd-and-operators/overview.en.md) track.

## Try it yourself

1. Why does the manifest from the example require at least three nodes?
2. What happens to the data of a node if the pod is recreated?
3. Why is cert-manager needed before installing the version 3 operator?

<details>
<summary>Answers</summary>

1. Three nodes with the role `cluster_manager` form a quorum: the cluster can still elect a cluster manager when one of the three is unavailable; single-node clusters are not supported by the operator (see the text above and [module 07](../07-cluster-and-shards/basics.en.md)).
2. Data lies on a `PersistentVolumeClaim` created from the StatefulSet template: a recreated pod gets the same name and the same volume.
3. The version 3 chart installs a validating webhook whose certificate is issued by cert-manager.

</details>

> ⚠️ Check: the operator, cert-manager and the manifest in this module were not run; the description is built on the operator 3.0.0 guide and the answers above are derived from it and from the text of the module.

## Summary

- A cluster needs permanent node names, its own disk for each, a configured `vm.max_map_count` and a limit of simultaneous stops.
- A StatefulSet gives names and volumes, a PodDisruptionBudget does not allow stopping too many and the operator assembles everything from one `OpenSearchCluster` description.
- The minimal operator cluster is three nodes; demo certificates suit only learning.
- Image versions are taken from the list of published ones; before production use the manifest is checked in a test cluster.

**Next:** OpenSearch is a fork of Elasticsearch and the documentation of one is often applied to the other. How the products differ and how to carry knowledge and data over — in [module 15](../15-elasticsearch/basics.en.md).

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
