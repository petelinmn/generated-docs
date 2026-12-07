---
title: "Exercises: Consumer with retries and a dead-letter topic"
lang: en
track: kafka
kind: recipe
doc: exercises
slug: consumer-with-retries
part: 2
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Exercises: Consumer with retries and a dead-letter topic

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Backoff delays

**Task:** print delays for 5 attempts with base 0.5 s capped at 5 s.

**Expected result:** `[0.5, 1.0, 2.0, 4.0, 5.0]`.

<details><summary>Hint</summary>

`min(base * 2 ** i, cap)`.

</details>

<details><summary>Solution</summary>

```python
print([min(0.5 * 2 ** i, 5.0) for i in range(5)])
```

```text
[0.5, 1.0, 2.0, 4.0, 5.0]
```

</details>

## 2. Classification

**Task:** run `process` on a negative-total message without Kafka.

**Expected result:** `('permanent: PermanentError', 1)`.

<details><summary>Hint</summary>

an object with a `value()` method.

</details>

<details><summary>Solution</summary>

```python
class Fake:
    def value(self):
        return '{"id": "x", "total": -1}'


print(process(Fake()))
```

```text
('permanent: PermanentError', 1)
```

</details>

## 3. How many in the DLT

**Task:** count the records of `orders.dlt` from the watermarks.

**Expected result:** at least 3: `True`.

<details><summary>Hint</summary>

`get_watermark_offsets`.

</details>

<details><summary>Solution</summary>

```python
consumer = make_consumer("counter", "orders.dlt")
low, high = consumer.get_watermark_offsets(TopicPartition("orders.dlt", 0), timeout=10)
print(high - low >= 3)
consumer.close()
```

```text
True
```

</details>
