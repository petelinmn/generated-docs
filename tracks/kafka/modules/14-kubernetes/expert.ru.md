---
title: "Kafka в Kubernetes: экспертная теория"
lang: ru
track: kafka
kind: module
doc: expert
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-08
---

# Kafka в Kubernetes: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Порядок обновления

1. Обновить оператор Strimzi (он должен поддерживать текущую версию Kafka).
2. Поднять `spec.kafka.version`: брокеры перезапускаются по одному.
3. Убедиться, что всё стабильно, и только потом поднять `metadataVersion`.

```console
$ kafka-features.sh --bootstrap-server localhost:9092 describe
Feature: metadata.version SupportedMinVersion: 3.3-IV3 SupportedMaxVersion: 4.3-IV0 FinalizedVersionLevel: 4.3-IV0
```

Пока `metadataVersion` старая, можно откатить бинарную версию; после повышения откат, как правило, невозможен.

> ⚠️ Проверить: 

## Масштабирование и балансировка

Новый брокер пуст: существующие партиции сами на него не переедут. Strimzi использует Cruise Control: его включают в `spec.cruiseControl`, а ресурс `KafkaRebalance` запрашивает план, который одобряют перед выполнением. Перед уменьшением числа брокеров партиции с них нужно убрать. Увеличение числа партиций темы меняет распределение ключей, а уменьшить его нельзя.

> ⚠️ Проверить: 

## Ресурсы и мониторинг

- Куче брокера обычно хватает нескольких гигабайт (`jvmOptions`), остальная память контейнера — страничный кэш: см. [внутреннее устройство](../13-internals/overview.ru.md).
- Лимит CPU вызывает throttling и рост задержек репликации.
- Метрики включаются через `metricsConfig`; отставание групп собирает Kafka Exporter (`spec.kafkaExporter`).
- Главные сигналы: under-replicated и under-min-ISR партиции, отставание, заполнение дисков, доступность контроллера.

> ⚠️ Проверить: 

## Подвохи

- Удаление `KafkaTopic` удаляет тему с данными.
- Удаление CRD при удалении оператора удаляет все кластеры, описанные этими ресурсами.
- Anti-affinity без явной настройки не гарантирует разных узлов.
- PodDisruptionBudget ограничивает только добровольные вытеснения.
- Старые примеры с `v1beta2`, ZooKeeper или StatefulSet не соответствуют актуальным версиям: берите примеры из того же релиза, что и оператор.
- Сертификаты кластера имеют срок действия; клиентам нужно обновлять доверенный CA.

## Вопросы с собеседований

<details><summary>1. Почему bootstrap работает, а отправка зависает?</summary>

Объявленные адреса недоступны.

→ [основы](basics.ru.md#адреса-брокеров)

</details>

<details><summary>2. Что описывает `KafkaNodePool`?</summary>

Группу узлов с ролями и томами.

→ [основы](basics.ru.md#кластер)

</details>

<details><summary>3. Что случится при ручном изменении темы, управляемой оператором?</summary>

Вернётся значение манифеста.

→ [основы](basics.ru.md#темы-и-пользователи)

</details>

<details><summary>4. Минусы listener `loadbalancer`?</summary>

Балансировщик на каждый брокер стоит денег.

→ [продвинутая](advanced.ru.md#типы-listeners)

</details>

<details><summary>5. Что даёт `rack`?</summary>

Реплики в разных зонах.

→ [продвинутая](advanced.ru.md#зоны)

</details>

<details><summary>6. Когда можно перезапустить брокер при RF=3 и min.isr=2?</summary>

Когда остальные реплики синхронны.

→ [продвинутая](advanced.ru.md#безопасный-перезапуск)

</details>

<details><summary>7. Почему `metadataVersion` поднимают последней?</summary>

После этого откат затруднён.

→ [эксперт](expert.ru.md#порядок-обновления)

</details>

<details><summary>8. Переедут ли партиции на новый брокер сами?</summary>

Нет.

→ [эксперт](expert.ru.md#масштабирование-и-балансировка)

</details>

<details><summary>9. Что происходит при удалении `KafkaTopic`?</summary>

Тема удаляется.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
