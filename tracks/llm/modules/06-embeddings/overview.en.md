---
title: "Embeddings and vector search"
lang: en
track: llm
kind: module
doc: overview
slug: 06-embeddings
part: 1
levels: [1, 2, 3, 4]
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-07
---

# Embeddings and vector search

🌐 [Русский](overview.ru.md) · **English**

> An embedding turns text into a vector so that texts close in meaning end up close together; semantic search is a search for nearest vectors.

## In short

An **embedding** is a vector of numbers that a special model builds for a text. Texts similar in meaning give close vectors; closeness is measured, for example, by **cosine similarity**. Semantic search: turn the query into a vector and find the nearest document vectors. Long texts are cut into **chunks** beforehand.

## Key ideas

- **A vector is a fingerprint of meaning**, not of words.
- **Cosine similarity** compares direction, not length.
- **The query and the documents** are encoded by the same model.
- **Chunks** with overlap preserve context at the borders.
- **Embeddings of different models are incompatible.**
- **A vector index** speeds up search at large volumes (approximately).
- **Search returns candidates**, not an answer: a model or a person reads them next.

## Minimal example

```python
import math

DOCS = {
    "cats": [0.9, 0.1, 0.0],
    "kittens": [0.85, 0.2, 0.05],
    "cars": [0.1, 0.9, 0.2],
    "engines": [0.05, 0.8, 0.4],
}

def cosine(a, b):
    dot = sum(x * y for x, y in zip(a, b))
    return dot / (math.hypot(*a) * math.hypot(*b))

def search(query_vec, k=2):
    ranked = sorted(DOCS, key=lambda d: -cosine(query_vec, DOCS[d]))
    return [(d, round(cosine(query_vec, DOCS[d]), 3)) for d in ranked[:k]]

print(search([0.88, 0.15, 0.02]))
print(search([0.1, 0.85, 0.3]))
print("scaled vector same score:", round(cosine([1, 2, 3], [2, 4, 6]), 3))
```

```text
[('cats', 0.998), ('kittens', 0.997)]
[('cars', 0.993), ('engines', 0.991)]
scaled vector same score: 1.0
```

The vectors here are made up and three-dimensional: real ones have hundreds or thousands of dimensions. A query about cats found `cats` and `kittens`, about cars — `cars` and `engines`. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Search by meaning, synonyms, paraphrases | embeddings |
| Exact identifiers, codes, names | keyword search |
| Few documents | everything can go into the context ([module 01](../01-how-llms-work/overview.en.md)) |

- ❌ Do not mix vectors of different models in one index.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a vector, similarity, search |
| [2. Advanced theory](advanced.en.md) | chunks, indexes, hybrid search, evaluation |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 06-embeddings level 5` |
| 6. Tests | not created yet — `/learn llm 06-embeddings level 6` |

## Related materials

- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md), [05 · Tool use](../05-tool-use/overview.en.md)
- In the Claude track: [Documents and citations](../../../claude/modules/06-documents-and-citations/overview.en.md)
- [Ollama](../../libraries/ollama/overview.en.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.en.md)
- [Qdrant](../../libraries/qdrant/overview.en.md)
- [pgvector](../../libraries/pgvector/overview.en.md)
- [Recipe: RAG over documentation](../../recipes/rag-over-docs/overview.en.md)
- [05 · Embeddings and vector search (.NET AI)](../../../dotnet-ai/modules/05-embeddings-and-vector-search/overview.en.md)
