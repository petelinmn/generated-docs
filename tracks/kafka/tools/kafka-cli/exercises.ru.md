---
title: "Упражнения: Kafka CLI"
lang: ru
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

# Упражнения: Kafka CLI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Тема и сообщение

**Задача:** создайте тему `ex1` и отправьте в неё `hello`, затем прочитайте.

**Ожидаемый результат:** `hello`.

<details><summary>Подсказка</summary>

`--max-messages 1`.

</details>

<details><summary>Решение</summary>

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

## 2. Переиграть всё

**Задача:** сбросьте группу `billing` на начало темы `orders`.

**Ожидаемый результат:** новые смещения по партициям; у партиции 0 это 1, потому что запись 0 удалена.

<details><summary>Подсказка</summary>

`--to-earliest --execute`.

</details>

<details><summary>Решение</summary>

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group billing --topic orders --reset-offsets --to-earliest --execute
GROUP           TOPIC           PARTITION  NEW-OFFSET
billing         orders          0          1
billing         orders          1          0
billing         orders          2          0
billing         orders          3          0
```

</details>

## 3. Удалить тему

**Задача:** удалите `ex1` и убедитесь, что её нет.

**Ожидаемый результат:** список без `ex1`.

<details><summary>Подсказка</summary>

`--delete`, затем `--list`.

</details>

<details><summary>Решение</summary>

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
