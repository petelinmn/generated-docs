---
title: "Kafka в Kubernetes: базовая теория"
lang: ru
track: kafka
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-08
---

# Kafka в Kubernetes: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Почему Kafka неудобна для Kubernetes и какие ресурсы использует Strimzi.

## Адреса брокеров

Клиент сначала подключается к bootstrap-адресу, получает метаданные и дальше обращается к брокерам по тем адресам, которые они объявили (advertised listeners):

```python
from confluent_kafka.admin import AdminClient

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
metadata = admin.list_topics(timeout=10)
for broker in metadata.brokers.values():
    print("broker", broker.id, "advertises", f"{broker.host}:{broker.port}")
```

```text
broker 1 advertises localhost:9092
```

Если объявленный адрес недоступен клиенту, bootstrap пройдёт, а запись и чтение зависнут. Это самая частая ошибка при доступе к Kafka извне кластера.

## Установка Strimzi

```bash
kubectl create namespace kafka
kubectl create -f 'https://strimzi.io/install/latest?namespace=kafka' -n kafka
kubectl wait kafka/my-cluster --for=condition=Ready --timeout=300s -n kafka   # after applying a cluster
```

Версия 1.3.1 поддерживает Kafka 4.2.x и 4.3.x и проверялась на Kubernetes 1.32–1.37. Для воспроизводимости в рабочей среде ставьте конкретный релиз, а не `latest`.

> ⚠️ Проверить: 

## Кластер

```yaml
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
        size: 20Gi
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
        size: 100Gi
        kraftMetadata: shared
---
apiVersion: kafka.strimzi.io/v1
kind: Kafka
metadata:
  name: my-cluster
spec:
  kafka:
    version: 4.3.1
    metadataVersion: 4.3-IV0
    listeners:
      - name: tls
        port: 9093
        type: internal
        tls: true
        authentication:
          type: tls
    authorization:
      type: simple
    rack:
      topologyKey: topology.kubernetes.io/zone
    config:
      default.replication.factor: 3
      min.insync.replicas: 2
      offsets.topic.replication.factor: 3
      transaction.state.log.replication.factor: 3
      transaction.state.log.min.isr: 2
  entityOperator:
    topicOperator: {}
    userOperator: {}
```

`KafkaNodePool` описывает группу узлов с одной ролью и своими томами; `Kafka` — общие настройки. Три контроллера дают кворум, три брокера — три реплики.

> ⚠️ Проверить: 

## Темы и пользователи

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaTopic
metadata:
  name: orders
  labels:
    strimzi.io/cluster: my-cluster
spec:
  partitions: 12
  replicas: 3
  config:
    retention.ms: 604800000
```

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaUser
metadata:
  name: billing
  labels:
    strimzi.io/cluster: my-cluster
spec:
  authentication:
    type: tls
  authorization:
    type: simple
    acls:
      - resource: {type: topic, name: orders}
        operations: [Read, Describe]
      - resource: {type: group, name: billing}
        operations: [Read]
```

Topic Operator и User Operator синхронизируют эти ресурсы с кластером; секрет с сертификатом пользователя создаётся автоматически. Менять те же темы в обход ресурсов не стоит: оператор вернёт значения из манифеста.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Репликация и доступность](../../modules/07-replication-and-availability/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [13 · Внутреннее устройство](../../modules/13-internals/overview.ru.md)
- [Kubernetes: хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- [Kubernetes: CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [OpenSearch в Kubernetes](../../../opensearch/modules/14-kubernetes/overview.ru.md)

## Источники

- [Strimzi supported versions](https://strimzi.io/downloads/)
- [Strimzi quickstart](https://strimzi.io/quickstarts/)
- [Persistent cluster example 1.3.1](https://github.com/strimzi/strimzi-kafka-operator/blob/1.3.1/examples/kafka/kafka-persistent.yaml)
- [Deploying and managing Strimzi](https://strimzi.io/docs/operators/latest/deploying)
