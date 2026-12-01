---
title: "Exercises: RPC"
lang: en
track: rabbitmq
kind: recipe
doc: exercises
slug: rpc
part: 2
tags: [rabbitmq,rpc,correlation-id,direct-reply-to,timeout]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Exercises: RPC

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Another operation

**Task:** add an `rpc.reverse` queue that reverses a string.

<details><summary>Solution</summary>

Declare the queue on the server, answer `body[::-1]` in the handler, do not convert the reply to `int` in the client.

</details>

## 2. 🟡 Several servers

**Task:** start two server threads and watch the distribution.

<details><summary>Solution</summary>

Two `server` threads without purging the queue again; with `prefetch_count=1` a free one gets the request.

</details>

## 3. 🟡 Cleaning late replies

**Task:** do not accumulate replies nobody waits for.

<details><summary>Solution</summary>

Keep a set of expected ids; in `_on_reply` store a reply only if its id is in the set, and remove it after a timeout.

</details>

## 4. 🔴 An idempotent server

**Task:** a repeated request with the same key does not redo the work.

<details><summary>Solution</summary>

Send the key in `message_id`, keep finished replies by key on the server (in a real system, in a database with a unique constraint) and return the stored one.

</details>
