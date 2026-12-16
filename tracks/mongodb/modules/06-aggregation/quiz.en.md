---
title: "Quiz: aggregation pipeline"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
status: draft
updated: 2026-12-16
---

# Quiz: aggregation pipeline

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which stage filters?

- A) `$group`
- B) `$project`
- C) `$unwind`
- D) `$match`

<details><summary>Answer</summary>

**D.** Like WHERE.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `$group` do?

- A) Aggregates by key
- B) Sorts
- C) Joins
- D) Deletes

<details><summary>Answer</summary>

**A.** The key is `_id`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `$unwind` do?

- A) Counts
- B) Expands an array
- C) Folds documents
- D) Creates an index

<details><summary>Answer</summary>

**B.** A document per element.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 The analogue of `$lookup`?

- A) CROSS JOIN
- B) INSERT
- C) LEFT JOIN
- D) UNION

<details><summary>Answer</summary>

**C.** Unmatched ones stay with an empty array.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Where to put `$match`?

- A) Always at the end
- B) After `$facet`
- C) It does not matter
- D) Early

<details><summary>Answer</summary>

**D.** Less work and an index.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happened to document 4 after `$unwind`?

- A) It disappeared
- B) It stayed with null
- C) An error
- D) It doubled

<details><summary>Answer</summary>

**A.** An empty array.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `$merge` write?

- A) Nothing
- B) The result into a collection
- C) A log
- D) An index

<details><summary>Answer</summary>

**B.** Incrementally.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `$setWindowFields` give?

- A) Sharding
- B) TTL
- C) Window functions
- D) UI windows

<details><summary>Answer</summary>

**C.** Running sums.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 The size limit of a `$facet` result?

- A) 100 GiB
- B) No limit
- C) 1 MiB
- D) 16 MiB per document

<details><summary>Answer</summary>

**D.** It is one document.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why may an index not serve a `$sort` after `$group`?

- A) The documents are already new
- B) Indexes are forbidden
- C) A hint is always needed
- D) Only `$out`

<details><summary>Answer</summary>

**A.** The index refers to source documents.
→ [Expert](expert.en.md)

</details>
