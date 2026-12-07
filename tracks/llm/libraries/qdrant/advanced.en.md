---
title: "Qdrant: advanced"
lang: en
track: llm
kind: library
doc: advanced
slug: qdrant
part: 2
tags: [qdrant, vector-database, semantic-search, embeddings, hnsw]
versions: "qdrant-client 1.20.0 (local mode)"
status: draft
updated: 2026-12-07
---

# Qdrant: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Changing data and more complex search.

## Updating and deleting

```python
from common import client, models

client.upsert("docs", points=[models.PointStruct(id=1, vector=[0.9, 0.1, 0.0], payload={"text": "new text"})])
print(client.retrieve("docs", ids=[1])[0].payload)
client.set_payload("docs", payload={"lang": "de"}, points=[1])
print(client.retrieve("docs", ids=[1])[0].payload)
client.delete("docs", points_selector=models.PointIdsList(points=[1]))
print(client.count("docs").count)
```

```text
{'text': 'new text'}
{'text': 'new text', 'lang': 'de'}
3
```

After an `upsert` with the same id none of the old payload fields remain. To change a part use `set_payload`.

## Walking all points

```python
from common import client

offset, pages = None, []
while True:
    points, offset = client.scroll("docs", limit=3, offset=offset, with_vectors=False)
    pages.append([p.id for p in points])
    if offset is None:
        break
print(pages)
```

```text
[[1, 2, 3], [4]]
```

## Threshold and normalisation

```python
from common import client

print([p.id for p in client.query_points("docs", query=[1.0, 0.0, 0.0], limit=10, score_threshold=0.9).points])
```

```text
[1, 2]
```

With the cosine metric vectors are normalised on write, so they read back differently from what was sent:

```python
from common import client

v = client.retrieve("docs", ids=[2], with_vectors=True)[0].vector
print([round(x, 3) for x in v], round(sum(x * x for x in v), 3))
```

```text
[0.963, 0.241, 0.12] 1.0
```

## Hybrid search

```python
from qdrant_client import QdrantClient, models

client = QdrantClient(":memory:")
client.create_collection("h", vectors_config={"dense": models.VectorParams(size=2, distance=models.Distance.COSINE)},
                         sparse_vectors_config={"words": models.SparseVectorParams()})


def point(i, dense, words):
    return models.PointStruct(id=i, vector={"dense": dense,
                                            "words": models.SparseVector(indices=words, values=[1.0] * len(words))})


client.upsert("h", points=[point(1, [1.0, 0.0], [10]), point(2, [0.7, 0.7], [42]), point(3, [0.0, 1.0], [99])])
result = client.query_points("h", prefetch=[
    models.Prefetch(query=[1.0, 0.0], using="dense", limit=3),
    models.Prefetch(query=models.SparseVector(indices=[42], values=[1.0]), using="words", limit=3),
], query=models.FusionQuery(fusion=models.Fusion.RRF), limit=3)
print([p.id for p in result.points])
```

```text
[2, 1, 3]
```

The dense vector searches by meaning, the sparse one by words; reciprocal rank fusion merges the two lists by rank without comparing incompatible scores. The second document won because it appears in both.

## Related materials

- [Expert theory](expert.en.md)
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
