---
title: "Exercises: aio-pika"
lang: en
track: rabbitmq
kind: library
doc: exercises
slug: aio-pika
part: 2
tags: [rabbitmq,aio-pika,asyncio,python,connect-robust,publisher-confirms]
versions: "aio-pika 10.2.3 (aiormq 7.2.6); RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# Exercises: aio-pika

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Send and read

**Task:** send three messages and read them with the iterator.

<details><summary>Solution</summary>

The example from [basics](basics.en.md#publishing-and-reading) with three publishes.

</details>

## 2. 🟡 Measure concurrency

**Task:** change prefetch to 1 and 20 and compare the peak.

<details><summary>Solution</summary>

In the example from [advanced theory](advanced.en.md#concurrent-handlers) the peak equals prefetch while there are at least that many messages.

</details>

## 3. 🟡 Do not lose publishes

**Task:** make a missing route raise an exception.

<details><summary>Solution</summary>

`await connection.channel(on_return_raises=True)`.

</details>

## 4. 🔴 Graceful stop

**Task:** on a stop signal wait for the running handlers.

<details><summary>Solution</summary>

Cancel the consumer with `await queue.cancel(tag)`, count active tasks, wait on an `asyncio.Event`, then close the connection.

</details>
