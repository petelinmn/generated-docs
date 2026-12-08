---
title: "Quiz: Exactly-once pipeline"
lang: en
track: kafka
kind: recipe
doc: quiz
slug: exactly-once-pipeline
part: 3
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Quiz: Exactly-once pipeline

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which setting makes a producer transactional?

- A) `client.id`
- B) `transactional.id`
- C) `group.id`
- D) `acks=0`

<details><summary>Answer</summary>

**B.** Fencing works by it.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Is auto-commit wanted in such a pipeline?

- A) It does not matter
- B) Only for the first batch
- C) No, it must be off
- D) Yes

<details><summary>Answer</summary>

**C.** Offsets go into the transaction.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which isolation level for result readers?

- A) `read_uncommitted`
- B) `serializable`
- C) None
- D) `read_committed`

<details><summary>Answer</summary>

**D.** Otherwise aborted records show.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happens to records of an aborted transaction?

- A) They stay in the log, hidden from `read_committed`
- B) Physically erased at once
- C) Go to a DLT
- D) Visible to all

<details><summary>Answer</summary>

**A.** An abort marker flags them.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Two instances share a `transactional.id`. What happens?

- A) Nothing
- B) The newer fences the older
- C) Both run in parallel
- D) The broker merges them

<details><summary>Answer</summary>

**B.** The epoch grows at `init_transactions`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The batch is not re-read after `abort_transaction`. Result?

- A) The broker rewinds
- B) No harm
- C) It is lost to the output
- D) It repeats by itself

<details><summary>Answer</summary>

**C.** The in-memory position does not roll back.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 An error with `fatal() == True`. What to do?

- A) Retry the call
- B) Abort and continue
- C) Ignore it
- D) Stop the instance

<details><summary>Answer</summary>

**D.** The producer is unusable.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A transaction has been open for 50 seconds. What about `read_committed` readers?

- A) They see nothing past its start
- B) They see everything
- C) They get an error
- D) They switch partitions

<details><summary>Answer</summary>

**A.** Bounded by the last stable offset.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The pipeline emails before `commit_transaction`. Is the email exactly-once?

- A) Only with one partition
- B) No, it may repeat
- C) Yes
- D) Only with `acks=all`

<details><summary>Answer</summary>

**B.** An external effect cannot be rolled back.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to get exactly-once in a database sink?

- A) More partitions
- B) `read_committed` in the database
- C) Offsets in the same database transaction
- D) A `transactional.id` on the consumer

<details><summary>Answer</summary>

**C.** The database provides atomicity.
→ [Expert theory](expert.en.md)

</details>
