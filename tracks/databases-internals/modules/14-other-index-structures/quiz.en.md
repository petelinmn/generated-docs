---
title: "Quiz: other index structures"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
status: draft
updated: 2026-12-15
---

# Quiz: other index structures

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which conditions does a hash index serve?

- A) any
- B) equality only
- C) ranges only
- D) sorting only

<details><summary>Answer</summary>

**B.** Hashes have no order. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does a bitmap index solve `A AND B`?

- A) by scanning rows
- B) by sorting
- C) by a hash join
- D) by a bitwise AND of two masks

<details><summary>Answer</summary>

**D.** 8467 rows, as with a full scan. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does an inverted index store?

- A) a list of documents per term
- B) a list of pages per document
- C) only document hashes
- D) the row order

<details><summary>Answer</summary>

**A.** A posting list. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the word `queries` become in an English-configuration `tsvector`?

- A) queries
- B) query
- C) queri
- D) Queries

<details><summary>Answer</summary>

**C.** Stemming. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Where do new GIN entries go first under `fastupdate`?

- A) straight into the tree
- B) into the pending list
- C) only into WAL
- D) into the table

<details><summary>Answer</summary>

**B.** 1 page and 50 entries before `VACUUM`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is needed for an indexed `LIKE '%7alph%'`?

- A) a B-tree
- B) hash
- C) BRIN
- D) GIN/GiST with `pg_trgm`

<details><summary>Answer</summary>

**D.** `gin_trgm_ops`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a nearest-neighbor index possible in GiST but not in a B-tree?

- A) GiST orders the traversal by distance to the region
- B) a B-tree is slower
- C) GiST stores hashes
- D) a B-tree has no pages

<details><summary>Answer</summary>

**A.** `Order By: (p <-> …)` in the plan. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What rejected the insertion of the booking `[11:30, 12:30)` of room 1?

- A) `UNIQUE`
- B) `CHECK`
- C) `EXCLUDE USING gist`
- D) a foreign key

<details><summary>Answer</summary>

**C.** An overlap with `[10:00, 12:00)`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 About how many times smaller was BRIN than the B-tree on 500,000 timestamps?

- A) 2
- B) 450
- C) 5
- D) the same

<details><summary>Answer</summary>

**B.** 24 kB and 11 MB. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 When is BRIN useless?

- A) always
- B) on small tables
- C) when values do not correlate with the physical order
- D) on numbers

<details><summary>Answer</summary>

**C.** On the shuffled copy the plan is a sequential scan. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What errors can a Bloom filter make?

- A) false positives but not false negatives
- B) false negatives
- C) both kinds
- D) none

<details><summary>Answer</summary>

**A.** Hence the plan with `Recheck Cond`. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why does an expression index on `to_tsvector('english', body)` not work with `to_tsvector('simple', body)` in the query?

- A) case
- B) version
- C) size
- D) the expression in the query must match the index, including the configuration

<details><summary>Answer</summary>

**D.** The configuration is part of the expression. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
