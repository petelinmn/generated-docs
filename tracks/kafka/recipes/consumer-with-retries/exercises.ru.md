---
title: "Упражнения: Потребитель с повторами и dead-letter-темой"
lang: ru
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

# Упражнения: Потребитель с повторами и dead-letter-темой

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Пауза между попытками

**Задача:** выведите задержки для 5 попыток с основанием 0.5 с и пределом 5 с.

**Ожидаемый результат:** `[0.5, 1.0, 2.0, 4.0, 5.0]`.

<details><summary>Подсказка</summary>

`min(base * 2 ** i, cap)`.

</details>

<details><summary>Решение</summary>

```python
print([min(0.5 * 2 ** i, 5.0) for i in range(5)])
```

```text
[0.5, 1.0, 2.0, 4.0, 5.0]
```

</details>

## 2. Классификация

**Задача:** прогоните `process` для сообщения с отрицательной суммой без Kafka.

**Ожидаемый результат:** `('permanent: PermanentError', 1)`.

<details><summary>Подсказка</summary>

объект с методом `value()`.

</details>

<details><summary>Решение</summary>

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

## 3. Сколько в DLT

**Задача:** посчитайте записи `orders.dlt` по watermarks.

**Ожидаемый результат:** не меньше 3: `True`.

<details><summary>Подсказка</summary>

`get_watermark_offsets`.

</details>

<details><summary>Решение</summary>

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
