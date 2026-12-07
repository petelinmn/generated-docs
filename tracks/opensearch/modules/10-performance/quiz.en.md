---
title: "Quiz: Performance"
lang: en
track: opensearch
kind: module
doc: quiz
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Quiz: Performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to put `status = error` that should not affect ranking?

- A) In `sort`
- B) In `filter`
- C) In `must`
- D) In `should`

<details><summary>Answer</summary>

**B.** Cheaper and cacheable.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to shrink a response?

- A) Add replicas
- B) Turn on profile
- C) Select the needed fields
- D) Raise `size`

<details><summary>Answer</summary>

**C.** `_source` filters fields.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to use for deep paging?

- A) A large `from`
- B) Many `should`
- C) `track_total_hits`
- D) `search_after`

<details><summary>Answer</summary>

**D.** It accumulates nothing skipped.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A search shows `10000, gte` by default. This means:

- A) At least 10,000 matches
- B) Exactly 10,000
- C) An error
- D) 10,000 documents returned

<details><summary>Answer</summary>

**A.** Counting stopped at the threshold.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A `size: 0` aggregation repeats while writes refresh the index. The cache:

- A) is not used for aggregations
- B) will be invalidated often
- C) is never invalidated
- D) serves the old answer forever

<details><summary>Answer</summary>

**B.** Changes invalidate it.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A `*42` query on a `keyword` is slow on a big index. Why?

- A) The OS cache fails
- B) `keyword` is not indexed
- C) Terms must be scanned
- D) There is no score

<details><summary>Answer</summary>

**C.** A leading star cannot use a prefix.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A fielddata error while aggregating. The fix?

- A) Double the heap
- B) Enable profile
- C) Remove the aggregation forever
- D) Aggregate on a `keyword` field

<details><summary>Answer</summary>

**D.** Fix the mapping and reindex.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `refresh_interval: -1` do?

- A) Disables periodic refresh
- B) Deletes the index
- C) Refreshes after every write
- D) Disables writes

<details><summary>Answer</summary>

**A.** Remember to restore it.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A node with 64 GB of memory should get a heap of:

- A) 1 GB
- B) about 30 GB
- C) 64 GB
- D) 48 GB

<details><summary>Answer</summary>

**B.** Half and below the compressed-pointer threshold.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is forcemerge harmful on an actively written index?

- A) It changes the mapping
- B) It disables replicas
- C) It creates huge segments that rarely get rid of deletes
- D) It loses documents

<details><summary>Answer</summary>

**C.** Only for finished indexes.
→ [Expert theory](expert.en.md)

</details>
