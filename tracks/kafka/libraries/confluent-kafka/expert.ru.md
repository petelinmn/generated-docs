---
title: "confluent-kafka: экспертная теория"
lang: ru
track: kafka
kind: library
doc: expert
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-08
---

# confluent-kafka: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Значения по умолчанию

| Настройка | librdkafka | Java-клиент |
|---|---|---|
| `enable.idempotence` | `false` | `true` |
| `partitioner` | `consistent_random` (CRC32) | murmur2 |
| `linger.ms` | 5 | 5 |
| `auto.offset.reset` | `latest` | `latest` |
| `enable.auto.commit` | `true` | `true` |
| `partition.assignment.strategy` | `range,roundrobin` | range и cooperative-sticky |

```python
from confluent_kafka import Producer


def partitions(partitioner):
    producer = Producer({"bootstrap.servers": "localhost:9092", **({"partitioner": partitioner} if partitioner else {})})
    result = {}
    for key in ("ann", "bob", "carol", "dave", "erin"):
        producer.produce("payments", key=key, value="p",
                         on_delivery=lambda e, m: result.__setitem__(m.key().decode(), m.partition()))
    producer.flush(10)
    return [result[k] for k in sorted(result)]


print("default       ", partitions(None))
print("murmur2_random", partitions("murmur2_random"))
```

```text
default        [0, 2, 2, 2, 0]
murmur2_random [2, 0, 2, 1, 2]
```

Если одну тему пишут и Java, и Python, задайте `partitioner: murmur2_random`, иначе записи одного ключа окажутся в разных партициях и порядок нарушится.

> ⚠️ Проверить: 

## Транзакции

```python
from confluent_kafka import Consumer, Producer, TopicPartition

producer = Producer({"bootstrap.servers": "localhost:9092", "transactional.id": "ledger-1"})
producer.init_transactions(10)
for outcome in ("abort", "commit"):
    producer.begin_transaction()
    producer.produce("audit", value=outcome)
    producer.flush()
    getattr(producer, outcome + "_transaction")()

for level in ("read_committed", "read_uncommitted"):
    consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": level, "isolation.level": level})
    consumer.assign([TopicPartition("audit", 0, 0)])
    values = []
    while True:
        msg = consumer.poll(3.0)
        if msg is None:
            break
        values.append(msg.value().decode())
    consumer.close()
    print(level, values)
```

```text
read_committed ['commit']
read_uncommitted ['abort', 'commit']
```

Читатель с `read_committed` не видит отменённую транзакцию; в librdkafka это значение по умолчанию для `isolation.level`. Ошибки транзакций различают методами `KafkaError`: `retriable()`, `txn_requires_abort()`, `fatal()`.

## asyncio

```python
import asyncio
from confluent_kafka.aio import AIOProducer


async def main():
    producer = AIOProducer({"bootstrap.servers": "localhost:9092"})
    try:
        futures = [await producer.produce("payments", value=str(i)) for i in range(3)]
        await producer.flush()
        messages = await asyncio.gather(*futures)
        print(len(messages), "delivered")
    finally:
        await producer.close()


asyncio.run(main())
```

```text
3 delivered
```

`produce` асинхронного продюсера нужно дождаться, чтобы получить future доставки; сам future ждут отдельно. Не вызывайте блокирующие `flush` и `poll` синхронного клиента из цикла событий.

## Статистика и подвохи

```python
import json
from confluent_kafka import Producer

seen = []
producer = Producer({"bootstrap.servers": "localhost:9092", "statistics.interval.ms": 200,
                     "stats_cb": lambda text: seen.append(json.loads(text))})
for i in range(100):
    producer.produce("payments", value=str(i))
producer.flush()
while not seen or seen[-1]["txmsgs"] < 100:
    producer.poll(0.2)
print("sent:", seen[-1]["txmsgs"], "in queue:", seen[-1]["msg_cnt"])
```

```text
sent: 100 in queue: 0
```

- `stats_cb` отдаёт подробный JSON librdkafka: очереди, брокеры, отставание.
- Потребитель, не вызывающий `poll` дольше `max.poll.interval.ms` (5 минут), исключается из группы.
- Объект `Message` возвращает байты: декодируйте сами.
- Настройка `debug` (`consumer,cgrp`, `broker`) помогает разбирать подключение.
- Schema Registry и сериализаторы Avro/Protobuf/JSON Schema ставятся дополнительными пакетами (extras).

## Вопросы с собеседований

<details><summary>1. Что возвращает `produce`?</summary>

Ничего; результат придёт в callback.

→ [основы](basics.ru.md#продюсер)

</details>

<details><summary>2. Что значит `poll() is None`?</summary>

Пока нет сообщений.

→ [основы](basics.ru.md#потребитель)

</details>

<details><summary>3. Когда возникает `BufferError`?</summary>

Локальная очередь полна.

→ [продвинутая](advanced.ru.md#переполнение-очереди)

</details>

<details><summary>4. Когда callback получит ошибку недоступного брокера?</summary>

После `message.timeout.ms`.

→ [продвинутая](advanced.ru.md#недоставленные-сообщения)

</details>

<details><summary>5. Какое смещение фиксирует `commit(message=m)`?</summary>

`m.offset() + 1`.

→ [продвинутая](advanced.ru.md#фиксация-позиций)

</details>

<details><summary>6. Где выполняются `on_assign`?</summary>

Внутри `poll`.

→ [продвинутая](advanced.ru.md#ребалансировка)

</details>

<details><summary>7. Чем опасен разный партиционер у писателей?</summary>

Один ключ в разных партициях.

→ [эксперт](expert.ru.md#значения-по-умолчанию)

</details>

<details><summary>8. Что делает `txn_requires_abort()`?</summary>

Говорит, что транзакцию надо отменить.

→ [эксперт](expert.ru.md#транзакции)

</details>

<details><summary>9. Почему потребителя исключили из группы?</summary>

Долго не вызывал `poll`.

→ [эксперт](expert.ru.md#статистика-и-подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Продюсеры](../../modules/02-producers/overview.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [Kafka CLI](../../tools/kafka-cli/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [confluent-kafka-python API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html)
- [librdkafka configuration 2.16.0](https://github.com/confluentinc/librdkafka/blob/v2.16.0/CONFIGURATION.md)
- [confluent-kafka-python repository](https://github.com/confluentinc/confluent-kafka-python)
