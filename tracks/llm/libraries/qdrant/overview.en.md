---
title: "Qdrant"
lang: en
track: llm
kind: library
doc: overview
slug: qdrant
part: 2
levels: [1, 2, 3, 4]
tags: [qdrant, vector-database, semantic-search, embeddings, hnsw]
versions: "qdrant-client 1.20.0 (local mode)"
status: draft
updated: 2026-12-07
---

# Qdrant

🌐 [Русский](overview.ru.md) · **English**

> A vector database: it stores embeddings with arbitrary data and searches for the nearest ones with filters.

## In short

The unit of storage in Qdrant is a point: an id, a vector (or several) and a payload (JSON). Points live in a collection with a fixed dimension and metric. Search is approximate (an HNSW index) and can filter by payload. The examples ran in the client's local `:memory:` mode with toy three-dimensional vectors: it is handy for tests but it is not a server, and performance and indexing differ.

## Key ideas

- The dimension and metric are fixed when the collection is created.
- `upsert` replaces a point entirely.
- A filter is part of the search, not post-processing.
- Create payload indexes for filtered fields.
- Access rights are a mandatory filter added by your application server.

## Minimal example

```python
from qdrant_client import QdrantClient

client = QdrantClient(url="http://localhost:6333")
hits = client.query_points("docs", query=embedding, limit=5).points
```

## When to use and when not

| Situation | Choice |
|---|---|
| Data already in PostgreSQL, moderate volume | pgvector |
| Many vectors, complex filters, separate scaling | Qdrant |
| Thousands of vectors in one process | a numpy array |
| Mainly full-text search needed | OpenSearch |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | collections, points, a first search |
| [2. Advanced theory](advanced.en.md) | filters, updates, hybrid search, tuning and operations |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm qdrant level 5` |
| 6. Tests | not created yet — `/learn llm qdrant level 6` |

## Related materials

- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [pgvector](../../libraries/pgvector/overview.en.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.en.md)
