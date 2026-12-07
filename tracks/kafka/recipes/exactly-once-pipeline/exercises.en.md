---
title: "Exercises: Exactly-once pipeline"
lang: en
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

# Exercises: Exactly-once pipeline

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Aborted data

**Task:** how many records in `ledger` are visible only to `read_uncommitted`?

**Expected result:** `2`.

<details><summary>Hint</summary>

the difference in length.

</details>

<details><summary>Solution</summary>

```python
print(len(read("ledger", "read_uncommitted")) - len(read("ledger")))
```

```text
2
```

</details>

## 2. Running again

**Task:** run the pipeline again and check `ledger` is unchanged.

**Expected result:** `True`.

<details><summary>Hint</summary>

the offsets are committed.

</details>

<details><summary>Solution</summary>

```python
before = read("ledger")
run("ledger-app", "ledger-0")
print(read("ledger") == before)
```

```text
True
```

</details>

## 3. Group offsets

**Task:** print the committed offset of the `ledger-app` group.

**Expected result:** `4`.

<details><summary>Hint</summary>

`committed()`.

</details>

<details><summary>Solution</summary>

```python
consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "ledger-app"})
print(consumer.committed([TopicPartition("payments", 0)], timeout=10)[0].offset)
consumer.close()
```

```text
4
```

</details>
