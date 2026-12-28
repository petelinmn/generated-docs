---
title: "Практикум: Kafka в Kubernetes"
lang: ru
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

# Практикум: Kafka в Kubernetes

🌐 **Русский** · [English](practice.en.md)

Оператор Strimzi, кластер из трёх контроллеров и трёх брокеров, топик через ресурс Kubernetes и проверка отправки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка: кластер и namespace

⚠️ Проверить: команды этого практикума устанавливают оператор в кластер и при его составлении не выполнялись; выводы взяты из прогона примеров [базовой части](basics.ru.md). Нужен отдельный учебный кластер kind: оператор создаёт определения ресурсов на весь кластер, а брокерам требуется несколько гигабайт памяти.

```bash
kind create cluster --name learn-kafka-k8s
export MSYS_NO_PATHCONV=1
kubectl config use-context kind-learn-kafka-k8s
kubectl create namespace learn-14
```

```text
namespace/learn-14 created
```

## Часть 1. Оператор Strimzi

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

## Часть 2. Кластер Kafka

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

## Часть 3. Топик и проверка

```bash
printf 'apiVersion: kafka.strimzi.io/v1\nkind: KafkaTopic\nmetadata:\n  name: orders\n  labels:\n    strimzi.io/cluster: my-cluster\nspec:\n  partitions: 3\n  replicas: 3\n' | kubectl apply -n learn-14 -f -
kubectl wait kafkatopic/orders --for=condition=Ready --timeout=120s -n learn-14
kubectl exec -n learn-14 my-cluster-broker-0 -- sh -c 'echo hello | /opt/kafka/bin/kafka-console-producer.sh --bootstrap-server my-cluster-kafka-bootstrap:9092 --topic orders'
kubectl exec -n learn-14 my-cluster-broker-0 -- /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server my-cluster-kafka-bootstrap:9092 --topic orders --from-beginning --max-messages 1
```

## Убрать за собой

```bash
kind delete cluster --name learn-kafka-k8s
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
