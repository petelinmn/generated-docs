---
title: "Quiz: redo and recovery"
lang: en
track: oracle
kind: module
doc: quiz
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
status: draft
updated: 2026-12-16
---

# Quiz: redo and recovery

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is written to disk by the time `COMMIT` completes?

- A) Redo
- B) All data blocks
- C) Indexes
- D) Nothing

<details><summary>Answer</summary>

**A.** Write-ahead.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How are log groups used?

- A) To read queries
- B) In a circle
- C) Once
- D) Only on failure

<details><summary>Answer</summary>

**B.** A switch when full.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `ARCHIVELOG` give?

- A) Compression
- B) Redo turned off
- C) Point-in-time recovery
- D) Fast queries

<details><summary>Answer</summary>

**C.** The logs are kept.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is roll forward?

- A) A rollback
- B) Gathering statistics
- C) Copying
- D) Replaying changes from redo

<details><summary>Answer</summary>

**D.** The first stage of recovery.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why does `UPDATE` produce a lot of redo?

- A) Both data changes and undo are logged
- B) It always copies the table
- C) Because of statistics
- D) Always because of indexes

<details><summary>Answer</summary>

**A.** Both parts are logged.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a session wait for on `log file sync`?

- A) The client network
- B) The redo write
- C) Reading a table
- D) A row lock

<details><summary>Answer</summary>

**B.** The commit.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is rolled back with undo after a crash?

- A) Nothing
- B) Only DDL
- C) Uncommitted transactions
- D) All transactions

<details><summary>Answer</summary>

**C.** The second stage.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 The archive disk is full. What happens?

- A) Archives are always removed by themselves
- B) The database is dropped
- C) Redo is turned off
- D) Changes stop

<details><summary>Answer</summary>

**D.** A group cannot be overwritten.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Can `DBW0` write an uncommitted block?

- A) Yes
- B) No
- C) Only with `NOLOGGING`
- D) Only in RAC

<details><summary>Answer</summary>

**A.** That is why undo is needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is risky after a `NOLOGGING` load?

- A) Redo grows
- B) The blocks cannot be recovered from the logs
- C) Indexes disappear
- D) Reading is impossible

<details><summary>Answer</summary>

**B.** A new backup is needed.
→ [Expert](expert.en.md)

</details>
