---
title: "RabbitMQ on Kubernetes: advanced"
lang: en
track: rabbitmq
kind: module
doc: advanced
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# RabbitMQ on Kubernetes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Configuration

The operator writes its own settings and your `additionalConfig` into the `demo-server-conf` ConfigMap. A fragment from the experiment:
```text
# operatorDefaults.conf
disk_free_limit.absolute                 = 2GB
cluster_partition_handling               = pause_minority
cluster_formation.peer_discovery_backend = rabbit_peer_discovery_k8s
# userDefinedConfiguration.conf
total_memory_available_override_value    = 858993460
disk_free_limit.absolute                 = 500MB
```

`total_memory_available_override_value` here is 80% of the `1Gi` limit: the broker treats that as available, not the Kubernetes node memory. The `disk_free_limit` line overrides the operator's 2GB; with a 1Gi volume the disk alarm would fire without it.

## Image and version

Without `spec.image` the cluster got `rabbitmq:4.3.4-management`, although the `4-management` image used in the other modules gave 4.4.1 at the same time. The operator chooses the version; set it explicitly if it matters.

## Stopping and upgrading

The pod has a `preStop`: `rabbitmq-upgrade await_online_quorum_plus_one`, then `drain`. `terminationGracePeriodSeconds` is 604800 seconds (7 days): a node is not stopped while queues could lose quorum. The StatefulSet strategy is `RollingUpdate`.

## Scaling

The operator rejected scaling from 3 to 1 replicas and kept all pods:
```text
Warning  UnsupportedOperation  Cluster Scale down not supported; tried to scale cluster from 3 nodes to 1 nodes
ReconcileSuccess=False UnsupportedOperation
```

## Resilience and deletion

A deleted `demo-server-0` pod was recreated with the same name and volume; the previously created `keep` vhost remained.

`kubectl delete rabbitmqcluster demo` removed the pods **and the PVCs with data**. Export definitions and move messages before deleting.

The operator created no PodDisruptionBudget in this experiment — add one yourself.
