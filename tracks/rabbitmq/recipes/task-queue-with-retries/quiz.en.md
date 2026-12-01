---
title: "Quiz: retries"
lang: en
track: rabbitmq
kind: recipe
doc: quiz
slug: task-queue-with-retries
part: 2
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Quiz: retries

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does a message return from `tasks.retry`?

- A) The producer republishes
- B) The TTL expires and it dead-letters to `tasks`
- C) A consumer moves it
- D) The broker retries every second by itself

<details><summary>Answer</summary>

**B.** The retry queue has no consumers: TTL and DLX do the work.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is the attempt number kept in the solution?

- A) In worker memory
- B) В routing key
- C) In a message header
- D) In the queue name

<details><summary>Answer</summary>

**C.** Worker memory is lost on restart; the header travels with the message.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where does a task go after three failures?

- A) It is deleted
- B) Stays in `tasks`
- C) To the default exchange with no queue
- D) To `tasks.parking`

<details><summary>Answer</summary>

**D.** Parking keeps the task for investigation.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What do `mandatory` and confirms guarantee for the copy?

- A) The copy was accepted and routed before the original is acked
- B) The task runs exactly once
- C) Order is preserved
- D) The delay is precise

<details><summary>Answer</summary>

**A.** This protects from loss, not from duplicates.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens on a crash after publishing the copy but before ack?

- A) The broker merges copies
- B) The task runs again: a duplicate
- C) The task is lost
- D) The copy is removed

<details><summary>Answer</summary>

**B.** An idempotent handler is required.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why are different TTLs in one queue bad?

- A) All get the minimum TTL
- B) TTL is ignored
- C) TTL fires at the head: a long one delays short ones
- D) The broker rejects the publish

<details><summary>Answer</summary>

**C.** A short message behind a long one waits for it to leave the head.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does built-in delayed retry need?

- A) A classic queue
- B) A plugin
- C) Только pika 2.0
- D) A quorum queue and RabbitMQ 4.3+

<details><summary>Answer</summary>

**D.** It is a quorum queue feature; the client only passes arguments.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happened to the message after exceeding the limit without a DLX?

- A) Removed
- B) Went back to the start
- C) Went to parking by itself
- D) Stayed unacknowledged

<details><summary>Answer</summary>

**A.** The broker knows nothing about your parking queue without DLX configuration.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Which errors should not be retried?

- A) A 503 response
- B) Permanent ones: bad data
- C) An external service timeout
- D) A temporary database outage

<details><summary>Answer</summary>

**B.** Retrying does not change the data; the other cases are temporary.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why add random jitter to delays?

- A) To avoid duplicates
- B) AMQP requires it
- C) So retries do not arrive in one wave
- D) To preserve order

<details><summary>Answer</summary>

**C.** Jitter spreads load on a recovering dependency.
→ [Expert theory](expert.en.md)

</details>
