---
title: "Quiz: b-trees"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 02-btree
part: 1
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
status: draft
updated: 2026-12-15
---

# Quiz: b-trees

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why is a B-tree shallow?

- A) keys are compressed
- B) a node holds hundreds of keys
- C) the tree is kept in memory
- D) keys are sorted

<details><summary>Answer</summary>

**B.** Fan-out defines the height.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where do values lie in a B+-tree?

- A) only in leaves
- B) in all nodes
- C) only in the root
- D) in inner nodes

<details><summary>Answer</summary>

**A.** Inner nodes are separators.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happens when the root overflows?

- A) the insert is rejected
- B) the root shrinks
- C) the tree grows a level
- D) the page is deleted

<details><summary>Answer</summary>

**C.** All leaves stay at the same depth.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many pages does a point lookup read in a three-level index?

- A) one
- B) two
- C) all leaves
- D) a page per level

<details><summary>Answer</summary>

**D.** Plus a table page.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What fill do ascending keys give when splitting in half?

- A) 100%
- B) about 50%
- C) about 90%
- D) about 30%

<details><summary>Answer</summary>

**B.** The left half is never filled again.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does PostgreSQL avoid 50% on an ascending key?

- A) compression
- B) a bigger page
- C) disables splitting
- D) an uneven split of the rightmost leaf

<details><summary>Answer</summary>

**D.** The leaf is filled to `fillfactor` 90.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a UUID v4 index bigger?

- A) a 16-byte key and random inserts
- B) UUID does not compress
- C) no deduplication
- D) the index stores the table

<details><summary>Answer</summary>

**A.** 9264 kB against 6600 kB.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does deduplication do?

- A) deletes rows
- B) sorts keys
- C) stores a key once with an address list
- D) splits pages

<details><summary>Answer</summary>

**C.** The index became three times smaller.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `Heap Fetches: 0` show?

- A) the table is empty
- B) the table did not have to be read
- C) the index is corrupted
- D) no statistics

<details><summary>Answer</summary>

**B.** The visibility map is filled by `VACUUM`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What is the right link for in the Lehman–Yao scheme?

- A) to speed up traversal
- B) to store values
- C) to compress keys
- D) to catch up with a concurrent split

<details><summary>Answer</summary>

**D.** A reader goes right without locking the parent.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What do the leaves of an InnoDB secondary index store?

- A) the primary key value
- B) the row TID
- C) the row itself
- D) the table page

<details><summary>Answer</summary>

**A.** In PostgreSQL — the TID.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How is a bloated index cured?

- A) `VACUUM FULL` of the index
- B) `ANALYZE`
- C) `REINDEX`
- D) `CLUSTER` without a table

<details><summary>Answer</summary>

**C.** `REINDEX CONCURRENTLY` does not block writes.
→ [Expert](expert.en.md)

</details>
