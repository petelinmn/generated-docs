---
title: "Quiz: oracle architecture"
lang: en
track: oracle
kind: module
doc: quiz
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
status: draft
updated: 2026-12-16
---

# Quiz: oracle architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is part of an Oracle instance?

- A) The SGA and background processes
- B) Only the data files
- C) All PDBs on disk
- D) The client and the server

<details><summary>Answer</summary>

**A.** An instance is memory and processes; the files form the database.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a schema?

- A) A group of tablespaces
- B) The objects of the user with the same name
- C) A file on disk
- D) A pluggable database

<details><summary>Answer</summary>

**B.** In Oracle a schema and a user are one to one.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 A newly created empty table in `USER_SEGMENTS`…

- A) is shown as an index
- B) raises an error
- C) is usually absent
- D) always takes 1 GB

<details><summary>Answer</summary>

**C.** The segment is created on the first insert.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 The smallest unit of reading and writing data?

- A) Extent
- B) Segment
- C) Tablespace
- D) Block

<details><summary>Answer</summary>

**D.** Extents and segments are made of blocks.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What must Oracle write to disk for `COMMIT` to finish?

- A) The redo of the transaction
- B) All modified data blocks
- C) The whole Buffer Cache
- D) Nothing

<details><summary>Answer</summary>

**A.** `LGWR` writes redo; `DBW0` writes the blocks later.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is the name of `MyTable` created without quotes?

- A) The name is forbidden
- B) `MYTABLE`
- C) `MyTable`
- D) `mytable`

<details><summary>Answer</summary>

**B.** Unquoted names are converted to upper case.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where are query plans cached?

- A) The client PGA
- B) Data files
- C) Shared Pool
- D) Redo Buffers

<details><summary>Answer</summary>

**C.** Cursors and plans are in the Shared Pool.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 100 queries with different literals give…

- A) 1 cursor
- B) 0 cursors
- C) an error
- D) 100 cursors

<details><summary>Answer</summary>

**D.** The texts differ, so the cursors differ (with `CURSOR_SHARING=EXACT`).
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 After a `DELETE` of all rows a full table scan…

- A) reads the blocks up to the high water mark
- B) reads nothing
- C) reads only an index
- D) first shrinks the table

<details><summary>Answer</summary>

**A.** The mark is lowered by `TRUNCATE`, shrink or `MOVE`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why not store a `ROWID` in another table as a reference?

- A) It is the same for all rows
- B) The address changes when rows are moved
- C) It is always `NULL`
- D) It cannot be selected

<details><summary>Answer</summary>

**B.** `MOVE`, shrink and partition operations change addresses.
→ [Expert](expert.en.md)

</details>
