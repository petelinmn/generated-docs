---
title: "Quiz: backups"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: backups

🌐 [Русский](quiz.ru.md) · **English**

> The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `pg_dump` copy?

- A) The whole cluster
- B) One database
- C) WAL only
- D) Roles and all databases

<details><summary>Answer</summary>

**B.** Roles need `pg_dumpall --globals-only`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What restores a plain SQL dump?

- A) `pg_restore`
- B) `psql`
- C) `pg_basebackup`
- D) `createdb`

<details><summary>Answer</summary>

**B.** `pg_restore` is for custom, directory and tar. → [Basics](basics.en.md)

</details>

## 3. 🟢 Does `pg_dump` block writes?

- A) Yes, the whole database
- B) No; it conflicts with exclusive locks
- C) Inserts only
- D) Only on a replica

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 What to do after a logical restore?

- A) `ANALYZE`
- B) `DROP`
- C) `pg_promote()`
- D) Never anything

<details><summary>Answer</summary>

**A.** A dump carries no statistics. → [Basics](basics.en.md)

</details>

## 5. 🟡 Which format supports a parallel dump?

- A) plain
- B) custom
- C) directory
- D) tar

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `pg_restore -t c` restore?

- A) The table with all dependencies
- B) The table and data without its keys and indexes
- C) Indexes only
- D) The whole schema

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select everything PITR needs

- [ ] A) A physical backup
- [ ] B) A WAL archive from that point
- [ ] C) `recovery.signal`
- [ ] D) A logical subscription

<details><summary>Answer</summary>

**A, B, C.** → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the bug: `archive_command = 'cp %p /arch/%f; true'`

<details><summary>Answer</summary>

It always succeeds: a failed copy counts as archived, WAL is removed and the chain breaks. It can also overwrite a file. Use `test ! -f /arch/%f && cp %p /arch/%f`.

→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is RPO?

- A) Recovery time
- B) Tolerable amount of lost data
- C) Number of replicas
- D) Backup size

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 10. 🔴 The default action on reaching the recovery target?

- A) `promote`
- B) `pause`
- C) `shutdown`
- D) Rollback

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 11. 🔴 What must be on for incremental backups?

- A) `summarize_wal`
- B) `hot_standby_feedback`
- C) `wal_level=minimal`
- D) `fsync=off`

<details><summary>Answer</summary>

**A.** → [Expert](expert.en.md)

</details>

## 12. 🔴 Open question: a table was dropped at 14:05. How do you get it back without losing later writes?

<details><summary>Key points of a good answer</summary>

- Run PITR into a **separate** cluster, to just before the drop.
- Export the table with `pg_dump` and load it into the live database.
- Do not roll the live cluster back.

→ [Expert](expert.en.md)

</details>
