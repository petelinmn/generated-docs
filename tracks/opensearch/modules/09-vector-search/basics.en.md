---
title: "Vector search: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 09-vector-search
part: 2
tags: [vector-search, knn, embeddings, hybrid-search, hnsw]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Vector search: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 06](../06-relevance-tuning/basics.en.md) synonyms had to be connected so that the query `laptop` would find "notebook computer": search by words does not know meaning. Vector search solves this differently: a model turns text into a set of numbers so that texts close in meaning lie close together. By the end of the module the reader can:

- explain what an embedding, a vector and nearest neighbours (k-NN) are;
- create an index with a `knn_vector` field and find the nearest documents;
- tell `k` from `size` and read the closeness score;
- restrict a search with a filter;
- name the causes of typical mistakes: dimension, `index.knn`, a changed model.

## The model: a map of meanings

An **embedding** is an array of numbers that a model builds from a text or a picture. A **vector** in this array is a point in a multidimensional space; **objects close in meaning lie close together** and the distance between points shows dissimilarity. An analogy: a city map where cafes stand next to cafes and warehouses next to warehouses; by the point "something to snack on" the nearest places are found even if the words in their names are different. **k-NN (k nearest neighbours)** is a search for the `k` nearest points. So as not to compare a query with all vectors an **HNSW** graph is built: the search is fast but approximate.

```mermaid
flowchart LR
  TXT["text: wireless mouse"] -->|embedding model| V["[0.9, 0.1, 0.0]"]
  Q["query vector [0.85, 0.15, 0.0]"] --> KNN[k-NN over HNSW graph]
  V --> IDX[(knn_vector field)]
  IDX --> KNN
  KNN --> R["nearest documents, score = 1 / (1 + distance²)"]
```

## The idea

Full-text search looks for matching words. Vector search looks for close meaning: a model turns text or an image into an array of numbers (an embedding) and similar things end up near each other. OpenSearch stores the vectors and finds the nearest ones (k-NN).

Here the three-number vectors are made up by hand, so results are predictable and no model is needed. Real embeddings have hundreds or thousands of dimensions and come from a trained model.

## The index

You need the `index.knn` setting and a `knn_vector` field with an exact dimension.

```python
from opensearchpy import OpenSearch
from opensearchpy.exceptions import RequestError

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])

docs = [  # id, title, category, price, toy vector: [peripherals-ness, furniture-ness, food-ness]
    ("1", "wireless mouse", "peripherals", 20, [0.9, 0.1, 0.0]),
    ("2", "wired keyboard", "peripherals", 35, [0.7, 0.3, 0.0]),
    ("3", "office chair", "furniture", 120, [0.0, 0.9, 0.1]),
    ("4", "standing desk", "furniture", 300, [0.1, 0.8, 0.2]),
    ("5", "coffee beans", "food", 15, [0.0, 0.1, 0.9]),
    ("6", "mouse pad", "peripherals", 8, [0.8, 0.2, 0.1]),
]

def make(name, method=None):
    field = {"type": "knn_vector", "dimension": 3}
    if method:
        field["method"] = method
    client.indices.create(index=name, body={
        "settings": {"index.knn": True, "number_of_shards": 1, "number_of_replicas": 0},
        "mappings": {"properties": {"title": {"type": "text"}, "category": {"type": "keyword"},
                                    "price": {"type": "integer"}, "v": field}}})
    for i, title, category, price, v in docs:
        client.index(index=name, id=i, body={"title": title, "category": category, "price": price, "v": v})
    client.indices.refresh(index=name)

make("items")

def search(body, index="items", **params):
    r = client.search(index=index, body=body, params=params)
    return [(h["_id"], round(h["_score"], 4)) for h in r["hits"]["hits"]]

Q = [0.85, 0.15, 0.0]          # "something for the computer"

def knn(vector=Q, **kw):
    return {"query": {"knn": {"v": {"vector": vector, **kw}}}}
```

## Finding the nearest

```python
search(knn(k=3))                     # [('1', 0.995), ('6', 0.9852), ('2', 0.9569)]
search({"size": 2, **knn(k=5)})      # [('1', 0.995), ('6', 0.9852)]
```

`k` is how many neighbours to find, `size` how many to return. With the default metric (`l2`) the score is `1 / (1 + distance²)`: closer means higher, 1 at most.

## The dimension is strict

```python
try:
    search(knn([1, 0], k=2))
except RequestError as e:
    print(e.error)                   # search_phase_execution_exception: Dimension should be: 3
```

Both documents and queries must carry exactly as many numbers as the mapping says. Query and document vectors must come from **the same model**.

## Approximate search

Comparing a query with every vector is expensive, so by default an HNSW graph is built: search is fast but approximate and may occasionally miss a true neighbour.

## A scenario: six products with three-number vectors

The vectors are made up by hand: three numbers show "similarity to peripherals, furniture, food". Then the result is predictable and no model is needed; real embeddings have hundreds and thousands of dimensions. The script creates an index with `index.knn: true` and a `knn_vector` field of dimension 3, finds the nearest to the query `[0.85, 0.15, 0.0]` ("something for the computer"), restricts the search with a filter and shows two typical mistakes. The results were obtained on OpenSearch 3.10.1:

`knn.sh`:

```bash
#!/usr/bin/env bash
# k-NN search with hand-made three-dimensional vectors.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'; N='Content-Type: application/x-ndjson'
for i in items plain; do curl -s -X DELETE "$OSURL/$i" >/dev/null; done
curl -s -X PUT "$OSURL/items" -H "$J" -o /dev/null -d '{"settings":{"index.knn":true,"number_of_shards":1,"number_of_replicas":0},
 "mappings":{"properties":{"title":{"type":"text"},"category":{"type":"keyword"},"price":{"type":"integer"},
 "v":{"type":"knn_vector","dimension":3}}}}'
# toy vector = [peripherals-ness, furniture-ness, food-ness]
curl -s -X POST "$OSURL/_bulk?refresh=true" -H "$N" -o /dev/null --data-binary '{"index":{"_index":"items","_id":"1"}}
{"title":"wireless mouse","category":"peripherals","price":20,"v":[0.9,0.1,0.0]}
{"index":{"_index":"items","_id":"2"}}
{"title":"wired keyboard","category":"peripherals","price":35,"v":[0.7,0.3,0.0]}
{"index":{"_index":"items","_id":"3"}}
{"title":"office chair","category":"furniture","price":120,"v":[0.0,0.9,0.1]}
{"index":{"_index":"items","_id":"4"}}
{"title":"standing desk","category":"furniture","price":300,"v":[0.1,0.8,0.2]}
{"index":{"_index":"items","_id":"5"}}
{"title":"coffee beans","category":"food","price":15,"v":[0.0,0.1,0.9]}
{"index":{"_index":"items","_id":"6"}}
{"title":"mouse pad","category":"peripherals","price":8,"v":[0.8,0.2,0.1]}
'
search() {   # title, body: id=score pairs
  printf '%-28s' "$1"
  curl -s "$OSURL/items/_search?filter_path=hits.hits._id,hits.hits._score,error.reason" -H "$J" -d "$2" |
    grep -oE '"(_id|_score|reason)":("[^"]*"|[0-9.]+)' | tr -d '"' | sed -E 's/_id:/ /; s/_score:/=/' | tr -d '\n' | head -c 150
  echo
}
echo '--- query vector [0.85, 0.15, 0.0]: "something for the computer"'
search "k=3"                    '{"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3}}}}'
search "k=5, size=2"            '{"size":2,"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":5}}}}'
search "k=3 + filter price<=20" '{"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3,"filter":{"range":{"price":{"lte":20}}}}}}}'
search "furniture only"         '{"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":2,"filter":{"term":{"category":"furniture"}}}}}}'
echo "--- the dimension is strict"
curl -s "$OSURL/items/_search" -H "$J" -d '{"query":{"knn":{"v":{"vector":[1,0],"k":2}}}}' | grep -o 'Query vector has invalid dimension[^"]*' | head -1
echo "--- an index without index.knn"
curl -s -X PUT "$OSURL/plain" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"v":{"type":"knn_vector","dimension":3}}}}'
curl -s -X PUT "$OSURL/plain/_doc/1?refresh=true" -H "$J" -o /dev/null -d '{"v":[1,0,0]}'
curl -s "$OSURL/plain/_search" -H "$J" -d '{"query":{"knn":{"v":{"vector":[1,0,0],"k":1}}}}' | grep -o "Field 'v' is not built for ANN search" | head -1
for i in items plain; do curl -s -X DELETE "$OSURL/$i" >/dev/null; done
```

```text
--- query vector [0.85, 0.15, 0.0]: "something for the computer"
k=3                          1=0.99502486 6=0.9852217 2=0.95693785
k=5, size=2                  1=0.99502486 6=0.9852217
k=3 + filter price<=20       1=0.99502486 6=0.9852217 5=0.39447734
furniture only               4=0.49382713 3=0.43572983
--- the dimension is strict
Query vector has invalid dimension: 2. Dimension should be: 3
--- an index without index.knn
Field 'v' is not built for ANN search
```

### Walkthrough

- With `k = 3` the nearest to the query are "wireless mouse" (1, score 0.995), "mouse pad" (6) and "wired keyboard" (2): all from the category `peripherals` although the word "computer" is not in them. The score for the default metric is `1 / (1 + distance²)`: the closer the higher, the maximum is 1.
- `k` is how many neighbours to look for and `size` is how many to return: with `k = 5` and `size = 2` the two best remained.
- The filter `price <= 20` inside `knn` restricts candidates before the search: instead of "wired keyboard" (35) "coffee beans" (15) got into the result with a low score 0.394. A filter does not guarantee sense: if few documents fit, far neighbours come.
- The filter `furniture` returned documents 4 and 3 with scores 0.49 and 0.44: they are far from the query but the closest among furniture.
- Mistakes: a query vector of 2 numbers is rejected (`Dimension should be: 3`) and an index without `index.knn` does not accept the query (`not built for ANN search`).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| search by meaning, rephrased queries | k-NN over embeddings | `match` alone: does not know synonyms without a list |
| exact terms, article numbers, codes | `match` / `term` | k-NN: may miss on a code |
| the best of two worlds | hybrid search (text + vectors, see [advanced theory](advanced.en.md)) | one way |
| recommendations "similar products" | k-NN over product vectors | manual rules by category |
| a small collection, accuracy matters more than speed | exact brute force (script score) | an approximate graph |

Comparison with analogues: vectors can also be stored by [PostgreSQL](../../../postgresql/overview.en.md) (the pgvector extension) and by specialized vector databases; OpenSearch wins when full-text search, filters and aggregations are needed together. Obtaining embeddings and building search over documents (RAG) is described in the [LLM track](../../../llm/modules/07-rag/overview.en.md).

## Try it yourself

1. Search by the vector `[0.0, 0.1, 0.9]` with `k = 1`. What is returned and what is the score?
2. Change the dimension in the query to 4. What error?
3. Why must all documents be reindexed when the embedding model changes?

<details>
<summary>Answers</summary>

1. Document 5 "coffee beans": its vector coincides with the query, the distance is 0 and the score `1 / (1 + 0) = 1.0`.
2. `Query vector has invalid dimension: 4. Dimension should be: 3`: the dimension in the query must match the mapping (as in the walkthrough for 2 numbers).
3. Each model builds its own space: vectors of different models are incomparable so both documents and queries must come from one model.

</details>

## Common beginner mistakes

- Forgetting `index.knn: true`: a `knn` query is rejected (`not built for ANN search`).
- Switching the model without reindexing the documents.
- Reading the score as a probability or comparing it across metrics.

## Summary

- An embedding is a vector of numbers, text close in meaning has a close vector; k-NN finds the `k` nearest.
- `index.knn: true` and a `knn_vector` field with an exact dimension are needed; a query must have the same dimension.
- `k` is the number of sought neighbours and `size` is the number of returned documents; the score for `l2` is `1 / (1 + distance²)`.
- A filter inside `knn` narrows candidates but far neighbours are still returned if there are no near ones.
- Documents and queries must come from one embedding model; the HNSW search is approximate.

**Next:** indexes and queries work but slow queries and an overloaded cluster must be diagnosed. How — in [module 10](../10-performance/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [06 · Relevance](../06-relevance-tuning/basics.en.md)

## Sources

- [Vector search](https://docs.opensearch.org/latest/vector-search/)
- [k-NN vector field type](https://docs.opensearch.org/latest/mappings/supported-field-types/knn-vector/)
