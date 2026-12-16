---
title: "Quiz: backup and RMAN"
lang: en
track: oracle
kind: module
doc: quiz
slug: 11-backup-and-rman
part: 3
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
status: draft
updated: 2026-12-16
---

# Quiz: backup and RMAN

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does RMAN copy?

- A) Only users
- B) Client settings
- C) Database files and logs
- D) Only SQL texts

<details><summary>Answer</summary>

**C.** A physical backup.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `RECOVER` do?

- A) Copies to a cloud
- B) Deletes backups
- C) Compresses
- D) Applies changes from the logs

<details><summary>Answer</summary>

**D.** Rolls forward.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What exports a schema logically?

- A) `expdp`
- B) `rman`
- C) `sqlldr`
- D) `tkprof`

<details><summary>Answer</summary>

**A.** Data Pump.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to get a dropped table from the recycle bin?

- A) `RECOVER TABLE`
- B) `FLASHBACK TABLE … TO BEFORE DROP`
- C) `ROLLBACK`
- D) `UNDROP`

<details><summary>Answer</summary>

**B.** The recycle bin.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why were rows added after the backup recovered?

- A) They were in the cache
- B) Data Pump
- C) `RECOVER` applied the logs
- D) A backup updates itself

<details><summary>Answer</summary>

**C.** Redo from archived and current logs.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is needed for a hot backup?

- A) Stopping the database
- B) RAC
- C) Data Guard
- D) `ARCHIVELOG`

<details><summary>Answer</summary>

**D.** Logs are kept.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `RESTORE … VALIDATE` do?

- A) Checks a backup without restoring
- B) Restores the database
- C) Deletes damaged parts
- D) Creates a backup

<details><summary>Answer</summary>

**A.** Reading and checking.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where does `expdp` create the file?

- A) In redo
- B) In a directory on the server
- C) On the client
- D) In a table

<details><summary>Answer</summary>

**B.** A server utility.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 After incomplete recovery the database is opened…

- A) in `NOARCHIVELOG`
- B) `READ ONLY` forever
- C) with `RESETLOGS`
- D) with a plain `OPEN`

<details><summary>Answer</summary>

**C.** A new log branch.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What will a daily export not save?

- A) A table dropped yesterday
- B) Moving a schema
- C) A copy of the structure
- D) Changes after the export

<details><summary>Answer</summary>

**D.** No roll forward.
→ [Expert](expert.en.md)

</details>
