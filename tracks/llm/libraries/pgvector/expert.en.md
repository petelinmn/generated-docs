---
title: "pgvector: expert"
lang: en
track: llm
kind: library
doc: expert
slug: pgvector
part: 2
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# pgvector: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Types and indexes

| Type | For | HNSW index limit |
|---|---|---|
| `vector` | float32 | 2000 dimensions |
| `halfvec` | float16, half the size | 4000 |
| `bit` | binary vectors | 64,000 |
| `sparsevec` | sparse | 1000 non-zero |

| | HNSW | IVFFlat |
|---|---|---|
| Build | slower, more memory | faster |
| Empty table | fine | build after loading data |
| Parameters | `m`, `ef_construction`, `hnsw.ef_search` | `lists`, `ivfflat.probes` |
| Speed/accuracy | usually better | depends on `probes` |

> ⚠️ Check: the dimension limits come from the pgvector README; IVFFlat, `halfvec` and `sparsevec` were not run here.

## Operations

```python
import big
from common import q

print(q("SELECT pg_size_pretty(pg_table_size('items')), pg_size_pretty(pg_relation_size('items_embedding_idx'))")[0])
print(q("SELECT extversion FROM pg_extension WHERE extname = 'vector'")[0][0])
print(q("SHOW maintenance_work_mem")[0][0], q("SHOW hnsw.ef_search")[0][0])
```

```text
('3488 kB', '8504 kB')
0.8.7
64MB 40
```

- An HNSW index is as large as the table or larger (here more than twice) and should fit in memory.
- Raise `maintenance_work_mem` before building; use `CREATE INDEX CONCURRENTLY` on a live table.
- Load in bulk with `COPY` and index afterwards.
- Updates and deletes leave dead tuples — watch VACUUM.
- Store the model name and version next to the vector.

## Gotchas

- The index is used only with an ascending `ORDER BY operator LIMIT`: `ORDER BY 1 - (a <=> b) DESC` does not use it.
- A `vector_l2_ops` index does not speed up a `<=>` query.
- `<#>` returns a negative value.
- On a small table the planner picks a sequential scan — that is fine.
- A `vector` column without a dimension cannot be indexed directly.

## Interview questions

<details><summary>1. What does `ORDER BY embedding <=> q LIMIT 5` do?</summary>

Returns the 5 nearest by cosine distance.

→ [basics](basics.en.md#nearest-neighbour-search)

</details>

<details><summary>2. What does `<#>` return?</summary>

The negated inner product.

→ [basics](basics.en.md#distance-operators)

</details>

<details><summary>3. What does `hnsw.ef_search` control?</summary>

The number of candidates: accuracy against speed.

→ [advanced](advanced.en.md#hnsw-and-accuracy)

</details>

<details><summary>4. Why did a filter return few rows?</summary>

It applies to the index's limited candidate set.

→ [advanced](advanced.en.md#filtering-with-an-approximate-index)

</details>

<details><summary>5. How to combine vector and full-text search?</summary>

For example with RRF over ranks.

→ [advanced](advanced.en.md#hybrid-search-in-sql)

</details>

<details><summary>6. Why use `halfvec`?</summary>

Half the memory and a higher dimension limit.

→ [expert](expert.en.md#types-and-indexes)

</details>

<details><summary>7. When to build IVFFlat?</summary>

After loading data.

→ [expert](expert.en.md#types-and-indexes)

</details>

<details><summary>8. How to build an index without blocking writes?</summary>

`CREATE INDEX CONCURRENTLY`.

→ [expert](expert.en.md#operations)

</details>

<details><summary>9. Why is `ORDER BY 1 - distance DESC` bad?</summary>

The index is not used.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why no index scan on a small table?</summary>

A sequential scan is cheaper.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [Qdrant](../../libraries/qdrant/overview.en.md)
- [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)

## Sources

- [pgvector README](https://github.com/pgvector/pgvector)
- [pgvector-python](https://github.com/pgvector/pgvector-python)
- [PostgreSQL full-text search](https://www.postgresql.org/docs/17/textsearch.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
