---
title: "Упражнения: Конвейер exactly-once"
lang: ru
track: kafka
kind: recipe
doc: exercises
slug: exactly-once-pipeline
part: 3
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Упражнения: Конвейер exactly-once

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Отменённое

**Задача:** сколько отменённых записей в `ledger` видно только при `read_uncommitted`?

**Ожидаемый результат:** `2`.

<details><summary>Подсказка</summary>

разность длин.

</details>

<details><summary>Решение</summary>

```python
print(len(read("ledger", "read_uncommitted")) - len(read("ledger")))
```

```text
2
```

</details>

## 2. Повторный запуск

**Задача:** запустите конвейер ещё раз и убедитесь, что `ledger` не изменился.

**Ожидаемый результат:** `True`.

<details><summary>Подсказка</summary>

смещения уже зафиксированы.

</details>

<details><summary>Решение</summary>

```python
before = read("ledger")
run("ledger-app", "ledger-0")
print(read("ledger") == before)
```

```text
True
```

</details>

## 3. Смещения группы

**Задача:** выведите зафиксированное смещение группы `ledger-app`.

**Ожидаемый результат:** `4`.

<details><summary>Подсказка</summary>

`committed()`.

</details>

<details><summary>Решение</summary>

```python
consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "ledger-app"})
print(consumer.committed([TopicPartition("payments", 0)], timeout=10)[0].offset)
consumer.close()
```

```text
4
```

</details>
