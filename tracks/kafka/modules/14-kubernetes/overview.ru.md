---
title: "Kafka в Kubernetes"
lang: ru
track: kafka
kind: module
doc: overview
slug: 14-kubernetes
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-28
---

# Kafka в Kubernetes

🌐 **Русский** · [English](overview.en.md)

> Как запускают Kafka в Kubernetes: оператор Strimzi, адреса брокеров, тома, зоны и обновления без остановки.

## Коротко

Брокеры Kafka не взаимозаменяемы: у каждого свои идентификатор, адрес и данные, а клиент подключается к конкретному лидеру партиции. Поэтому вручную собирать кластер из Deployment и Service нельзя, а оператор Strimzi делает это по декларативным ресурсам. Проверки метаданных выполнены на одном брокере Kafka 4.3.1 в Docker; **Strimzi и манифесты в Kubernetes не запускались** и взяты из документации и примеров версии 1.3.1.

## Ключевые идеи

- Клиенту нужен адрес каждого брокера, а не только общий.
- Данные брокера живут на постоянном томе.
- Три реплики, `min.insync.replicas=2` и разные зоны.
- Перезапуски только по одному и когда это безопасно.
- Темы и пользователи тоже описываются ресурсами.

## Минимальный пример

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

## Когда использовать и когда нет

| Вариант | Когда подходит |
|---|---|
| Управляемый сервис (в том числе облачный) | не хотите эксплуатировать брокеры |
| Strimzi | уже есть Kubernetes и команда, понимающая Kafka |
| Виртуальные машины | большие кластеры с локальными дисками без опыта stateful в Kubernetes |
| Одиночный контейнер | только разработка и тесты |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | особенности Kafka в кластере и ресурсы Strimzi |
| [2. Продвинутая теория](advanced.ru.md) | listeners, хранилище, зоны, безопасные перезапуски и обновления |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka 14-kubernetes level 5` |
| 6. Тесты | пока не создан — `/learn kafka 14-kubernetes level 6` |

## Связанные материалы

- [07 · Репликация и доступность](../../modules/07-replication-and-availability/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [13 · Внутреннее устройство](../../modules/13-internals/overview.ru.md)
- [Kubernetes: хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- [Kubernetes: CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [OpenSearch в Kubernetes](../../../opensearch/modules/14-kubernetes/overview.ru.md)
