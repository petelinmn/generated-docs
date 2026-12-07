---
title: "Exercises: Kafka CLI"
lang: en
track: kafka
kind: library
doc: exercises
slug: kafka-cli
part: 1
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-07
---

# Exercises: Kafka CLI

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A topic and a message

**Task:** create `ex1`, send `hello` and read it.

**Expected result:** `hello`.

<details><summary>Hint</summary>

`--max-messages 1`.

</details>

<details><summary>Solution</summary>

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --create --topic ex1 --partitions 1 --replication-factor 1
Created topic ex1.
```

```console
$ echo hello | kafka-console-producer.sh --bootstrap-server localhost:9092 --topic ex1
```

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic ex1 --from-beginning --max-messages 1
hello
Processed a total of 1 messages
```

</details>

## 2. Replay everything

**Task:** reset the `billing` group to the start of `orders`.

**Expected result:** new offsets per partition; partition 0 gets 1 because record 0 was deleted.

<details><summary>Hint</summary>

`--to-earliest --execute`.

</details>

<details><summary>Solution</summary>

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group billing --topic orders --reset-offsets --to-earliest --execute
GROUP           TOPIC           PARTITION  NEW-OFFSET
billing         orders          0          1
billing         orders          1          0
billing         orders          2          0
billing         orders          3          0
```

</details>

## 3. Delete a topic

**Task:** delete `ex1` and confirm it is gone.

**Expected result:** the list has no `ex1`.

<details><summary>Hint</summary>

`--delete`, then `--list`.

</details>

<details><summary>Solution</summary>

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --delete --topic ex1
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --list
__consumer_offsets
orders
perf
```

</details>
