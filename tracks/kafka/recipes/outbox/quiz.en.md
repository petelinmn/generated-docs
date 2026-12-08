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
updated: 2026-12-08
---

# Quiz: Transactional outbox

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does an outbox solve?

- A) Partition balancing
- B) Consistency between the database and publishing
- C) Query speed
- D) Message encryption

<details><summary>Answer</summary>

**B.** The dual write problem.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is the event before sending?

- A) In a Kafka topic
- B) In a log file
- C) In a table of the same database
- D) In process memory

<details><summary>Answer</summary>

**C.** It must survive a crash.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The order rolled back. What about the event?

- A) It was sent
- B) It is in a DLT
- C) It is sent later
- D) There is none

<details><summary>Answer</summary>

**D.** One transaction.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What to use as the message key?

- A) The entity id
- B) A random UUID
- C) The current time
- D) The service name

<details><summary>Answer</summary>

**A.** Per-entity ordering.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The relay crashed after publishing, before marking:

- A) Kafka removes the duplicate
- B) The event is sent again
- C) The event is lost
- D) The database rolls back

<details><summary>Answer</summary>

**B.** At-least-once.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Does `enable.idempotence` prevent that duplicate?

- A) Only with one partition
- B) Only with `acks=1`
- C) No
- D) Yes

<details><summary>Answer</summary>

**C.** It guards retries within one send.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Row seq=11 commits before seq=10. Polling "seq > last":

- A) Sends both in order
- B) Raises an error
- C) Waits for 10
- D) May skip 10 forever

<details><summary>Answer</summary>

**D.** Numbers precede commits.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What to do with sent rows?

- A) Delete or archive them
- B) Keep them in place forever
- C) Resend them
- D) Turn them into indexes

<details><summary>Answer</summary>

**A.** Otherwise the table grows.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Two relays with `SKIP LOCKED`. Is per-key order guaranteed?

- A) Only in SQLite
- B) No
- C) Yes
- D) Only with `ORDER BY`

<details><summary>Answer</summary>

**B.** Batches run in parallel.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The advantage of CDC over polling:

- A) Gives consumers exactly-once
- B) Works without the database log
- C) Commit order and no polling
- D) No infrastructure needed

<details><summary>Answer</summary>

**C.** The transaction log is read.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 One event is too big for the broker. The right behaviour:

- A) Block the queue forever
- B) Silently delete
- C) Cut the JSON in half
- D) Mark it failed after N tries and alert

<details><summary>Answer</summary>

**D.** Otherwise everything stops.
→ [Expert theory](expert.en.md)

</details>
