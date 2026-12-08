---
title: "Quiz: Hybrid search"
lang: en
track: opensearch
kind: recipe
doc: quiz
slug: hybrid-search
part: 3
tags: [opensearch, hybrid-search, vector-search, embeddings, rrf]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0; sentence-transformers 6.3.0; all-MiniLM-L6-v2"
status: draft
updated: 2026-12-08
---

# Quiz: Hybrid search

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a `knn_vector` field hold?

- A) An inverted index
- B) A fixed-dimension vector
- C) A word list
- D) Any JSON

<details><summary>Answer</summary>

**B.** The mapping sets the dimension.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 For the query `E1042` the more reliable choice is:

- A) An aggregation
- B) Fuzziness 2
- C) Text search
- D) Vector only

<details><summary>Answer</summary>

**C.** An exact string is needed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which model encodes the query?

- A) Any with the same dimension
- B) A newer one
- C) None
- D) The same as for documents

<details><summary>Answer</summary>

**D.** The spaces must match.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Does k-NN return anything for gibberish?

- A) Yes, the nearest neighbours
- B) No
- C) An error
- D) Only with BM25

<details><summary>Answer</summary>

**A.** There are always neighbours.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The order of weights in `normalization-processor`:

- A) Random
- B) The subquery order
- C) Alphabetical
- D) Text always second

<details><summary>Answer</summary>

**B.** Weights are positional.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happens to `hybrid` without a normalisation pipeline?

- A) Vectors are deleted
- B) Quality is unaffected
- C) Scores are not brought to one scale
- D) RRF turns on

<details><summary>Answer</summary>

**C.** The pipeline does the fusion.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to choose between RRF and weights?

- A) RRF is always better
- B) By cluster speed
- C) By shard count
- D) Measure on judged queries

<details><summary>Answer</summary>

**D.** It depends on the corpus.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why filter inside the query rather than after?

- A) Otherwise all neighbours may be filtered out
- B) Otherwise a syntax error
- C) Scores double
- D) It does not matter

<details><summary>Answer</summary>

**A.** `k` is chosen before `post_filter`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A 3000-word article, the answer at the end. What does a single vector capture?

- A) The vector gets longer
- B) The end is not in the vector
- C) Everything counts equally
- D) An indexing error

<details><summary>Answer</summary>

**B.** The model truncates input.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A new model version with the same dimension appears. What to do?

- A) Append new vectors to old
- B) Nothing
- C) Recompute all vectors into a new index
- D) Encode only queries with it

<details><summary>Answer</summary>

**C.** The spaces differ.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why can an RRF score not serve as a confidence threshold?

- A) It is always 1
- B) It is negative
- C) It is random
- D) It depends on positions only

<details><summary>Answer</summary>

**D.** The best of bad results is still first.
→ [Expert theory](expert.en.md)

</details>
