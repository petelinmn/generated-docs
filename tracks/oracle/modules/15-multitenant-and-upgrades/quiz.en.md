---
title: "Quiz: multitenant and upgrades"
lang: en
track: oracle
kind: module
doc: quiz
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
status: draft
updated: 2026-12-16
---

# Quiz: multitenant and upgrades

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where does an application live?

- A) In redo
- B) In the listener
- C) In a PDB
- D) In `PDB$SEED`

<details><summary>Answer</summary>

**C.** A pluggable database.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is `PDB$SEED`?

- A) A working database
- B) A log
- C) A user
- D) A template

<details><summary>Answer</summary>

**D.** Read only.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to change container?

- A) `ALTER SESSION SET CONTAINER`
- B) `USE`
- C) `CONNECT CONTAINER`
- D) `SET SCHEMA`

<details><summary>Answer</summary>

**A.** For privileged users.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does cloning do?

- A) Upgrades the version
- B) Copies a PDB with data
- C) Copies only users
- D) Creates an index

<details><summary>Answer</summary>

**B.** A full copy.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Are users of one PDB visible in another?

- A) Read only
- B) Only application `SYS` objects
- C) No
- D) Yes

<details><summary>Answer</summary>

**C.** Isolation.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 The prefix of a common user?

- A) `g##`
- B) `sys_`
- C) `pdb_`
- D) `c##`

<details><summary>Answer</summary>

**D.** By default.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What stays after `UNPLUG` and `DROP … KEEP DATAFILES`?

- A) Data files and XML
- B) Nothing
- C) Only XML
- D) Only redo

<details><summary>Answer</summary>

**A.** It can be plugged in again.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why `SAVE STATE`?

- A) To encrypt
- B) To open the PDB after a restart
- C) To make a backup
- D) To compress

<details><summary>Answer</summary>

**B.** Otherwise it is closed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Can `COMPATIBLE` be lowered?

- A) Only in a PDB
- B) Without a restart
- C) No
- D) Always

<details><summary>Answer</summary>

**C.** Irreversible.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What do all PDBs share?

- A) Users
- B) Application tables
- C) Application services
- D) Redo and background processes

<details><summary>Answer</summary>

**D.** The CDB level.
→ [Expert](expert.en.md)

</details>
