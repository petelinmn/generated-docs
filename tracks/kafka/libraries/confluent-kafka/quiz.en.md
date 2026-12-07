---
title: "Quiz: confluent-kafka"
lang: en
track: kafka
kind: library
doc: quiz
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-07
---

# Quiz: confluent-kafka

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens to a script with no final `flush`?

- A) The broker drains the queue
- B) Queued messages may be lost
- C) Everything is surely sent
- D) An exception is raised

<details><summary>Answer</summary>

**B.** The queue lives in the process.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which key is mandatory for a subscribing consumer?

- A) `transactional.id`
- B) `linger.ms`
- C) `group.id`
- D) `client.id`

<details><summary>Answer</summary>

**C.** Subscription works through a group.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Is idempotence on by default in librdkafka?

- A) Yes
- B) Only with `acks=0`
- C) Only with `subscribe`
- D) No

<details><summary>Answer</summary>

**D.** Enable `enable.idempotence`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 What to do on `BufferError`?

- A) Call `poll` and retry
- B) Recreate the producer
- C) Ignore it
- D) Add partitions

<details><summary>Answer</summary>

**A.** Serving callbacks frees space.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 After `commit(message=msg)` with `msg.offset()==9` the group holds:

- A) 0
- B) 10
- C) 9
- D) 8

<details><summary>Answer</summary>

**B.** The next offset is stored.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where to commit processed work on rebalance?

- A) After `close`
- B) It is impossible
- C) In `on_revoke`
- D) In `on_assign`

<details><summary>Answer</summary>

**C.** The partition is still yours.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why is auto-commit bad for at-least-once?

- A) It always duplicates
- B) It disables the group
- C) It halves `poll` speed
- D) It may commit unprocessed work

<details><summary>Answer</summary>

**D.** The position is stored on delivery to the app.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Java and Python write keyed records to one topic. What to set?

- A) `partitioner=murmur2_random`
- B) `acks=1`
- C) `linger.ms=0`
- D) `group.id`

<details><summary>Answer</summary>

**A.** Otherwise keys diverge.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `read_committed` see after an abort?

- A) An error
- B) Not the aborted records
- C) All records
- D) An empty topic forever

<details><summary>Answer</summary>

**B.** Aborted data is filtered.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Processing one message takes 10 minutes. The risk?

- A) The broker loses offsets
- B) None
- C) Removal from the group by `max.poll.interval.ms`
- D) Topic deletion

<details><summary>Answer</summary>

**C.** Raise the interval or offload processing.
→ [Expert theory](expert.en.md)

</details>
