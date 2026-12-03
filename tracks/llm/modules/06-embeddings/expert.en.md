---
title: "Embeddings: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 06-embeddings
part: 1
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-03
---

# Embeddings: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Dimensions, limits and prices depend on the model.

## Reference

| Closeness measure | Property |
|---|---|
| Cosine | direction, length does not matter |
| Dot product | equals cosine for normalized vectors |
| Euclidean distance | depends on length; for normalized vectors it is equivalent to cosine in ordering |

| Decision | Choice |
|---|---|
| Index | exhaustive (exact) or ANN (fast, approximate) |
| Chunks | size, overlap, boundaries by text structure |
| Search | vector, keyword, hybrid |
| Metadata | source, date, rights |

## Internals

- An embedding model is trained so that texts close in meaning give close vectors; the space is specific to the model.
- ANN indexes build a structure (for example a graph) to search without a full scan.
- For normalized vectors the ordering by cosine and by Euclidean distance coincides.

## Gotchas

### 1. Vector scale does not affect cosine

Verified: `[1, 2, 3]` and `[2, 4, 6]` give 1.0.

### 2. Close does not mean correct

The nearest document may not answer the question; in the example the similarities 0.998 and 0.997 differ little, which is typical for close topics.

### 3. Chunk overlap

Verified: with size 4 and overlap 1 each next chunk starts with the last word of the previous one; too large an overlap inflates the index.

### 4. Changing the model

Old vectors cannot be compared with new ones.

## Trade-offs and alternatives

- **Vector search or keywords:** meaning against precision of terms; often combined.
- **Exact scan or ANN:** accuracy against speed.
- **Large chunks or small:** context against precision.

## Interview questions

<details><summary>1. What is an embedding?</summary>

A fixed-length vector that encodes the meaning of a text.

→ [Basics](basics.en.md#what-an-embedding-is)

</details>

<details><summary>2. Why cosine and not distance?</summary>

It compares direction and does not depend on the vector length; in the example `[1,2,3]` and its double gave 1.0.

→ [Basics](basics.en.md#cosine-similarity)

</details>

<details><summary>3. Can embeddings of different models be mixed?</summary>

No, the spaces are incompatible.

→ [Advanced theory](advanced.en.md#best-practices)

</details>

<details><summary>4. Why overlap chunks?</summary>

So a thought at the border is not lost.

→ [Basics](basics.en.md#chunks)

</details>

<details><summary>5. What is ANN?</summary>

Approximate nearest neighbor search: faster than exhaustive search at the cost of some accuracy.

→ [Advanced theory](advanced.en.md#indexes)

</details>

<details><summary>6. When is hybrid search needed?</summary>

When both exact terms and meaning matter.

→ [Advanced theory](advanced.en.md#hybrid-search)

</details>

<details><summary>7. How do you evaluate search?</summary>

With a query set with known correct documents: top-k hit rate and rank.

→ [Advanced theory](advanced.en.md#evaluation)

</details>

<details><summary>8. What happens when the model changes?</summary>

Reindexing is needed: old vectors are incompatible.

→ [Advanced theory](advanced.en.md#common-mistakes)

</details>

<details><summary>9. Gotcha: search returned a document — is it correct?</summary>

No: it is the nearest candidate, not a guarantee.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. Why filter by access rights?</summary>

Otherwise search will expose other people's documents.

→ [Advanced theory](advanced.en.md#metadata-and-filters)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In the Claude track: [Documents and citations](../../../claude/modules/06-documents-and-citations/overview.en.md)

## Sources

- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
- [Cosine similarity — Wikipedia](https://en.wikipedia.org/wiki/Cosine_similarity)
