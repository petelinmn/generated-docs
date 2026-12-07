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
updated: 2026-12-07
---

# Quiz: Exactly-once pipeline

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Is auto-commit wanted in such a pipeline?

- A) Only for the first batch
- B) No, it must be off
- C) Yes
- D) It does not matter

<details><summary>Answer</summary>

**B.** Offsets go into the transaction.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which isolation level for result readers?

- A) `serializable`
- B) None
- C) `read_committed`
- D) `read_uncommitted`

<details><summary>Answer</summary>

**C.** Otherwise aborted records show.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens to records of an aborted transaction?

- A) Physically erased at once
- B) Go to a DLT
- C) Visible to all
- D) They stay in the log, hidden from `read_committed`

<details><summary>Answer</summary>

**D.** An abort marker flags them.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Two instances share a `transactional.id`. What happens?

- A) The newer fences the older
- B) Both run in parallel
- C) The broker merges them
- D) Nothing

<details><summary>Answer</summary>

**A.** The epoch grows at `init_transactions`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 The batch is not re-read after `abort_transaction`. Result?

- A) No harm
- B) It is lost to the output
- C) It repeats by itself
- D) The broker rewinds

<details><summary>Answer</summary>

**B.** The in-memory position does not roll back.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 An error with `fatal() == True`. What to do?

- A) Abort and continue
- B) Ignore it
- C) Stop the instance
- D) Retry the call

<details><summary>Answer</summary>

**C.** The producer is unusable.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A transaction has been open for 50 seconds. What about `read_committed` readers?

- A) They see everything
- B) They get an error
- C) They switch partitions
- D) They see nothing past its start

<details><summary>Answer</summary>

**D.** Bounded by the last stable offset.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 The pipeline emails before `commit_transaction`. Is the email exactly-once?

- A) No, it may repeat
- B) Yes
- C) Only with `acks=all`
- D) Only with one partition

<details><summary>Answer</summary>

**A.** An external effect cannot be rolled back.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 How to get exactly-once in a database sink?

- A) `read_committed` in the database
- B) Offsets in the same database transaction
- C) A `transactional.id` on the consumer
- D) More partitions

<details><summary>Answer</summary>

**B.** The database provides atomicity.
→ [Expert theory](expert.en.md)

</details>
