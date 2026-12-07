---
title: "Упражнения: confluent-kafka"
lang: ru
track: kafka
kind: library
doc: exercises
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-07
---

# Упражнения: confluent-kafka

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Число отправленных

**Задача:** отправьте 10 сообщений и посчитайте успешные callbacks.

**Ожидаемый результат:** `10`.

<details><summary>Подсказка</summary>

список в callback.

</details>

<details><summary>Решение</summary>

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092"})
delivered = []
for i in range(10):
    producer.produce("ex1", value=str(i), on_delivery=lambda err, msg: err or delivered.append(msg.offset()))
producer.flush(10)
print(len(delivered))
```

```text
10
```

</details>

## 2. Отставание

**Задача:** посчитайте отставание группы `manual` по партиции 0 темы `payments`.

**Ожидаемый результат:** положительное число: `True`.

<details><summary>Подсказка</summary>

high watermark минус committed.

</details>

<details><summary>Решение</summary>

```python
from confluent_kafka import Consumer, TopicPartition

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "manual"})
high = consumer.get_watermark_offsets(TopicPartition("payments", 0), timeout=10)[1]
committed = consumer.committed([TopicPartition("payments", 0)], timeout=10)[0].offset
print(high - committed > 0)
consumer.close()
```

```text
True
```

</details>

## 3. Тема уже есть

**Задача:** создайте тему дважды и обработайте ошибку.

**Ожидаемый результат:** `TOPIC_ALREADY_EXISTS`.

<details><summary>Подсказка</summary>

`KafkaException.args[0].name()`.

</details>

<details><summary>Решение</summary>

```python
from confluent_kafka import KafkaException
from confluent_kafka.admin import AdminClient, NewTopic

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
for _ in range(2):
    try:
        admin.create_topics([NewTopic("ex3", 1, 1)])["ex3"].result()
    except KafkaException as e:
        print(e.args[0].name())
```

```text
TOPIC_ALREADY_EXISTS
```

</details>
