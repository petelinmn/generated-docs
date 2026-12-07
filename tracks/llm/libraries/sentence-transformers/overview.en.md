---
title: "sentence-transformers"
lang: en
track: llm
kind: library
doc: overview
slug: sentence-transformers
part: 1
levels: [1, 2, 3, 4]
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# sentence-transformers

🌐 [Русский](overview.ru.md) · **English**

> A Python library for embeddings on your own machine: texts become vectors, and similar meanings land close together.

## In short

sentence-transformers loads models from Hugging Face and offers a simple interface: `encode` for vectors, `similarity` and `semantic_search` to find similar items, `CrossEncoder` to rerank. Everything runs locally with no per-request charge. The examples ran on a CPU with the small English model `all-MiniLM-L6-v2` (384 dimensions); another model gives different numbers.

## Key ideas

- A fixed-length vector for text of any length.
- Only vectors of the same model are comparable.
- Text beyond the window is silently dropped.
- An English model works poorly with Russian.
- A similarity score is neither a probability nor truth.

## Minimal example

```python
from sentence_transformers import SentenceTransformer

model = SentenceTransformer("sentence-transformers/all-MiniLM-L6-v2")
vectors = model.encode(["first text", "second text"])
```

## When to use and when not

| Situation | Suitable? |
|---|---|
| Data must not be sent outside | yes |
| Many texts, costly API calls | yes |
| No hardware or operational experience | embeddings over an API |
| Search by exact codes and part numbers | full-text search |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | embeddings and similarity, a first search |
| [2. Advanced theory](advanced.en.md) | batching, long texts, evaluating search, choosing a model |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm sentence-transformers level 5` |
| 6. Tests | not created yet — `/learn llm sentence-transformers level 6` |

## Related materials

- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [Qdrant](../qdrant/overview.en.md)
- [pgvector](../pgvector/overview.en.md)
