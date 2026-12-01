---
title: "Quiz: aio-pika"
lang: en
track: rabbitmq
kind: library
doc: quiz
slug: aio-pika
part: 2
tags: [rabbitmq,aio-pika,asyncio,python,connect-robust,publisher-confirms]
versions: "aio-pika 10.2.3 (aiormq 7.2.6); RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# Quiz: aio-pika

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `connect_robust` give?

- A) A broker cluster
- B) Automatic recovery of the connection and objects
- C) Encryption
- D) Transactions

<details><summary>Answer</summary>

**B.** TLS is chosen by an `amqps` address; the rest are broker features.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where do you publish messages?

- A) To the connection
- B) To the message object
- C) To an exchange object
- D) To a queue object

<details><summary>Answer</summary>

**C.** To send straight to a queue use `default_exchange` with the queue name as the key.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `queue.get()` do on an empty queue?

- A) Waits forever
- B) Returns empty bytes
- C) Closes the channel
- D) Raises `QueueEmpty`

<details><summary>Answer</summary>

**D.** `None` is returned only with `fail=False`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happens on a normal exit from `message.process()`?

- A) Ack
- B) Reject
- C) Nothing
- D) Requeue

<details><summary>Answer</summary>

**A.** The context acks by itself; it rejects only on an exception.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What limits the number of concurrent handlers?

- A) The iterator `timeout`
- B) Prefetch
- C) CPU cores
- D) Number of queues

<details><summary>Answer</summary>

**B.** The broker hands out no more unacknowledged messages than prefetch.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A handler inside `process()` raised, `requeue` unset, no DLX. The message?

- A) Acked as success
- B) Left unacknowledged
- C) Dropped
- D) Requeued

<details><summary>Answer</summary>

**C.** A reject without requeue or DLX removes it; many wrongly expect a requeue.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a robust connection restore?

- A) Interrupted publishes
- B) Content of a deleted queue
- C) Unsent transactions
- D) Channels and declared objects

<details><summary>Answer</summary>

**D.** Topology is restored; republishing is the application's job.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `publish` with a missing queue key under default settings…

- A) Returns the returned message instead of `Ack`
- B) Raises
- C) Silently returns `Ack`
- D) Creates the queue

<details><summary>Answer</summary>

**A.** `mandatory=True` but `on_return_raises=False`: the result must be checked.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `time.sleep(60)` in a handler do?

- A) Fails immediately
- B) Stalls the event loop and heartbeats
- C) Delays only this message
- D) Runs on another thread

<details><summary>Answer</summary>

**B.** Coroutines share one thread; use `asyncio.sleep` or `to_thread`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What limits redelivery of a poison message with `requeue=True` in a quorum queue by default?

- A) One attempt
- B) 100
- C) A delivery limit of 20
- D) Nothing, it loops forever

<details><summary>Answer</summary>

**C.** Since 4.0 `delivery-limit` is 20 by default; classic queues have no such limit.
→ [Expert theory](expert.en.md)

</details>
