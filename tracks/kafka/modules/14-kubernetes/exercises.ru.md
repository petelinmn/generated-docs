---
title: "Упражнения: Kafka в Kubernetes"
lang: ru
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

# Упражнения: Kafka в Kubernetes

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Адреса

**Задача:** выведите идентификаторы всех брокеров.

**Ожидаемый результат:** `[1]`.

<details><summary>Подсказка</summary>

`list_topics().brokers`.

</details>

<details><summary>Решение</summary>

```python
from confluent_kafka.admin import AdminClient

print(sorted(AdminClient({"bootstrap.servers": "localhost:9092"}).list_topics(timeout=10).brokers))
```

```text
[1]
```

</details>

## 2. Кворум

**Задача:** сколько брокеров можно одновременно остановить при RF=5 и min.isr=3 без остановки записи?

**Ожидаемый результат:** `2`.

<details><summary>Подсказка</summary>

`RF - min.isr`.

</details>

<details><summary>Решение</summary>

```python
replication, min_isr = 5, 3
print(replication - min_isr)
```

```text
2
```

</details>

## 3. Тема из манифеста

**Задача:** создайте тему с параметрами `partitions=12` и покажите число партиций.

**Ожидаемый результат:** `12`.

<details><summary>Подсказка</summary>

`create_topics`.

</details>

<details><summary>Решение</summary>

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
