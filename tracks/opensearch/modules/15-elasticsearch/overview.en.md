---
title: "Elasticsearch and how it differs from OpenSearch"
lang: en
track: opensearch
kind: module
doc: overview
slug: 15-elasticsearch
part: 3
levels: [1, 2, 3, 4]
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Elasticsearch and how it differs from OpenSearch

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Elasticsearch is a Lucene-based search and analytics engine; OpenSearch was forked from its version 7.10.2. The data model, Query DSL and aggregations are largely shared, so what you learned in the previous modules carries over. Since the split (2021), though, the projects have evolved separately: clients, lifecycle APIs, vector search, the query language, security and licensing differ. The module shows what matches, what does not and what needs a paid Elasticsearch subscription. All examples and differences were checked on Elasticsearch 9.6.0 and OpenSearch 3.10.1.

## Key ideas

- Documents, indices, mappings, analyzers, `bool` queries and aggregations work the same way.
- Clients are not interchangeable: the Elasticsearch client refuses to talk to OpenSearch.
- ES|QL is the piped query language of Elasticsearch; OpenSearch has its own PPL and SQL.
- Vectors: `dense_vector` and the `knn` search option instead of `knn_vector` and the `knn` query.
- Lifecycle: ILM and data stream lifecycle instead of ISM.
- Some features (RRF, `semantic_text`, document and field level security) are unavailable on the basic license.

## Minimal example

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-products")
es.indices.create(index="demo-products", mappings={"properties": {
    "name": {"type": "text"}, "brand": {"type": "keyword"}, "price": {"type": "integer"}}})
for i, (name, brand, price) in enumerate([("wireless mouse", "acme", 20),
                                          ("wired mouse", "acme", 10),
                                          ("wireless keyboard", "globex", 45)], 1):
    es.index(index="demo-products", id=str(i), refresh=True,
             document={"name": name, "brand": brand, "price": price})

result = es.esql.query(query="""
    FROM demo-products
    | STATS products = COUNT(*), avg_price = AVG(price) BY brand
    | SORT brand
    | LIMIT 10
""")
print([column["name"] for column in result["columns"]])
for row in result["values"]:
    print(row)
```

```text
['products', 'avg_price', 'brand']
[2, 15.0, 'acme']
[1, 45.0, 'globex']
```

## When to use and when not

- ✅ Elasticsearch — when you need ES|QL, Kibana and Elastic solutions, or the managed Elastic Cloud.
- ✅ OpenSearch — when the Apache 2.0 license and free security and hybrid search features matter.
- ❌ Do not move code and settings between them blindly: some requests fail, others return a different result.
- ❌ Use neither as the only transactional store.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | running it, the client, first requests, what is shared |
| [2. Advanced](advanced.en.md) | ES\|QL, data streams, lifecycle, vectors, security |
| [3. Expert](expert.en.md) | reference of differences, internals, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn opensearch 15-elasticsearch level 5` |
| 6. Tests | not generated yet — `/learn opensearch 15-elasticsearch level 6` |

## Related materials

- Prerequisites: [OpenSearch basics](../01-opensearch-basics/overview.en.md), [search queries](../03-search-queries/overview.en.md)
- Next: [the track roadmap](../../overview.en.md)
- [Aggregations](../04-aggregations/overview.en.md), [vector search](../09-vector-search/overview.en.md), [index lifecycle](../08-index-lifecycle/overview.en.md)
- [ClickHouse track overview](../../../clickhouse/overview.en.md) — columnar analytics for the same logs
