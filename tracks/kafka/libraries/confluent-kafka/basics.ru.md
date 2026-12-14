---
title: "confluent-kafka: базовая теория"
lang: ru
track: kafka
kind: library
doc: basics
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-08
---

# confluent-kafka: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Установка: `pip install confluent-kafka`. В wheel-пакеты для основных платформ уже входит librdkafka.

## Админ-клиент

```python
from confluent_kafka.admin import AdminClient, NewTopic

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
futures = admin.create_topics([NewTopic("payments", num_partitions=3, replication_factor=1)])
futures["payments"].result()          # raises on failure
print(sorted(admin.list_topics("payments", timeout=10).topics["payments"].partitions))
```

```text
[0, 1, 2]
```

Операции администрирования возвращают словарь futures: вызовите `result()`, иначе ошибка останется незамеченной.

## Продюсер

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092"})


def report(err, msg):
    print("error" if err else "ok", msg.key().decode(), "partition", msg.partition(), "offset", msg.offset())


for key, value in (("ann", "10"), ("bob", "20"), ("ann", "30")):
    producer.produce("payments", key=key, value=value, on_delivery=report)
print("queued:", len(producer))
print("left after flush:", producer.flush(10))
```

```text
queued: 3
ok bob partition 2 offset 0
ok ann partition 0 offset 0
ok ann partition 0 offset 1
left after flush: 0
```

`produce` не блокируется и ничего не возвращает. `flush` ждёт доставки и возвращает число неотправленных сообщений.

## Потребитель

```python
from confluent_kafka import Consumer

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "ledger",
                     "auto.offset.reset": "earliest"})
consumer.subscribe(["payments"])
seen = []
while len(seen) < 3:
    msg = consumer.poll(1.0)
    if msg is None:
        continue
    if msg.error():
        raise RuntimeError(msg.error())
    seen.append((msg.partition(), msg.offset(), msg.key().decode(), msg.value().decode()))
consumer.close()
print(sorted(seen))
```

```text
[(0, 0, 'ann', '10'), (0, 1, 'ann', '30'), (2, 0, 'bob', '20')]
```

`poll` возвращает `None`, если сообщений нет; объект с ошибкой — тоже сообщение, проверяйте `error()`. `close` фиксирует позиции и выводит потребителя из группы.

## Ошибки конфигурации

```python
from confluent_kafka import Consumer, KafkaException

for conf in ({"bootstrap.servers": "localhost:9092"},
             {"bootstrap.servers": "localhost:9092", "group.id": "g", "no.such.option": 1}):
    try:
        Consumer(conf)
    except (KafkaException, ValueError) as e:
        print(type(e).__name__, str(e)[:110])
```

```text
ValueError Failed to create consumer: group.id must be set
KafkaException KafkaError{code=_INVALID_ARG,val=-186,str="No such configuration property: "no.such.option""}
```

Неизвестные ключи и отсутствие `group.id` обнаруживаются при создании объекта.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Продюсеры](../../modules/02-producers/overview.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [Kafka CLI](../../tools/kafka-cli/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [confluent-kafka-python API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html)
- [librdkafka configuration 2.16.0](https://github.com/confluentinc/librdkafka/blob/v2.16.0/CONFIGURATION.md)
- [confluent-kafka-python repository](https://github.com/confluentinc/confluent-kafka-python)
