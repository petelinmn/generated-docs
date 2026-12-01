---
title: "Exercises: retries"
lang: en
track: rabbitmq
kind: recipe
doc: exercises
slug: task-queue-with-retries
part: 2
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Exercises: retries

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Run the solution

**Task:** run the example and look at the parking queue.

<details><summary>Solution</summary>

`rabbitmqctl list_queues name messages` shows 1 message in `tasks.parking`.

</details>

## 2. 🟡 Growing pause

**Task:** retries after 1, 10 and 60 seconds.

<details><summary>Solution</summary>

Three retry queues with different `x-message-ttl`; in `on_message` pick the name by attempt: `("tasks.retry.1s", "tasks.retry.10s", "tasks.retry.60s")[attempt - 1]`.

</details>

## 3. 🟡 Permanent errors

**Task:** send a `ValueError` straight to parking.

<details><summary>Solution</summary>

A separate `except ValueError:` branch with `target = "tasks.parking"` before the general `except Exception`.

</details>

## 4. 🔴 Built-in retry with a DLX

**Task:** configure delayed retry so that after the limit a message lands in parking.

<details><summary>Solution</summary>

Add `"x-dead-letter-exchange": ""` and `"x-dead-letter-routing-key": "tasks.parking"` to the arguments from [advanced theory](advanced.en.md#built-in-delayed-retry-43).

</details>
