---
title: "Kafka CLI: продвинутая теория"
lang: ru
track: kafka
kind: library
doc: advanced
slug: kafka-cli
part: 1
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-08
---

# Kafka CLI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Сброс смещений

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group billing --topic orders --reset-offsets --to-earliest --dry-run
GROUP           TOPIC           PARTITION  NEW-OFFSET
billing         orders          0          0
billing         orders          1          0
billing         orders          2          0
```

`--dry-run` ничего не меняет, а только показывает новые позиции. Выполнение:

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group billing --topic orders:0 --reset-offsets --shift-by -1 --execute
GROUP           TOPIC           PARTITION  NEW-OFFSET
billing         orders          0          0
```

Группа должна быть неактивна (все потребители остановлены). Другие цели: `--to-latest`, `--to-offset`, `--to-datetime`, `--by-duration PT1H`.

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --list
console-consumer-86252
billing
```

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --describe --group billing --state
GROUP COORDINATOR (ID) ASSIGNMENT-STRATEGY STATE #MEMBERS
billing localhost:9092 (1) - Empty 0
Consumer group 'billing' has no active members.
```

## Изменение темы

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --alter --topic orders --partitions 4
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --alter --topic orders --partitions 2
Error while executing topic command : The topic orders currently has 4 partition(s); 2 would not be an increase.
```

Увеличить число партиций можно, уменьшить нельзя. После увеличения тот же ключ может попадать в другую партицию, а порядок по ключу нарушается.

## Настройки

```console
$ kafka-configs.sh --bootstrap-server localhost:9092 --alter --entity-type topics --entity-name orders --add-config retention.ms=3600000
Completed updating config for topic orders.
```

```console
$ kafka-configs.sh --bootstrap-server localhost:9092 --describe --entity-type topics --entity-name orders
Dynamic configs for topic orders are:
  retention.ms=3600000
```

```console
$ kafka-configs.sh --bootstrap-server localhost:9092 --alter --entity-type topics --entity-name orders --delete-config retention.ms
Completed updating config for topic orders.
```

`--add-config` переопределяет значение для объекта, `--delete-config` возвращает значение по умолчанию. `--describe --all` показывает все действующие настройки и их источник.

## Смещения и удаление записей

```console
$ kafka-get-offsets.sh --bootstrap-server localhost:9092 --topic orders
orders:0:2
orders:1:0
orders:2:3
orders:3:0
```

```json
{"partitions":[{"topic":"orders","partition":0,"offset":1}],"version":1}
```

```console
$ kafka-delete-records.sh --bootstrap-server localhost:9092 --offset-json-file /tmp/delete.json
Executing records delete operation
Records delete operation completed:
partition: orders-0	low_watermark: 1
```

Удаление необратимо: записи ниже указанного смещения больше не читаются.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы Kafka](../../modules/01-kafka-basics/overview.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [09 · Мониторинг](../../modules/09-monitoring/overview.ru.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- [Linux: обработка текста и конвейеры](../../../linux/modules/05-text-processing/overview.ru.md)

## Источники

- [Basic Kafka operations](https://kafka.apache.org/43/documentation/#basic_ops)
- [Kafka quickstart](https://kafka.apache.org/43/documentation/#quickstart)
- [Security: client configuration](https://kafka.apache.org/43/documentation/#security_configclients)
