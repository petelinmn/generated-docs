---
title: "Quiz: query execution"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
status: draft
updated: 2026-12-28
---

# Quiz: query execution

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which stage replaces a view with its definition?

- A) parse
- B) execute
- C) rewrite
- D) plan

<details><summary>Answer</summary>

**C.** So a view has no plan.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does an operator's `next()` return?

- A) the next row or `None`
- B) all rows
- C) the cost
- D) a page number

<details><summary>Answer</summary>

**A.** A pull model.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many rows did `Scan` read under `Limit 5` of even numbers from a million?

- A) 1,000,000
- B) 5
- C) 500,000
- D) 9

<details><summary>Answer</summary>

**D.** Laziness.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which operator blocks the pipeline?

- A) Filter
- B) Sort
- C) Project
- D) Limit

<details><summary>Answer</summary>

**B.** All input is needed.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What did `Materialize` with `loops=50` show?

- A) 50 table reads
- B) the inner side was remembered and returned repeatedly
- C) a sort of 50 rows
- D) a planner error

<details><summary>Answer</summary>

**B.** The query to `users` ran once.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `Batches: 1` at `HashAggregate` mean?

- A) one thread
- B) one group
- C) one index
- D) the hash table fit in memory

<details><summary>Answer</summary>

**D.** Otherwise data spills to disk.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is vectorized execution faster?

- A) call overhead is divided by the batch
- B) it uses disk
- C) there are no blocking operators
- D) less data

<details><summary>Answer</summary>

**A.** about 5× in the worked example.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 At how many tables does the genetic optimizer kick in by default?

- A) 8
- B) 10
- C) 12
- D) 20

<details><summary>Answer</summary>

**C.** `geqo_threshold = 12`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `Seq Scan` with one per-row condition cost (636 pages, 100,000 rows)?

- A) 1636
- B) 1886
- C) 2637
- D) 636

<details><summary>Answer</summary>

**B.** 1636 + 100,000 × 0.0025.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does the planner build before choosing a plan?

- A) bytecode
- B) indexes
- C) pages
- D) paths with costs

<details><summary>Answer</summary>

**D.** A path is turned into a plan.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 How is a view implemented in PostgreSQL?

- A) a `_RETURN` rule expanded into a subquery
- B) a separate table
- C) an index
- D) a result cache

<details><summary>Answer</summary>

**A.** Then pull-up.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why does `LIMIT` affect plan choice?

- A) it limits memory
- B) it disables indexes
- C) startup cost matters
- D) it forbids sorting

<details><summary>Answer</summary>

**C.** The first rows matter more than total cost.
→ [Expert](expert.en.md)

</details>
