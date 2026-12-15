---
title: "Quiz: columnar storage"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
status: draft
updated: 2026-12-15
---

# Quiz: columnar storage

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which layout is better for the query "the sum of one column over a billion rows"?

- A) row
- B) the same
- C) column
- D) depends on the DBMS

<details><summary>Answer</summary>

**C.** Only the needed column is read. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many pages did `sum(c3)` read on the wide table?

- A) all 3410
- B) 253
- C) 1328
- D) 1

<details><summary>Answer</summary>

**A.** A page is read whole with all columns. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why does a row of an `int` and seven `bigint`s take 88 bytes?

- A) it is set in the settings
- B) because of compression
- C) an index is stored in the row
- D) 24 header + 4 + 4 alignment + 56

<details><summary>Answer</summary>

**D.** `bigint` is aligned to 8 bytes. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What makes `Index Only Scan` like a column read?

- A) it reads the whole table
- B) it reads a narrow copy of one column
- C) it reads no data
- D) it uses compression

<details><summary>Answer</summary>

**B.** 253 pages against 3410. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why was RLE on the unsorted `country` worse than raw data?

- A) a bug
- B) the runs are short, each takes a pair
- C) few values
- D) few rows

<details><summary>Answer</summary>

**B.** 87,506 runs of 12 bytes. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How many bits per value did delta encoding give for `ts`?

- A) 64
- B) 32
- C) 16
- D) 3

<details><summary>Answer</summary>

**D.** Differences are small. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is a selection vector?

- A) a list of row numbers that passed the filter
- B) an index
- C) a dictionary
- D) a value range

<details><summary>Answer</summary>

**A.** Other columns are read only by it. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many values did late materialization read?

- A) 600,000
- B) 24,919
- C) 249,838
- D) 200,000

<details><summary>Answer</summary>

**C.** The whole `country` + 2 values per matching row. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is the price of the column layout?

- A) slow aggregates
- B) costly row assembly and changes
- C) a huge size
- D) no compression

<details><summary>Answer</summary>

**B.** An insert is a write into every column. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What are zone maps for?

- A) for compression
- B) for inserting
- C) for sorting
- D) to skip blocks whose range does not match the condition

<details><summary>Answer</summary>

**D.** The minimum and maximum of a block. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 How does a sparse index differ from a B-tree?

- A) one entry per group of rows (a granule), not per row
- B) it stores all rows
- C) it does not use sorting
- D) it is built for each value

<details><summary>Answer</summary>

**A.** A granule is 8192 rows in ClickHouse. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How do column systems usually handle changes?

- A) edit the value in place
- B) lock the whole table
- C) new immutable blocks + a background merge (and a mask of deleted rows)
- D) they support no changes

<details><summary>Answer</summary>

**C.** Like compaction in an LSM. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
