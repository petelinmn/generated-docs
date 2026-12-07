---
title: "Упражнения: Внутреннее устройство"
lang: ru
track: kafka
kind: module
doc: exercises
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Упражнения: Внутреннее устройство

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Границы партиции

**Задача:** выведите low и high watermark темы `events`.

**Ожидаемый результат:** `(2500, 4000)`.

<details><summary>Подсказка</summary>

`get_watermark_offsets`.

</details>

<details><summary>Решение</summary>

```python
from confluent_kafka import Consumer, TopicPartition

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "bounds"})
print(consumer.get_watermark_offsets(TopicPartition("events", 0), timeout=10))
consumer.close()
```

```text
(2500, 4000)
```

</details>

## 2. Настройки темы

**Задача:** прочитайте `cleanup.policy` темы `state`.

**Ожидаемый результат:** `compact`.

<details><summary>Подсказка</summary>

`describe_configs`.

</details>

<details><summary>Решение</summary>

```python
from confluent_kafka.admin import AdminClient, ConfigResource

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
config = list(admin.describe_configs([ConfigResource("topic", "state")]).values())[0].result()
print(config["cleanup.policy"].value)
```

```text
compact
```

</details>

## 3. Партиция смещений

**Задача:** выясните, сколько партиций у `__consumer_offsets`.

**Ожидаемый результат:** `50`.

<details><summary>Подсказка</summary>

`list_topics`.

</details>

<details><summary>Решение</summary>

```python
from confluent_kafka.admin import AdminClient

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
print(len(admin.list_topics(timeout=10).topics["__consumer_offsets"].partitions))
```

```text
50
```

</details>
