---
title: "Exercises: internals"
lang: en
track: rabbitmq
kind: module
doc: exercises
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Exercises: internals

🌐 [Русский](exercises.ru.md) · **English**

> Only on a disposable broker.

## 1. 🟢 Find the data directory

**Task:** list the node's data directory.

<details><summary>Solution</summary>

`docker exec learn-rabbit sh -c 'ls /var/lib/rabbitmq/mnesia/rabbit@$(hostname)'` — the directories from the table in [basics](basics.en.md#the-data-directory).

</details>

## 2. 🟡 The effect of the host name

**Task:** repeat the experiment with a volume and two `--hostname` values.

<details><summary>Solution</summary>

`docker volume create rmqvol`, then `docker run -d --name r --hostname one -v rmqvol:/var/lib/rabbitmq rabbitmq:4-management`, declare a durable queue, remove the container and run with `--hostname two`. Finally `docker rm -f r; docker volume rm rmqvol`.

</details>

## 3. 🟡 Persistent and transient messages

**Task:** publish one of each, restart the broker and read the queue.

<details><summary>Solution</summary>

Only the `delivery_mode=2` message remains, with `redelivered=False`.

</details>

## 4. 🔴 The cost of a queue

**Task:** measure the process count before and after declaring 100 queues, then delete them.

<details><summary>Solution</summary>

`rabbitmqctl -q eval 'erlang:system_info(process_count).'` before and after; the difference measured was 200.

</details>
