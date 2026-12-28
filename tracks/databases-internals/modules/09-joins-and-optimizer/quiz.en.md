---
title: "Quiz: joins and the optimizer"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
status: draft
updated: 2026-12-28
---

# Quiz: joins and the optimizer

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many comparisons did nested loop make on 2000 × 500 rows?

- A) about 2500
- B) 1,000,000
- C) 500
- D) 2000

<details><summary>Answer</summary>

**B.** All pairs `N × M`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which algorithm did PostgreSQL choose to join a large number of filtered orders with customers?

- A) nested loop
- B) merge
- C) a cross product
- D) hash join

<details><summary>Answer</summary>

**D.** The hash cost 4320 is lower than merge (4596) and nested loop (4467). See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why was `Seq Scan` chosen for `status = 'done'`?

- A) the condition selects ~99% of rows, an index is unprofitable
- B) there is no index
- C) the index is broken
- D) `Seq Scan` is always faster

<details><summary>Answer</summary>

**A.** An index is effective for a small share of rows. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `pg_stats` hold for a column?

- A) the rows themselves
- B) a query plan
- C) the distinct count, common values and their shares
- D) the file size

<details><summary>Answer</summary>

**C.** Statistics are gathered by `ANALYZE` over a sample. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why was the estimate for `city = 7 AND zip = 1007` 8 and the fact 400?

- A) the statistics were stale
- B) the assumption of independence of conditions
- C) there is no index
- D) a rounding error

<details><summary>Answer</summary>

**B.** `zip` is determined by `city`; the product of selectivities underestimates. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What fixed the estimate to 400?

- A) `VACUUM`
- B) raising `work_mem`
- C) an index on `zip`
- D) `CREATE STATISTICS … (dependencies)` and `ANALYZE`

<details><summary>Answer</summary>

**D.** Extended statistics store the dependency of columns. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many times is the worst join order costlier than the best in the example?

- A) ≈ 100
- B) 2
- C) the same
- D) 10,000

<details><summary>Answer</summary>

**A.** `ABCDE` versus `CBDEA`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which plan turned out better than the left-deep one in the worked example?

- A) any left-deep
- B) without joins
- C) the bushy `((D x E) x (C x (A x B)))`
- D) a cross product

<details><summary>Answer</summary>

**C.** Cost 422,000 against 802,000. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What happened to the cost with `join_collapse_limit = 1` and an unlucky `JOIN` order?

- A) it did not change
- B) it rose from 726 to 4659
- C) it fell
- D) no plan was built

<details><summary>Answer</summary>

**B.** Two large tables were joined first. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why are estimation errors especially dangerous for joins?

- A) joins do not use statistics
- B) they only give an inexact order
- C) they do not affect algorithm choice
- D) errors accumulate at every join in the chain

<details><summary>Answer</summary>

**D.** The join size estimate is multiplied along the chain. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does a hash join do when the table does not fit `work_mem`?

- A) works in batches through files on disk
- B) aborts the query
- C) switches to a nested loop without an index
- D) ignores `work_mem`

<details><summary>Answer</summary>

**A.** The plan shows `Batches > 1`. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 When does `NOT IN` not turn into an anti join?

- A) never
- B) when there is an index
- C) when the subquery can return `NULL`
- D) when the table is small

<details><summary>Answer</summary>

**C.** Three-valued logic changes the semantics; `NOT EXISTS` is safer. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
