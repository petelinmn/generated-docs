---
title: "Quiz: Transactional outbox"
lang: en
track: kafka
kind: recipe
doc: quiz
slug: outbox
part: 3
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-07
---

# Quiz: Transactional outbox

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is the event before sending?

- A) In a log file
- B) In a table of the same database
- C) In process memory
- D) In a Kafka topic

<details><summary>Answer</summary>

**B.** It must survive a crash.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The order rolled back. What about the event?

- A) It is in a DLT
- B) It is sent later
- C) There is none
- D) It was sent

<details><summary>Answer</summary>

**C.** One transaction.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to use as the message key?

- A) A random UUID
- B) The current time
- C) The service name
- D) The entity id

<details><summary>Answer</summary>

**D.** Per-entity ordering.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 The relay crashed after publishing, before marking:

- A) The event is sent again
- B) The event is lost
- C) The database rolls back
- D) Kafka removes the duplicate

<details><summary>Answer</summary>

**A.** At-least-once.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Does `enable.idempotence` prevent that duplicate?

- A) Only with `acks=1`
- B) No
- C) Yes
- D) Only with one partition

<details><summary>Answer</summary>

**B.** It guards retries within one send.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Row seq=11 commits before seq=10. Polling "seq > last":

- A) Raises an error
- B) Waits for 10
- C) May skip 10 forever
- D) Sends both in order

<details><summary>Answer</summary>

**C.** Numbers precede commits.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What to do with sent rows?

- A) Keep them in place forever
- B) Resend them
- C) Turn them into indexes
- D) Delete or archive them

<details><summary>Answer</summary>

**D.** Otherwise the table grows.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Two relays with `SKIP LOCKED`. Is per-key order guaranteed?

- A) No
- B) Yes
- C) Only with `ORDER BY`
- D) Only in SQLite

<details><summary>Answer</summary>

**A.** Batches run in parallel.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The advantage of CDC over polling:

- A) Works without the database log
- B) Commit order and no polling
- C) No infrastructure needed
- D) Gives consumers exactly-once

<details><summary>Answer</summary>

**B.** The transaction log is read.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 One event is too big for the broker. The right behaviour:

- A) Silently delete
- B) Cut the JSON in half
- C) Mark it failed after N tries and alert
- D) Block the queue forever

<details><summary>Answer</summary>

**C.** Otherwise everything stops.
→ [Expert theory](expert.en.md)

</details>
