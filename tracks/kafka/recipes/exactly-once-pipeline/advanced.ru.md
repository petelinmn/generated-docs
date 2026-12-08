---
title: "Конвейер exactly-once: продвинутая теория"
lang: ru
track: kafka
kind: recipe
doc: advanced
slug: exactly-once-pipeline
part: 3
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Конвейер exactly-once: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Отсечение старого экземпляра

```python
old_consumer, old = make("zombie-app", "pipe-7", "in2")
batch = next_batch(old_consumer, 2)
old.begin_transaction()
old.produce("out2", value="from the old instance")
old.flush()

new_consumer, new = make("zombie-app-2", "pipe-7", "in2")      # a replacement with the same transactional.id

try:
    old.commit_transaction()
except KafkaException as e:
    error = e.args[0]
    print(error.name(), "fatal:", error.fatal())
print("visible:", read("out2"))
```

```text
_FENCED fatal: True
visible: []
```

`init_transactions` нового продюсера с тем же `transactional.id` повысил эпоху: старый больше не может ничего зафиксировать, а его записи отменены. Поэтому идентификатор должен быть стабильным для «роли» экземпляра и разным у одновременно работающих.

## Обработка ошибок

```python
try:
    process_batch(consumer, producer, batch)
except KafkaException as e:
    error = e.args[0]
    if error.fatal():
        raise                                   # fenced or unrecoverable: stop this instance
    if error.txn_requires_abort():
        producer.abort_transaction()
        for tp in consumer.committed(consumer.assignment()):
            if tp.offset < 0:
                tp.offset = OFFSET_BEGINNING
            consumer.seek(tp)                   # read the batch again
    elif error.retriable():
        ...                                     # retry the same call, e.g. commit_transaction()
    else:
        raise
```

Ошибки `KafkaError` делятся на три вида: фатальные, требующие отмены транзакции и повторяемые.

> ⚠️ Проверить: 

## Перемотка после отмены

```python
consumer, producer = make("abort-app", "abort-0", "in2")
batch = next_batch(consumer, 2)
producer.begin_transaction()
producer.abort_transaction()
print("position after abort:", consumer.position(consumer.assignment())[0].offset)

for tp in consumer.committed(consumer.assignment()):
    consumer.seek(TopicPartition(tp.topic, tp.partition, max(tp.offset, 0)))
print("after seek:", [m.value().decode() for m in next_batch(consumer, 2)])
consumer.close()
```

```text
position after abort: 2
after seek: ['p1', 'p2']
```

Отмена транзакции не возвращает позицию потребителя: она осталась на 2. Без `seek` отменённая пачка просто пропускается — это потеря данных.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [12 · Потоковая обработка](../../modules/12-stream-processing/overview.ru.md)
- [Потребитель с повторами и DLT](../../recipes/consumer-with-retries/overview.ru.md)
- [Transactional outbox](../outbox/overview.ru.md)
- [System design: распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)

## Источники

- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
- [KIP-447: producer scalability for exactly once](https://cwiki.apache.org/confluence/display/KAFKA/KIP-447%3A+Producer+scalability+for+exactly+once+semantics)
- [confluent-kafka transactional API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-producer)
