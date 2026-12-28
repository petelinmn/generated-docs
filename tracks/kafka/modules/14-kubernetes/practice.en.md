---
title: "Practicum: Kafka on Kubernetes"
lang: en
track: kafka
kind: module
doc: practice
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.4.0; Kubernetes 1.34 (kind)"
status: draft
updated: 2026-12-28
---

# Practicum: Kafka on Kubernetes

🌐 [Русский](practice.ru.md) · **English**

The Strimzi operator, a cluster of three controllers and three brokers, a topic as a Kubernetes resource and a produce-consume check. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: a cluster and a namespace

⚠️ Check: the commands of this practicum install an operator into a cluster and were not run while it was written; the outputs come from the runs of the [basics](basics.en.md) examples. Use a separate practice kind cluster: the operator creates cluster-wide resource definitions and the brokers need several gigabytes of memory.

```bash
kind create cluster --name learn-kafka-k8s
export MSYS_NO_PATHCONV=1
kubectl config use-context kind-learn-kafka-k8s
kubectl create namespace learn-14
```

```text
namespace/learn-14 created
```

## Part 1. The Strimzi operator

```bash
curl -sL https://github.com/strimzi/strimzi-kafka-operator/releases/download/1.4.0/strimzi-cluster-operator-1.4.0.yaml \
  | sed 's/namespace: .*/namespace: learn-14/' | kubectl create -f - -n learn-14
kubectl wait deployment/strimzi-cluster-operator --for=condition=Available --timeout=240s -n learn-14
```

```text
...
customresourcedefinition.apiextensions.k8s.io/kafkabridges.kafka.strimzi.io created
deployment.apps/strimzi-cluster-operator condition met
```

## Part 2. The Kafka cluster

```bash
cat > kafka.yaml <<'EOF'
apiVersion: kafka.strimzi.io/v1
kind: KafkaNodePool
metadata:
  name: controller
  labels:
    strimzi.io/cluster: my-cluster
spec:
  replicas: 3
  roles: [controller]
  storage:
    type: jbod
    volumes:
      - id: 0
        type: persistent-claim
        size: 1Gi
        kraftMetadata: shared
---
apiVersion: kafka.strimzi.io/v1
kind: KafkaNodePool
metadata:
  name: broker
  labels:
    strimzi.io/cluster: my-cluster
spec:
  replicas: 3
  roles: [broker]
  storage:
    type: jbod
    volumes:
      - id: 0
        type: persistent-claim
        size: 1Gi
---
apiVersion: kafka.strimzi.io/v1
kind: Kafka
metadata:
  name: my-cluster
spec:
  kafka:
    listeners:
      - name: plain
        port: 9092
        type: internal
        tls: false
  entityOperator:
    topicOperator: {}
EOF
kubectl apply -n learn-14 -f kafka.yaml
kubectl wait kafka/my-cluster --for=condition=Ready --timeout=600s -n learn-14
kubectl get pods -n learn-14
```

## Part 3. A topic and a check

```bash
printf 'apiVersion: kafka.strimzi.io/v1\nkind: KafkaTopic\nmetadata:\n  name: orders\n  labels:\n    strimzi.io/cluster: my-cluster\nspec:\n  partitions: 3\n  replicas: 3\n' | kubectl apply -n learn-14 -f -
kubectl wait kafkatopic/orders --for=condition=Ready --timeout=120s -n learn-14
kubectl exec -n learn-14 my-cluster-broker-0 -- sh -c 'echo hello | /opt/kafka/bin/kafka-console-producer.sh --bootstrap-server my-cluster-kafka-bootstrap:9092 --topic orders'
kubectl exec -n learn-14 my-cluster-broker-0 -- /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server my-cluster-kafka-bootstrap:9092 --topic orders --from-beginning --max-messages 1
```

## Cleaning up

```bash
kind delete cluster --name learn-kafka-k8s
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
