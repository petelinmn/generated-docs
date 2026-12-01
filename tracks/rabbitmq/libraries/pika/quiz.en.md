---
title: "Quiz: pika"
lang: en
track: rabbitmq
kind: library
doc: quiz
slug: pika
part: 2
tags: [rabbitmq,pika,python,publisher-confirms,heartbeat,thread-safety]
versions: "pika 1.5.0; RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# Quiz: pika

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does an empty exchange name mean when publishing?

- A) A temporary queue
- B) The default exchange: the key is the queue name
- C) Broadcast to all queues
- D) An error

<details><summary>Answer</summary>

**B.** It is the built-in direct exchange; it does not broadcast.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is needed for a message to survive a restart?

- A) A persistent message only
- B) `auto_ack=True`
- C) A durable queue and a persistent message
- D) A durable queue only

<details><summary>Answer</summary>

**C.** They are two independent properties; `auto_ack` concerns delivery.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `confirm_delivery()` do?

- A) Enables consumer acks
- B) Makes messages persistent
- C) Enables transactions
- D) Publishing waits for the broker's confirmation

<details><summary>Answer</summary>

**D.** These are publisher confirms; the other mechanisms are set separately.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `consume` with `inactivity_timeout` yield with no messages?

- A) `(None, None, None)`
- B) A `TimeoutError`
- C) Empty bytes
- D) The generator ends

<details><summary>Answer</summary>

**A.** The triple of `None` lets you check a stop condition; the generator does not end.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens after a 406 error?

- A) The queue is deleted
- B) The channel closes, the connection stays
- C) The connection closes
- D) Nothing

<details><summary>Answer</summary>

**B.** 406 is a channel-level error.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A `BlockingConnection` handler sleeps past the heartbeat timeout. Result?

- A) The message is lost
- B) Heartbeats are sent by a background thread
- C) `StreamLostError`, the message is requeued
- D) Everything is acked later

<details><summary>Answer</summary>

**C.** This adapter has no background thread; without an ack the message is not lost.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where do the thread-safe `Connection` handlers run?

- A) On the I/O thread
- B) On the calling thread
- C) In parallel per CPU core
- D) On the channel's worker thread, one at a time

<details><summary>Answer</summary>

**D.** The I/O thread stays free for heartbeats; there is no parallelism within a channel.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `basic_publish` with `confirm_delivery` in `BlockingConnection` returns…

- A) `None`; failure is an exception
- B) `True` or `False`
- C) A delivery number
- D) A Future

<details><summary>Answer</summary>

**A.** The `if not channel.basic_publish(...)` check from old examples always treats publishing as failed.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What happens after two `basic_ack` calls with one tag?

- A) `basic_ack` raises immediately
- B) The broker closes the channel with 406
- C) The second call is ignored
- D) The next message is acked

<details><summary>Answer</summary>

**B.** Ack is asynchronous: the error arrives later, on the next exchange with the broker.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Does pika reconnect by itself?

- A) Yes, for durable queues
- B) Yes, `connection_attempts` covers drops too
- C) No
- D) Yes, always

<details><summary>Answer</summary>

**C.** `connection_attempts` is about establishing a connection; recovery after a drop is yours to write.
→ [Expert theory](expert.en.md)

</details>
