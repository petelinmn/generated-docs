---
title: "Внутреннее устройство: продвинутая теория"
lang: ru
track: kafka
kind: module
doc: advanced
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Внутреннее устройство: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md).

## Разреженные индексы

```console
$ kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.index
Dumping /tmp/kafka-logs/events-0/00000000000000000000.index
offset: 19 position: 5211
offset: 29 position: 10422
offset: 39 position: 15633
offset: 49 position: 20844
offset: 59 position: 26055
```

```console
$ kafka-dump-log.sh --files /tmp/kafka-logs/events-0/00000000000000000000.timeindex
Dumping /tmp/kafka-logs/events-0/00000000000000000000.timeindex
timestamp: 1796637440477 offset: 9
timestamp: 1796637440484 offset: 329
timestamp: 1796637440485 offset: 969
timestamp: 1796637440486 offset: 1669
```

Индекс хранит точку примерно каждые `index.interval.bytes` (по умолчанию 4096): смещение → позиция в файле. Брокер двоичным поиском находит ближайшую точку и читает вперёд. Индекс по времени позволяет начать чтение с заданного момента.

## Удаление

```console
$ kafka-get-offsets.sh --bootstrap-server localhost:9092 --topic events --time earliest
events:0:0
```

```console
$ kafka-get-offsets.sh --bootstrap-server localhost:9092 --topic events --time latest
events:0:4000
```

```python
from confluent_kafka import TopicPartition
from confluent_kafka.admin import AdminClient, OffsetSpec

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
tp = TopicPartition("events", 0, 2500)
print("new low watermark:", list(admin.delete_records([tp]).values())[0].result().low_watermark)
earliest = admin.list_offsets({TopicPartition("events", 0): OffsetSpec.earliest()})
print("earliest:", list(earliest.values())[0].result().offset)
```

```text
new low watermark: 2500
earliest: 2500
```

`delete_records` двигает нижнюю границу (log start offset): записи ниже неё больше не читаются, а файлы удаляются, когда сегмент целиком оказывается ниже границы. Так же работает retention по времени и размеру — он удаляет **сегменты**, а не отдельные записи, поэтому данные живут дольше заданного срока.

## Сжатие

Тема `state` создана с `cleanup.policy=compact` и очень агрессивными настройками, чтобы увидеть очистку за секунды.

```python
from confluent_kafka import Consumer, TopicPartition

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "look", "enable.auto.commit": False})
consumer.assign([TopicPartition("state", 0, 0)])
rows = []
while True:
    m = consumer.poll(3.0)
    if m is None:
        break
    rows.append((m.offset(), m.key().decode(), m.value().decode()))
consumer.close()
print(rows)
```

До очистки и после неё:

```text
[(0, 'a', '1'), (1, 'b', '1'), (2, 'a', '2'), (3, 'c', '1'), (4, 'a', '3'), (5, 'b', '2'), (6, 'd', '1')]
[(3, 'c', '1'), (4, 'a', '3'), (5, 'b', '2'), (6, 'd', '1')]
```

Остались последние значения ключей, а смещения не перенумерованы — в них дыры. Активный сегмент не очищается, поэтому недавние дубликаты ключа в нём возможны всегда. Не рассчитывайте, что смещения идут подряд.

## Служебная тема смещений

```python
from confluent_kafka import Consumer, TopicPartition

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "billing", "enable.auto.commit": False})
consumer.commit(offsets=[TopicPartition("events", 0, 3000)], asynchronous=False)
print(consumer.committed([TopicPartition("events", 0)], timeout=10)[0].offset)
consumer.close()
```

```text
3000
```

Фиксация позиции — это обычная запись в сжатую тему `__consumer_offsets`:

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic __consumer_offsets --from-beginning --timeout-ms 6000 --formatter org.apache.kafka.tools.consumer.OffsetsMessageFormatter
{"key":{"type":1,"data":{"group":"billing","topic":"events","partition":0}},"value":{"version":4,"data":{"offset":3000,"leaderEpoch":-1,"metadata":"","commitTimestamp":1796637464056,"topicId":"syet78A1TjCtAYnEGalzUg"}}}
```

Партиция этой темы выбирается по хешу `group.id`, а лидер партиции служит координатором группы.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
