---
title: "Quiz: replication"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
status: draft
updated: 2026-12-28
---

# Quiz: replication

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens on a write to a PostgreSQL replica?

- A) the write runs and replicates back
- B) the write runs locally only
- C) error `cannot execute INSERT in a read-only transaction`
- D) the write is queued

<details><summary>Answer</summary>

**C.** A replica applies the log and is read-only. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why did the replica show 1 row with replay paused when the primary had 2?

- A) the log was received but not applied
- B) the write was lost
- C) the replica is broken
- D) the primary did not write

<details><summary>Answer</summary>

**A.** `replay_is_behind = t`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the `INSERT` do with `synchronous_commit = remote_apply` and replay paused?

- A) returned at once
- B) failed with an error
- C) lost the write
- D) waited until the replica resumed replay

<details><summary>Answer</summary>

**D.** `P is waiting`, the commit was confirmed after resume. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the log file name `00000002…` show after promotion?

- A) the replica number
- B) the second timeline
- C) the log size
- D) the server version

<details><summary>Answer</summary>

**B.** Promotion starts a new timeline. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many acknowledged writes were lost in the worked example with asynchronous replication?

- A) 0
- B) 2
- C) 8
- D) 10

<details><summary>Answer</summary>

**B.** 10 acknowledged, the new leader has 8. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does synchronous replication pay in the worked example?

- A) data loss
- B) nothing
- C) log size
- D) a write acknowledgement delay (2 ticks)

<details><summary>Answer</summary>

**D.** Acknowledgement after the replica received it. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What did the logical replication subscriber get when the subscription was created?

- A) an initial copy of the existing rows
- B) nothing until the first change
- C) the whole cluster
- D) only the structure

<details><summary>Answer</summary>

**A.** Then `INSERT`/`UPDATE`/`DELETE`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens to a local row added on the subscriber?

- A) it will be deleted
- B) it will be overwritten
- C) it stays: replication does not prevent writing into the receiver
- D) it will be sent to the primary

<details><summary>Answer</summary>

**C.** Key conflicts would stop the apply. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Which anomaly arises when reading from two replicas with different lag?

- A) a dirty read
- B) non-monotonic reads: time goes backwards
- C) a phantom
- D) a deadlock

<details><summary>Answer</summary>

**B.** `v2`, then `v1`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does `hot_standby_feedback` do?

- A) speeds up replication
- B) turns off hot standby
- C) compresses the log
- D) tells the primary which versions the replica needs so `VACUUM` does not remove them

<details><summary>Answer</summary>

**D.** The price is bloat on the primary. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What is `pg_rewind` for?

- A) to return the old primary as a replica without a full copy
- B) to speed up replication
- C) to roll back a transaction
- D) to create a slot

<details><summary>Answer</summary>

**A.** After promotion the histories diverge. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does PostgreSQL logical replication not transfer?

- A) `INSERT`
- B) `DELETE`
- C) structure changes (DDL) and sequences
- D) `UPDATE`

<details><summary>Answer</summary>

**C.** Subscriber tables are created by hand. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
