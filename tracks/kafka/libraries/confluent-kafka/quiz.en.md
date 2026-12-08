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
updated: 2026-12-08
---

# Quiz: confluent-kafka

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 When do delivery callbacks run?

- A) At garbage collection
- B) During `poll` or `flush`
- C) On their own thread
- D) Immediately inside `produce`

<details><summary>Answer</summary>

**B.** The client does not call Python code by itself.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What happens to a script with no final `flush`?

- A) An exception is raised
- B) The broker drains the queue
- C) Queued messages may be lost
- D) Everything is surely sent

<details><summary>Answer</summary>

**C.** The queue lives in the process.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which key is mandatory for a subscribing consumer?

- A) `client.id`
- B) `transactional.id`
- C) `linger.ms`
- D) `group.id`

<details><summary>Answer</summary>

**D.** Subscription works through a group.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Is idempotence on by default in librdkafka?

- A) No
- B) Yes
- C) Only with `acks=0`
- D) Only with `subscribe`

<details><summary>Answer</summary>

**A.** Enable `enable.idempotence`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What to do on `BufferError`?

- A) Add partitions
- B) Call `poll` and retry
- C) Recreate the producer
- D) Ignore it

<details><summary>Answer</summary>

**B.** Serving callbacks frees space.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 After `commit(message=msg)` with `msg.offset()==9` the group holds:

- A) 8
- B) 0
- C) 10
- D) 9

<details><summary>Answer</summary>

**C.** The next offset is stored.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where to commit processed work on rebalance?

- A) In `on_assign`
- B) After `close`
- C) It is impossible
- D) In `on_revoke`

<details><summary>Answer</summary>

**D.** The partition is still yours.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why is auto-commit bad for at-least-once?

- A) It may commit unprocessed work
- B) It always duplicates
- C) It disables the group
- D) It halves `poll` speed

<details><summary>Answer</summary>

**A.** The position is stored on delivery to the app.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Java and Python write keyed records to one topic. What to set?

- A) `group.id`
- B) `partitioner=murmur2_random`
- C) `acks=1`
- D) `linger.ms=0`

<details><summary>Answer</summary>

**B.** Otherwise keys diverge.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `read_committed` see after an abort?

- A) An empty topic forever
- B) An error
- C) Not the aborted records
- D) All records

<details><summary>Answer</summary>

**C.** Aborted data is filtered.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Processing one message takes 10 minutes. The risk?

- A) Topic deletion
- B) The broker loses offsets
- C) None
- D) Removal from the group by `max.poll.interval.ms`

<details><summary>Answer</summary>

**D.** Raise the interval or offload processing.
→ [Expert theory](expert.en.md)

</details>
