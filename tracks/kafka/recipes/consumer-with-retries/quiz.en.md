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
updated: 2026-12-08
---

# Quiz: Consumer with retries and a dead-letter topic

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A message is not valid JSON. What to do?

- A) Stop the cluster
- B) Send it to the DLT at once
- C) Retry forever
- D) Silently skip

<details><summary>Answer</summary>

**B.** Retrying cannot fix data.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What to do on a payment gateway timeout?

- A) Commit and forget
- B) Delete the topic
- C) Retry with backoff and a limit
- D) Straight to the DLT

<details><summary>Answer</summary>

**C.** The error is transient.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The order of actions on failure:

- A) Commit, then DLT
- B) Commit only
- C) DLT only, never commit
- D) Write to the DLT, then commit

<details><summary>Answer</summary>

**D.** Otherwise it can be lost.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why growing delays between attempts?

- A) To let the dependency recover
- B) To speed up processing
- C) To save disk
- D) To change partitions

<details><summary>Answer</summary>

**A.** Rapid retries finish a struggling service off.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A crash after the DLT write but before the commit:

- A) The broker rolls the DLT back
- B) The message returns and the DLT gets a duplicate
- C) The message is lost
- D) Nothing repeats

<details><summary>Answer</summary>

**B.** This is at-least-once.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is a long `sleep` in the handler dangerous?

- A) Offsets decrease
- B) It is not
- C) Eviction by `max.poll.interval.ms`
- D) Topic deletion

<details><summary>Answer</summary>

**C.** The consumer stops calling `poll`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What makes the handler idempotent here?

- A) Auto-commit
- B) A single partition
- C) `acks=all` ;;
- D) A unique id in one transaction with the effect

<details><summary>Answer</summary>

**D.** A repeat changes nothing.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 With a retry topic, can the next event overtake the failed one?

- A) Yes
- B) No, order is guaranteed
- C) Only in another group
- D) Only with compaction

<details><summary>Answer</summary>

**A.** The main topic keeps flowing.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Offsets 5, 7, 8 are done in parallel; 6 is in progress. What to commit?

- A) 7
- B) 6
- C) 9
- D) 8

<details><summary>Answer</summary>

**B.** The next after the contiguous prefix.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A dependency is down for an hour. What is better?

- A) Commit without processing
- B) Reduce retention
- C) Pause consumption
- D) Send everything to the DLT

<details><summary>Answer</summary>

**C.** Order and data are preserved.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why an attempt counter header?

- A) For sorting
- B) For encryption
- C) For partitioning
- D) So a message does not circle forever

<details><summary>Answer</summary>

**D.** A limit is required.
→ [Expert theory](expert.en.md)

</details>
