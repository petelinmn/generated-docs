---
title: "Quiz: Product catalogue search"
lang: en
track: opensearch
kind: recipe
doc: quiz
slug: product-search
part: 2
tags: [opensearch, product-search, faceted-search, autocomplete, relevance]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Quiz: Product catalogue search

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does the "in stock" condition go?

- A) `highlight`
- B) `filter`
- C) `must`
- D) `should`

<details><summary>Answer</summary>

**B.** It excludes without scoring.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why is `Notebook Air` found by `laptop`?

- A) Fuzziness
- B) Chance
- C) Search analyzer synonyms
- D) Stemming

<details><summary>Answer</summary>

**C.** `laptop, notebook`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What protects against unexpected fields?

- A) `number_of_replicas`
- B) `scaling_factor`
- C) An alias
- D) `dynamic: strict`

<details><summary>Answer</summary>

**D.** The document is rejected.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Brand counts must not change when a brand is picked. How?

- A) `post_filter`
- B) A `bool` filter
- C) `min_score`
- D) `collapse`

<details><summary>Answer</summary>

**A.** Aggregations run before it.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What breaks if `edge_ngram` also applies to the query?

- A) Highlighting vanishes
- B) Far too much matches
- C) Nothing matches
- D) A mapping error

<details><summary>Answer</summary>

**B.** The query breaks into short prefixes.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to move search to a new index with no downtime?

- A) Rename the index
- B) Restart the node
- C) Switch the alias atomically
- D) Delete and recreate

<details><summary>Answer</summary>

**C.** `_aliases` applies actions together.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `fuzziness: AUTO` for a two-letter word:

- A) One
- B) Two
- C) Any number
- D) No edits

<details><summary>Answer</summary>

**D.** Short words must match exactly.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What does `hits.total` count with `collapse`?

- A) All matching documents
- B) The number of groups
- C) The page size
- D) Zero

<details><summary>Answer</summary>

**A.** Grouping does not affect it.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 How to check a new boost did not worsen search?

- A) Check `green`
- B) Run rated queries
- C) Look at `took`
- D) Add shards

<details><summary>Answer</summary>

**B.** A quality metric is needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why not take `query_string` from users?

- A) It was removed
- B) Numbers only
- C) Syntax errors and costly queries
- D) It cannot search

<details><summary>Answer</summary>

**C.** The query must be controlled.
→ [Expert theory](expert.en.md)

</details>
