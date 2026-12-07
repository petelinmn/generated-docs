---
title: "Exercises: Kafka on Kubernetes"
lang: en
track: kafka
kind: module
doc: exercises
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-07
---

# Exercises: Kafka on Kubernetes

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Addresses

**Task:** print all broker ids.

**Expected result:** `[1]`.

<details><summary>Hint</summary>

`list_topics().brokers`.

</details>

<details><summary>Solution</summary>

```python
from confluent_kafka.admin import AdminClient

print(sorted(AdminClient({"bootstrap.servers": "localhost:9092"}).list_topics(timeout=10).brokers))
```

```text
[1]
```

</details>

## 2. Quorum

**Task:** how many brokers may be down with RF=5 and min.isr=3 while writes continue?

**Expected result:** `2`.

<details><summary>Hint</summary>

`RF - min.isr`.

</details>

<details><summary>Solution</summary>

```python
replication, min_isr = 5, 3
print(replication - min_isr)
```

```text
2
```

</details>

## 3. A topic from a manifest

**Task:** create a topic with 12 partitions and show the count.

**Expected result:** `12`.

<details><summary>Hint</summary>

`create_topics`.

</details>

<details><summary>Solution</summary>

```python
from confluent_kafka.admin import AdminClient, NewTopic

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
admin.create_topics([NewTopic("orders-declared", num_partitions=12, replication_factor=1)])["orders-declared"].result()
print(len(admin.list_topics("orders-declared", timeout=10).topics["orders-declared"].partitions))
```

```text
12
```

</details>
