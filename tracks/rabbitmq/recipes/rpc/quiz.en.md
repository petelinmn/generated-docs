---
title: "Quiz: RPC"
lang: en
track: rabbitmq
kind: recipe
doc: quiz
slug: rpc
part: 2
tags: [rabbitmq,rpc,correlation-id,direct-reply-to,timeout]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Quiz: RPC

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the `reply_to` property say?

- A) The priority
- B) Where to send the reply
- C) Who sent it
- D) How long to wait

<details><summary>Answer</summary>

**B.** The user name and the timeout are other things.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why `correlation_id`?

- A) To order the queue
- B) To acknowledge delivery
- C) To link a reply to a request
- D) To encrypt

<details><summary>Answer</summary>

**C.** A client may await several replies on one stream.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which queue does direct reply-to use?

- A) `amq.direct`
- B) `amq.gen-rpc`
- C) `reply`
- D) `amq.rabbitmq.reply-to`

<details><summary>Answer</summary>

**D.** It is a pseudo-queue and needs no declaration.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where does the server publish the reply?

- A) To the default exchange with key `reply_to`
- B) Back to the request queue
- C) To all queues
- D) В `amq.topic`

<details><summary>Answer</summary>

**A.** That way the reply reaches the asker only.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does a client timeout mean?

- A) The request was removed from the queue
- B) The result is unknown
- C) The operation surely did not happen
- D) The server surely crashed

<details><summary>Answer</summary>

**B.** The server may have done the work and replied late.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What are the rules for consuming direct reply-to?

- A) Any channel after publishing
- B) A durable queue
- C) Auto-ack and the same channel that publishes the request
- D) Manual ack on a separate channel

<details><summary>Answer</summary>

**C.** Both conditions are required by the docs.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why give a request an `expiration`?

- A) To speed delivery
- B) To guarantee a reply
- C) To replace the client timeout
- D) Not to run a request nobody waits for

<details><summary>Answer</summary>

**D.** The client timeout is still needed: the broker will not invent a reply.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The client disconnected before a direct reply-to answer. The answer?

- A) Dropped
- B) Waits for reconnection
- C) Goes to the request queue's DLX
- D) Returns to the server as a `basic_publish` error

<details><summary>Answer</summary>

**A.** Reply delivery is not fault tolerant.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is a chain of synchronous RPC calls dangerous?

- A) Queues are deleted
- B) The delays and failures of links add up
- C) The broker forbids nesting
- D) Byte order is lost

<details><summary>Answer</summary>

**B.** The caller waits for the whole chain.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What makes retrying a "charge money" request safe?

- A) A longer timeout
- B) `auto_ack=True`
- C) A server-side idempotency key
- D) A new `correlation_id`

<details><summary>Answer</summary>

**C.** The server must recognise the repeat by an operation key.
→ [Expert theory](expert.en.md)

</details>
