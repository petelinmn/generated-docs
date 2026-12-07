---
title: "Qdrant: expert"
lang: en
track: llm
kind: library
doc: expert
slug: qdrant
part: 2
tags: [qdrant, vector-database, semantic-search, embeddings, hnsw]
versions: "qdrant-client 1.20.0 (local mode)"
status: draft
updated: 2026-12-07
---

# Qdrant: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Metrics and parameters

| Metric | When |
|---|---|
| `COSINE` | most text embeddings |
| `DOT` | the model was trained for the dot product |
| `EUCLID`, `MANHATTAN` | distances; lower is closer |

| HNSW parameter | Effect |
|---|---|
| `m` | links per node: accuracy and memory |
| `ef_construct` | index build quality |
| `hnsw_ef` (per query) | accuracy against speed |
| `exact=True` | exact scan to check index quality |

## Operations

- **Payload indexes** (`create_payload_index`) for filtered fields, preferably before loading data.
- **Quantisation** (scalar, binary, product) saves memory; originals can stay on disk.
- **Shards and replicas** are set per collection.
- **Snapshots** are backups.
- **API key and TLS**: by default the server is open without authentication.
- **Multitenancy**: one collection with a tenant field usually beats thousands of collections.

> ⚠️ Check: the operational features are described from the documentation and were not run.

## Gotchas

```python
from common import client

try:
    client.query_points("docs", query=[1.0, 0.0], limit=1)
except Exception as e:
    print(type(e).__name__)
```

```text
ValueError
```

- A wrong dimension is an error; a different model of the same dimension silently gives meaningless search.
- An id is an unsigned integer or a UUID, not an arbitrary string.
- Changing the embedding model needs a new collection; switch via an alias.
- Local mode does not replace a server in load tests.
- Approximate search may miss a result — the price of speed.

## Interview questions

<details><summary>1. What is a point made of?</summary>

An id, a vector, a payload.

→ [basics](basics.en.md#a-collection-and-points)

</details>

<details><summary>2. For cosine, is a higher score closer or farther?</summary>

Closer.

→ [basics](basics.en.md#search)

</details>

<details><summary>3. Why is filtering inside search better than after it?</summary>

It does not lose results to the top cut.

→ [basics](basics.en.md#filters)

</details>

<details><summary>4. What does `upsert` do to an existing id?</summary>

Replaces the point entirely.

→ [advanced](advanced.en.md#updating-and-deleting)

</details>

<details><summary>5. Why does a vector read back changed?</summary>

It is normalised for cosine.

→ [advanced](advanced.en.md#threshold-and-normalisation)

</details>

<details><summary>6. What does RRF merge?</summary>

Result lists by rank.

→ [advanced](advanced.en.md#hybrid-search)

</details>

<details><summary>7. How to check approximate search quality?</summary>

Compare with `exact=True`.

→ [expert](expert.en.md#metrics-and-parameters)

</details>

<details><summary>8. Why a payload index?</summary>

Fast filters.

→ [expert](expert.en.md#operations)

</details>

<details><summary>9. Is the server secured by default?</summary>

No.

→ [expert](expert.en.md#operations)

</details>

<details><summary>10. How to move to a new model without downtime?</summary>

Build a new collection and switch an alias.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [pgvector](../../libraries/pgvector/overview.en.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.en.md)

## Sources

- [Collections](https://qdrant.tech/documentation/concepts/collections/)
- [Points](https://qdrant.tech/documentation/concepts/points/)
- [Filtering](https://qdrant.tech/documentation/concepts/filtering/)
- [Hybrid queries](https://qdrant.tech/documentation/concepts/hybrid-queries/)
- [Indexing](https://qdrant.tech/documentation/concepts/indexing/)
- [Python client](https://github.com/qdrant/qdrant-client)
