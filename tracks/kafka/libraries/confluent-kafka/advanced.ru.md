---
title: "confluent-kafka: продвинутая теория"
lang: ru
track: kafka
kind: library
doc: advanced
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-08
---

# confluent-kafka: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Переполнение очереди

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092", "queue.buffering.max.messages": 1000,
                     "linger.ms": 100})
waits = 0
for i in range(5000):
    while True:
        try:
            producer.produce("payments", value=str(i))
            break
        except BufferError:
            waits += 1
            producer.poll(0.1)      # serve callbacks and free queue space
    producer.poll(0)
print("remaining:", producer.flush(10), "had to wait:", waits > 0)
```

```text
remaining: 0 had to wait: True
```

Локальная очередь ограничена (`queue.buffering.max.messages`, по умолчанию 100 000). При переполнении `produce` бросает `BufferError`: вызовите `poll` и повторите. `poll(0)` в цикле отправки нужен, чтобы callbacks выполнялись.

## Недоставленные сообщения

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:1", "message.timeout.ms": 2000, "log_level": 0})
producer.produce("payments", value="x", on_delivery=lambda err, msg: print("delivery:", err.name() if err else "ok"))
print("left:", producer.flush(10))
```

```text
delivery: _MSG_TIMED_OUT
left: 0
```

Клиент повторяет отправку сам, пока не истечёт `message.timeout.ms` (по умолчанию 5 минут). Только тогда callback получит ошибку. Без callback потеря пройдёт молча.

## Фиксация позиций

```python
from confluent_kafka import Consumer, TopicPartition

conf = {"bootstrap.servers": "localhost:9092", "group.id": "manual", "auto.offset.reset": "earliest",
        "enable.auto.commit": False}
consumer = Consumer(conf)
consumer.assign([TopicPartition("payments", 0)])
batch = []
while len(batch) < 5:
    batch += consumer.consume(5 - len(batch), timeout=2.0)
print("read offsets", batch[0].offset(), "to", batch[-1].offset())
committed = consumer.commit(message=batch[2], asynchronous=False)
print("committed:", committed[0].offset)
consumer.close()
```

```text
read offsets 0 to 4
committed: 3
```

Фиксируется смещение **следующей** записи: после `commit(message=…)` с сообщением номер 2 в группе записано 3. По умолчанию включён авто-коммит каждые 5 секунд, а «сохранённым» становится смещение, как только сообщение отдано приложению. Для обработки «не менее раза» выключите его или используйте `enable.auto.offset.store=false` с `store_offsets` после обработки.

## Ребалансировка

```python
from confluent_kafka import Consumer

conf = {"bootstrap.servers": "localhost:9092", "group.id": "workers",
        "partition.assignment.strategy": "cooperative-sticky"}


def callbacks(name):
    return {"on_assign": lambda c, p: print(name, "assigned", sorted(x.partition for x in p)),
            "on_revoke": lambda c, p: print(name, "revoked", sorted(x.partition for x in p))}


a, b = Consumer(conf), Consumer(conf)
a.subscribe(["payments"], **callbacks("A"))
while not a.assignment():
    a.poll(0.5)
b.subscribe(["payments"], **callbacks("B"))
while not (b.assignment() and len(a.assignment()) + len(b.assignment()) == 3):
    a.poll(0.2)
    b.poll(0.2)
b.close()
a.close()
```

```text
A assigned [0, 1, 2]
A revoked [0]
A assigned []
B assigned []
B assigned [0]
B revoked [0]
A assigned []
A revoked [1, 2]
```

При `cooperative-sticky` отзываются только переезжающие партиции, остальные продолжают читаться; callbacks получают лишь изменения, поэтому бывают пустые списки. В `on_revoke` успейте зафиксировать обработанное. Callbacks выполняются внутри `poll`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Продюсеры](../../modules/02-producers/overview.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [Kafka CLI](../../tools/kafka-cli/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [confluent-kafka-python API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html)
- [librdkafka configuration 2.16.0](https://github.com/confluentinc/librdkafka/blob/v2.16.0/CONFIGURATION.md)
- [confluent-kafka-python repository](https://github.com/confluentinc/confluent-kafka-python)
