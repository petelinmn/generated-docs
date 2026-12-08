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
updated: 2026-12-08
---

# Quiz: Product catalogue search

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `name^3` do?

- A) Searches three fields
- B) Boosts matches in `name`
- C) Requires three matches
- D) Limits to three hits

<details><summary>Answer</summary>

**B.** A field boost.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where does the "in stock" condition go?

- A) `should`
- B) `highlight`
- C) `filter`
- D) `must`

<details><summary>Answer</summary>

**C.** It excludes without scoring.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why is `Notebook Air` found by `laptop`?

- A) Stemming
- B) Fuzziness
- C) Chance
- D) Search analyzer synonyms

<details><summary>Answer</summary>

**D.** `laptop, notebook`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What protects against unexpected fields?

- A) `dynamic: strict`
- B) `number_of_replicas`
- C) `scaling_factor`
- D) An alias

<details><summary>Answer</summary>

**A.** The document is rejected.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Brand counts must not change when a brand is picked. How?

- A) `collapse`
- B) `post_filter`
- C) A `bool` filter
- D) `min_score`

<details><summary>Answer</summary>

**B.** Aggregations run before it.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What breaks if `edge_ngram` also applies to the query?

- A) A mapping error
- B) Highlighting vanishes
- C) Far too much matches
- D) Nothing matches

<details><summary>Answer</summary>

**C.** The query breaks into short prefixes.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to move search to a new index with no downtime?

- A) Delete and recreate
- B) Rename the index
- C) Restart the node
- D) Switch the alias atomically

<details><summary>Answer</summary>

**D.** `_aliases` applies actions together.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `fuzziness: AUTO` for a two-letter word:

- A) No edits
- B) One
- C) Two
- D) Any number

<details><summary>Answer</summary>

**A.** Short words must match exactly.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `hits.total` count with `collapse`?

- A) Zero
- B) All matching documents
- C) The number of groups
- D) The page size

<details><summary>Answer</summary>

**B.** Grouping does not affect it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to check a new boost did not worsen search?

- A) Add shards
- B) Check `green`
- C) Run rated queries
- D) Look at `took`

<details><summary>Answer</summary>

**C.** A quality metric is needed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why not take `query_string` from users?

- A) It cannot search
- B) It was removed
- C) Numbers only
- D) Syntax errors and costly queries

<details><summary>Answer</summary>

**D.** The query must be controlled.
→ [Expert theory](expert.en.md)

</details>
