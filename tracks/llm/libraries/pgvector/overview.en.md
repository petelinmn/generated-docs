---
title: "pgvector"
lang: en
track: llm
kind: library
doc: overview
slug: pgvector
part: 2
levels: [1, 2, 3, 4]
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# pgvector

🌐 [Русский](overview.ru.md) · **English**

> A PostgreSQL extension for vector search: embeddings live next to the rest of your data and are searched with plain SQL.

## In short

pgvector adds the `vector` type, distance operators and HNSW and IVFFlat indexes. You get PostgreSQL's transactions, joins, permissions and backups with no extra system. Without an index search is exact and linear, with one it is fast and approximate. The examples ran in a `pgvector/pgvector:pg17` container.

## Key ideas

- `ORDER BY distance LIMIT k` is nearest-neighbour search.
- Operators return a distance: lower is closer.
- The index operator class must match the query operator.
- A filter with an approximate index may return fewer rows.
- The dimension is fixed by the column type.

## Minimal example

```sql
CREATE EXTENSION vector;
CREATE TABLE docs (id bigserial PRIMARY KEY, body text, embedding vector(384));
SELECT id, body FROM docs ORDER BY embedding <=> $1 LIMIT 5;
```

## When to use and when not

| Situation | Choice |
|---|---|
| PostgreSQL already, up to millions of vectors | pgvector |
| Transactions together with the data are needed | pgvector |
| Very large volume with separate scaling | a vector database |
| A few thousand vectors | pgvector without an index, or numpy |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the extension, the vector type, nearest-neighbour search |
| [2. Advanced theory](advanced.en.md) | HNSW and IVFFlat indexes, filters, hybrid search, operations |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm pgvector level 5` |
| 6. Tests | not created yet — `/learn llm pgvector level 6` |

## Related materials

- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [Qdrant](../../libraries/qdrant/overview.en.md)
- [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)
