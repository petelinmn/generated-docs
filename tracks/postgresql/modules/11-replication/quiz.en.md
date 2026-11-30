---
title: "Quiz: replication"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: replication

🌐 [Русский](quiz.ru.md) · **English**

> The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does physical replication send?

- A) SQL commands
- B) WAL changes
- C) A table dump
- D) Indexes only

<details><summary>Answer</summary>

**B.** SQL is not forwarded (A); a dump is a backup (C).

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does an `INSERT` on a physical standby return?

- A) Success
- B) A read-only transaction error
- C) It is redirected to the primary
- D) It is queued

<details><summary>Answer</summary>

**B.** A standby is read-only.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 The default mode?

- A) Asynchronous
- B) Synchronous
- C) Quorum
- D) There is no replication and it cannot be set up

<details><summary>Answer</summary>

**A.** `synchronous_standby_names` is empty.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Will a replica save you from `DROP TABLE`?

- A) Yes
- B) No, it is replayed on the replica
- C) Only a synchronous one
- D) A logical one always

<details><summary>Answer</summary>

**B.** A physical replica repeats everything. You need backups.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `sync_state = sync` mean?

- A) The replica has caught up forever
- B) `COMMIT` waits for this standby
- C) It is a logical replica
- D) The slot is off

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select everything NOT replicated logically

- [ ] A) DDL
- [ ] B) Sequence values
- [ ] C) `TRUNCATE`
- [ ] D) Large objects

<details><summary>Answer</summary>

**A, B, D.** `TRUNCATE` is replicated.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 An inactive slot leads to

- A) Old WAL being deleted
- B) WAL piling up
- C) Reads stopping
- D) Nothing

<details><summary>Answer</summary>

**B.** WAL is kept for the consumer.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the bug: on the publisher someone ran `ALTER TABLE t ADD COLUMN c int` and immediately wrote to `c`.

<details><summary>Answer</summary>

DDL is not replicated: the subscription stops with a missing column error. Add the column on the subscriber first.

→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `UPDATE` need in a publication?

- A) A replica identity
- B) `FOR ALL TABLES`
- C) Synchronous mode
- D) Superuser for every writer

<details><summary>Answer</summary>

**A.** Usually the primary key.

→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 The wait for a synchronous replica was cancelled. The transaction is:

- A) Rolled back
- B) Committed locally
- C) Hung forever
- D) Committed on the standby

<details><summary>Answer</summary>

**B.** The warning's `DETAIL` says so.

→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does `pg_rewind` require?

- A) `wal_log_hints` or data checksums
- B) `wal_level=logical`
- C) Synchronous replication
- D) An empty cluster

<details><summary>Answer</summary>

**A.**

→ [Expert](expert.en.md)

</details>

## 12. 🔴 Open question: standby queries are cancelled by recovery conflicts. What do you do?

<details><summary>Key points of a good answer</summary>

- Cause: `VACUUM` on the primary removed versions the query needs.
- `max_standby_streaming_delay`, at the cost of lag.
- `hot_standby_feedback`, at the cost of bloat on the primary.
- A separate replica for long reports.

→ [Expert](expert.en.md)

</details>
