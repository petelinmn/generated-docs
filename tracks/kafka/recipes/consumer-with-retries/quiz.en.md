---
title: "Quiz: Consumer with retries and a dead-letter topic"
lang: en
track: kafka
kind: recipe
doc: quiz
slug: consumer-with-retries
part: 2
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Quiz: Consumer with retries and a dead-letter topic

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to do on a payment gateway timeout?

- A) Delete the topic
- B) Retry with backoff and a limit
- C) Straight to the DLT
- D) Commit and forget

<details><summary>Answer</summary>

**B.** The error is transient.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The order of actions on failure:

- A) Commit only
- B) DLT only, never commit
- C) Write to the DLT, then commit
- D) Commit, then DLT

<details><summary>Answer</summary>

**C.** Otherwise it can be lost.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why growing delays between attempts?

- A) To speed up processing
- B) To save disk
- C) To change partitions
- D) To let the dependency recover

<details><summary>Answer</summary>

**D.** Rapid retries finish a struggling service off.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A crash after the DLT write but before the commit:

- A) The message returns and the DLT gets a duplicate
- B) The message is lost
- C) Nothing repeats
- D) The broker rolls the DLT back

<details><summary>Answer</summary>

**A.** This is at-least-once.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Why is a long `sleep` in the handler dangerous?

- A) It is not
- B) Eviction by `max.poll.interval.ms`
- C) Topic deletion
- D) Offsets decrease

<details><summary>Answer</summary>

**B.** The consumer stops calling `poll`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What makes the handler idempotent here?

- A) A single partition
- B) `acks=all` ;;
- C) A unique id in one transaction with the effect
- D) Auto-commit

<details><summary>Answer</summary>

**C.** A repeat changes nothing.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 With a retry topic, can the next event overtake the failed one?

- A) No, order is guaranteed
- B) Only in another group
- C) Only with compaction
- D) Yes

<details><summary>Answer</summary>

**D.** The main topic keeps flowing.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Offsets 5, 7, 8 are done in parallel; 6 is in progress. What to commit?

- A) 6
- B) 9
- C) 8
- D) 7

<details><summary>Answer</summary>

**A.** The next after the contiguous prefix.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A dependency is down for an hour. What is better?

- A) Reduce retention
- B) Pause consumption
- C) Send everything to the DLT
- D) Commit without processing

<details><summary>Answer</summary>

**B.** Order and data are preserved.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why an attempt counter header?

- A) For encryption
- B) For partitioning
- C) So a message does not circle forever
- D) For sorting

<details><summary>Answer</summary>

**C.** A limit is required.
→ [Expert theory](expert.en.md)

</details>
