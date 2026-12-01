---
title: "RabbitMQ on Kubernetes"
lang: en
track: rabbitmq
kind: module
doc: overview
slug: 14-kubernetes
part: 3
levels: [1, 2, 3, 4]
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# RabbitMQ on Kubernetes

🌐 [Русский](overview.ru.md) · **English**

> The Cluster Operator deploys and maintains a RabbitMQ cluster from a `RabbitmqCluster` resource.

## Key ideas

- You describe the desired cluster; the operator creates a StatefulSet, services, secrets, configuration and volumes.
- Current operator versions need cert-manager.
- The replica count cannot be reduced.
- Deleting the cluster resource deletes the data volumes too.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | installation, first cluster, access |
| [2. Advanced theory](advanced.en.md) | configuration, upgrades, scaling, deletion |
| [3. Expert theory](expert.en.md) | resource fields, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rabbitmq 14-kubernetes level 5` |
| 6. Tests | not created yet — `/learn rabbitmq 14-kubernetes level 6` |

## Related materials

- Prerequisites: [08 · Clustering](../08-clustering/overview.en.md), [13 · Internals](../13-internals/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
