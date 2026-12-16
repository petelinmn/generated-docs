---
title: "Quiz: partitioning"
lang: en
track: oracle
kind: module
doc: quiz
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
status: draft
updated: 2026-12-16
---

# Quiz: partitioning

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a partition?

- A) A schema
- B) A separate segment with part of the rows
- C) A copy of the table
- D) An index

<details><summary>Answer</summary>

**B.** The table is logically one.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `INTERVAL` do?

- A) Slows inserts
- B) Copies data
- C) Creates new partitions automatically
- D) Drops old ones

<details><summary>Answer</summary>

**C.** As values arrive.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What do `Pstart`/`Pstop` show?

- A) Time
- B) The number of rows
- C) Locks
- D) Which partitions are read

<details><summary>Answer</summary>

**D.** Pruning.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which kind suits dates?

- A) Range
- B) Hash
- C) None
- D) Only list

<details><summary>Answer</summary>

**A.** Ranges.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 `TO_CHAR(sold,'YYYY-MM') = …` reads…

- A) two
- B) all partitions
- C) one
- D) none

<details><summary>Answer</summary>

**B.** A function over the key.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 After `DROP PARTITION` without options a global index is…

- A) dropped
- B) rebuilt by itself
- C) `UNUSABLE`
- D) `VALID`

<details><summary>Answer</summary>

**C.** `UPDATE GLOBAL INDEXES` is needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 A row with an unknown value in a list table without `DEFAULT`?

- A) Goes to the first
- B) Creates a partition
- C) Disappears silently
- D) ORA-14400

<details><summary>Answer</summary>

**D.** No matching partition.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `EXCHANGE` do?

- A) Swaps segments
- B) Copies rows
- C) Drops the table
- D) Builds an index

<details><summary>Answer</summary>

**A.** A dictionary operation.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What must a unique local index include?

- A) Nothing
- B) The partitioning key
- C) All columns
- D) `ROWID`

<details><summary>Answer</summary>

**B.** Otherwise uniqueness cannot be checked within one partition.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does moving a row need `ROW MOVEMENT`?

- A) A rollback is needed
- B) It requires a DBA
- C) The `ROWID` changes
- D) The type changes

<details><summary>Answer</summary>

**C.** The physical address differs.
→ [Expert](expert.en.md)

</details>
