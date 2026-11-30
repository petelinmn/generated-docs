---
title: "Quiz: operations"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: operations

🌐 [Русский](quiz.ru.md) · **English**

> The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 A setting with `context = postmaster` applies

- A) After a reload
- B) After a restart
- C) At once in the session
- D) Never

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Where does `ALTER SYSTEM` write?

- A) `pg_hba.conf`
- B) `postgresql.auto.conf`
- C) A session system table
- D) `.psqlrc`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you cancel a query without closing the connection?

- A) `pg_cancel_backend`
- B) `pg_terminate_backend`
- C) `kill -9`
- D) Restart

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 4. 🟢 Where do you see running queries?

- A) `pg_class`
- B) `pg_stat_activity`
- C) `pg_settings`
- D) `information_schema.tables`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `pg_stat_statements` need?

- A) `shared_preload_libraries` and `CREATE EXTENSION`
- B) Only `CREATE EXTENSION`, no restart
- C) `wal_level=logical`
- D) A replica

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 The default autovacuum threshold

- A) 50 rows + 20%
- B) 1000 rows
- C) 50%
- D) Once a day

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select what is true about `VACUUM FULL`

- [ ] A) Rewrites the table
- [ ] B) Takes `ACCESS EXCLUSIVE`
- [ ] C) Does not disturb reads
- [ ] D) Can shrink the file

<details><summary>Answer</summary>

**A, B, D.** → [Advanced](advanced.en.md)

</details>

## 8. 🟡 `work_mem` is a limit per

- A) Server
- B) Connection
- C) Sort or hash operation
- D) Table

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 9. 🟡 `ALTER DATABASE ... SET` takes effect

- A) At once in the current session
- B) From new connections
- C) After a server restart
- D) Never

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 10. 🔴 `pg_reload_conf()` returned `t`. Is everything applied?

- A) Yes
- B) No: check `pending_restart` and `pg_file_settings`
- C) On a standby only
- D) For `work_mem` only

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 11. 🔴 What stops `VACUUM` from removing dead rows?

- A) An old open transaction
- B) An index
- C) `work_mem`
- D) Table size

<details><summary>Answer</summary>

**A.** → [Expert](expert.en.md)

</details>

## 12. 🔴 Open question: the database disk grows fast. Your plan?

<details><summary>Key points of a good answer</summary>

- Separate data, WAL, temporary files and logs.
- Replication slots and archiving status.
- Dead rows and long transactions.
- The largest relations: `pg_total_relation_size`.

→ [Expert](expert.en.md)

</details>
