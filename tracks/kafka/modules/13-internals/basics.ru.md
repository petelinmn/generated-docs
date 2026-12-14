---
title: "Внутреннее устройство: базовая теория"
lang: ru
track: kafka
kind: module
doc: basics
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Внутреннее устройство: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Топик `events` с одной партицией и маленькими сегментами (`segment.bytes=1048576`), чтобы их было видно. Каталог данных задаётся параметром `log.dirs`; в используемом здесь контейнере это `/tmp/kafka-logs`.

## Запись данных

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092", "linger.ms": 50, "batch.num.messages": 10})
for i in range(4000):
    producer.produce("events", key=f"user-{i % 5}", value=b"x" * 500)
    producer.poll(0)
producer.flush()
print("sent")
```

```text
sent
```

4000 записей по 500 байт — около двух мегабайт.

## Партиция на диске

```console
$ ls -1 /tmp/kafka-logs/events-0
00000000000000000000.index
00000000000000000000.log
00000000000000000000.timeindex
00000000000000002010.index
00000000000000002010.log
00000000000000002010.snapshot
00000000000000002010.timeindex
leader-epoch-checkpoint
partition.metadata
```

Имя сегмента — смещение его первой записи. `.log` содержит данные, `.index` и `.timeindex` — индексы, `leader-epoch-checkpoint` — историю лидеров, `partition.metadata` — идентификатор темы. Запись идёт только в последний, активный сегмент.

## Пакеты, а не сообщения

```console
$ kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.log
Dumping /tmp/kafka-logs/events-0/00000000000000000000.log
Log starting offset: 0
baseOffset: 0 lastOffset: 9 count: 10 baseSequence: -1 lastSequence: -1 producerId: -1 producerEpoch: -1 partitionLeaderEpoch: 0 isTransactional: false isControl: false d ...
baseOffset: 10 lastOffset: 19 count: 10 baseSequence: -1 lastSequence: -1 producerId: -1 producerEpoch: -1 partitionLeaderEpoch: 0 isTransactional: false isControl: false ...
```

Строка `baseOffset … lastOffset` — один пакет: у него общий заголовок, CRC и сжатие. Здесь в пакете до 10 записей, потому что так настроен продюсер. Маленькие пакеты — это накладные расходы на диске и в сети.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Темы и хранение](../../modules/04-topics-and-retention/overview.ru.md)
- [07 · Репликация и доступность](../../modules/07-replication-and-availability/overview.ru.md)
- [10 · Производительность](../../modules/10-performance/overview.ru.md)
- [Linux: память и производительность](../../../linux/modules/15-performance-troubleshooting/overview.ru.md)
- [PostgreSQL: резервные копии и WAL](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)

## Источники

- [Log implementation](https://kafka.apache.org/43/documentation/#log)
- [Design: persistence and efficiency](https://kafka.apache.org/43/documentation/#design)
- [KRaft operations](https://kafka.apache.org/43/documentation/#kraft)
- [Topic configs](https://kafka.apache.org/43/documentation/#topicconfigs)
