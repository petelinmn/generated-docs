---
title: "Kafka CLI: базовая теория"
lang: ru
track: kafka
kind: library
doc: basics
slug: kafka-cli
part: 1
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-08
---

# Kafka CLI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Команды запускают внутри контейнера брокера или из распакованного дистрибутива (в Windows: `bin\windows\*.bat`).

## Темы

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --create --topic orders --partitions 3 --replication-factor 1
Created topic orders.
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --list
orders
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --describe --topic orders
Topic: orders	PartitionCount: 3	ReplicationFactor: 1	Configs: min.insync.replicas=1
	Topic: orders	Partition: 0	Leader: 1	Replicas: 1	Isr: 1
	Topic: orders	Partition: 1	Leader: 1	Replicas: 1	Isr: 1
	Topic: orders	Partition: 2	Leader: 1	Replicas: 1	Isr: 1
```

`Leader`, `Replicas` и `Isr` — номера брокеров.

## Отправка

```console
$ printf 'ann:order-1\nbob:order-2\nann:order-3\n' | kafka-console-producer.sh --bootstrap-server localhost:9092 --topic orders \
    --reader-property parse.key=true --reader-property key.separator=:
```

Каждая строка — одно сообщение. Без `parse.key` ключа нет.

## Чтение

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic orders --from-beginning --max-messages 3 --formatter-property print.key=true --formatter-property print.partition=true --formatter-property print.offset=true
Partition:0	Offset:0	bob	order-2
Partition:2	Offset:0	ann	order-1
Partition:2	Offset:1	ann	order-3
Processed a total of 3 messages
```

Порядок гарантирован только внутри партиции. `--from-beginning` действует, когда у группы нет сохранённой позиции. Конкретную запись читают так:

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic orders --partition 2 --offset 1 --max-messages 1
order-3
Processed a total of 1 messages
```

## Группы потребителей

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic orders --group billing --from-beginning --max-messages 3
order-2
order-1
order-3
Processed a total of 3 messages
```

Затем в тему добавили ещё две записи:

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --describe --group billing
GROUP    TOPIC   PARTITION CURRENT-OFFSET LOG-END-OFFSET LAG
billing  orders  0         1              2              1
billing  orders  1         0              0              0
billing  orders  2         2              3              1
Consumer group 'billing' has no active members.
```

`LAG` — сколько записей группа ещё не обработала: разница между концом партиции и зафиксированным смещением.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы Kafka](../../modules/01-kafka-basics/overview.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [09 · Мониторинг](../../modules/09-monitoring/overview.ru.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- [Linux: обработка текста и конвейеры](../../../linux/modules/05-text-processing/overview.ru.md)

## Источники

- [Basic Kafka operations](https://kafka.apache.org/43/documentation/#basic_ops)
- [Kafka quickstart](https://kafka.apache.org/43/documentation/#quickstart)
- [Security: client configuration](https://kafka.apache.org/43/documentation/#security_configclients)
