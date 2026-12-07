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
updated: 2026-12-07
---

# Quiz: Hybrid search

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 For the query `E1042` the more reliable choice is:

- A) Fuzziness 2
- B) Text search
- C) Vector only
- D) An aggregation

<details><summary>Answer</summary>

**B.** An exact string is needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which model encodes the query?

- A) A newer one
- B) None
- C) The same as for documents
- D) Any with the same dimension

<details><summary>Answer</summary>

**C.** The spaces must match.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Does k-NN return anything for gibberish?

- A) No
- B) An error
- C) Only with BM25
- D) Yes, the nearest neighbours

<details><summary>Answer</summary>

**D.** There are always neighbours.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 The order of weights in `normalization-processor`:

- A) The subquery order
- B) Alphabetical
- C) Text always second
- D) Random

<details><summary>Answer</summary>

**A.** Weights are positional.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What happens to `hybrid` without a normalisation pipeline?

- A) Quality is unaffected
- B) Scores are not brought to one scale
- C) RRF turns on
- D) Vectors are deleted

<details><summary>Answer</summary>

**B.** The pipeline does the fusion.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to choose between RRF and weights?

- A) By cluster speed
- B) By shard count
- C) Measure on judged queries
- D) RRF is always better

<details><summary>Answer</summary>

**C.** It depends on the corpus.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why filter inside the query rather than after?

- A) Otherwise a syntax error
- B) Scores double
- C) It does not matter
- D) Otherwise all neighbours may be filtered out

<details><summary>Answer</summary>

**D.** `k` is chosen before `post_filter`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A 3000-word article, the answer at the end. What does a single vector capture?

- A) The end is not in the vector
- B) Everything counts equally
- C) An indexing error
- D) The vector gets longer

<details><summary>Answer</summary>

**A.** The model truncates input.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A new model version with the same dimension appears. What to do?

- A) Nothing
- B) Recompute all vectors into a new index
- C) Encode only queries with it
- D) Append new vectors to old

<details><summary>Answer</summary>

**B.** The spaces differ.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why can an RRF score not serve as a confidence threshold?

- A) It is negative
- B) It is random
- C) It depends on positions only
- D) It is always 1

<details><summary>Answer</summary>

**C.** The best of bad results is still first.
→ [Expert theory](expert.en.md)

</details>
