---
title: "Exercises: Internals"
lang: en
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

# Exercises: Internals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Partition bounds

**Task:** print the low and high watermarks of `events`.

**Expected result:** `(2500, 4000)`.

<details><summary>Hint</summary>

`get_watermark_offsets`.

</details>

<details><summary>Solution</summary>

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

## 2. Topic settings

**Task:** read `cleanup.policy` of `state`.

**Expected result:** `compact`.

<details><summary>Hint</summary>

`describe_configs`.

</details>

<details><summary>Solution</summary>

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

## 3. The offsets partition

**Task:** find how many partitions `__consumer_offsets` has.

**Expected result:** `50`.

<details><summary>Hint</summary>

`list_topics`.

</details>

<details><summary>Solution</summary>

```python
from confluent_kafka.admin import AdminClient

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
print(len(admin.list_topics(timeout=10).topics["__consumer_offsets"].partitions))
```

```text
50
```

</details>
