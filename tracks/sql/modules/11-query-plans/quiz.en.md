---
title: "Quiz: query plans"
lang: en
track: sql
kind: module
doc: quiz
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
status: draft
updated: 2026-12-15
---

# Quiz: query plans

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Does plain `EXPLAIN` execute the query?

- A) yes
- B) no
- C) only `SELECT`
- D) only with an index

<details><summary>Answer</summary>

**B.** It only builds the plan.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Rows Removed by Filter` show?

- A) rows deleted from the table
- B) rows with an error
- C) duplicates
- D) rows read and discarded by the filter

<details><summary>Answer</summary>

**D.** A signal: an index may be needed.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which numbers do you compare first?

- A) `rows` and `actual rows`
- B) `cost` and `width`
- C) `loops` and `Buffers`
- D) `width` and `rows`

<details><summary>Answer</summary>

**A.** Estimate versus fact.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to read the plan tree?

- A) top to bottom in order
- B) only the root
- C) from leaves (nested nodes) to the root
- D) alphabetically

<details><summary>Answer</summary>

**C.** Leaves feed rows to parents.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 How to safely measure `DELETE` with `EXPLAIN ANALYZE`?

- A) impossible
- B) in a transaction with `ROLLBACK`
- C) only on a server copy
- D) adding `LIMIT`

<details><summary>Answer</summary>

**B.** Verified: 100,000 rows after rollback.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Which join fits 19 outer rows and an index on the inner table?

- A) Hash Join
- B) Merge Join
- C) Nested Loop
- D) `Seq Scan`

<details><summary>Answer</summary>

**C.** The planner chose it.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why was `zip = 'Z7' AND city = 'C7'` estimated at 1 row instead of 100?

- A) conditions are assumed independent
- B) the index is corrupt
- C) `ANALYZE` was not run
- D) columns are text

<details><summary>Answer</summary>

**A.** `CREATE STATISTICS` is needed.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `Sort Method: external merge Disk` mean?

- A) sort by index
- B) parallel sort
- C) no sort needed
- D) data did not fit in `work_mem`

<details><summary>Answer</summary>

**D.** Raise `work_mem` carefully.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does the index `(customer_id, created DESC)` give for "latest order"?

- A) speeds up `INSERT`
- B) removes the sort and reads one row
- C) removes duplicates
- D) makes the query parallel

<details><summary>Answer</summary>

**B.** Plan `Limit → Index Scan`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What is `Memoize` for?

- A) sorting
- B) statistics cache
- C) a cache of lookup results on the inner side of Nested Loop
- D) a log

<details><summary>Answer</summary>

**C.** `Hits` and `Misses` in the plan.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What do the two numbers in `cost=a..b` mean?

- A) min and max time
- B) rows and width
- C) read and write
- D) startup and total cost

<details><summary>Answer</summary>

**D.** In planner units.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why multiply when `loops=N`?

- A) `actual rows` and time are per pass of the node
- B) time is in minutes
- C) `rows` is the estimate
- D) `loops` are threads

<details><summary>Answer</summary>

**A.** The total is the product.
→ [Expert](expert.en.md)

</details>
