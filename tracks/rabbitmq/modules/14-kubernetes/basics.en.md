---
title: "RabbitMQ on Kubernetes: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# RabbitMQ on Kubernetes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The commands ran on a disposable k3s (Kubernetes 1.34.1) in a container. Do not try them on a shared cluster first: the operator installs CRDs and cluster-wide permissions.

## Installation

First cert-manager, then the operator:
```bash
kubectl apply -f https://github.com/cert-manager/cert-manager/releases/latest/download/cert-manager.yaml
kubectl -n cert-manager rollout status deploy/cert-manager-webhook
kubectl apply -f "https://github.com/rabbitmq/cluster-operator/releases/latest/download/cluster-operator.yml"
kubectl -n rabbitmq-system rollout status deploy/rabbitmq-cluster-operator
```

Without cert-manager the operator manifest applies only partially (`no matches for kind "Certificate"`), and the operator pod stays in `ContainerCreating`.

> `latest` links are handy for experiments; pin versions in production.

## The first cluster
```yaml
apiVersion: rabbitmq.com/v1beta1
kind: RabbitmqCluster
metadata:
  name: demo
spec:
  replicas: 3
  resources:
    requests: {cpu: 200m, memory: 1Gi}
    limits: {cpu: "1", memory: 1Gi}
  persistence:
    storage: 1Gi
  rabbitmq:
    additionalPlugins: [rabbitmq_shovel]
    additionalConfig: |
      disk_free_limit.absolute = 500MB
```

```bash
kubectl apply -f cluster.yaml
kubectl wait rabbitmqcluster/demo --for=condition=AllReplicasReady --timeout=420s
```

The operator created: the `demo-server` StatefulSet with three pods, the `demo` service (ports 5672, 15672, 15692), the headless `demo-nodes` service, ConfigMaps with configuration and plugins, the `demo-default-user` and `demo-erlang-cookie` secrets, and a `persistence-demo-server-N` volume per pod.

## Access

Credentials are in the `demo-default-user` secret (keys `username`, `password`, `host`, `port`, `connection_string` and others):
```bash
kubectl get secret demo-default-user -o jsonpath='{.data.username}' | base64 -d
kubectl port-forward svc/demo 15672:15672
```

## Related materials

- [Clustering](../08-clustering/basics.en.md)
