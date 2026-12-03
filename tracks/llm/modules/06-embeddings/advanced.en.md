---
title: "Embeddings: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 06-embeddings
part: 1
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-03
---

# Embeddings: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Indexes

Exhaustive search is exact but slow on millions of vectors. **Approximate nearest neighbors** (ANN; for example the HNSW graph) trades some accuracy for speed. Vector databases and extensions (including in [PostgreSQL](../../../postgresql/overview.en.md)) provide such indexes.

## Hybrid search

Vectors are poor for exact codes and rare names, keywords are poor for paraphrases. The two results are often combined (for example by a weighted sum or rank fusion).

## Chunk size

Small chunks are more precise but lose context; large ones keep context but blur meaning. The size is tuned on your own data.

## Metadata and filters

A source, a date and access rights are added to a vector; search is filtered before or during comparison. Access rights must be checked: otherwise search will show other people's documents.

## Evaluation

You need a set of queries with known correct documents; metrics are the hit rate in the first `k` results and the rank of the first correct one. When changing the model, chunks or index, compare the metric ([module 02](../02-prompt-engineering/advanced.en.md#iteration-and-evaluation)).

## Best practices

- One model for queries and documents.
- Store the model version next to the vectors.
- Filter by access rights.
- Measure search quality separately from answer quality.

## Common mistakes

- ❌ Changing the model without reindexing → ✅ rebuild the index.
- ❌ Not checking rights → ✅ an access filter.
- ❌ Evaluating "by eye" → ✅ a query set.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Efficient and robust approximate nearest neighbor search using HNSW (Malkov, Yashunin)](https://arxiv.org/abs/1603.09320)
- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
