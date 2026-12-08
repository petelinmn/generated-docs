---
title: "Elasticsearch and how it differs from OpenSearch: advanced"
lang: en
track: opensearch
kind: module
doc: advanced
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Elasticsearch and how it differs from OpenSearch: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## ES|QL

ES|QL is a language where a query is a pipeline: `FROM` takes the data and every command after `|` transforms the table. It is executed by a separate columnar engine and complements Query DSL.

| Command | What it does |
|---|---|
| `WHERE` | filters rows |
| `EVAL` | adds computed columns |
| `STATS … BY` | aggregates |
| `SORT`, `LIMIT` | sorts and truncates |
| `KEEP`, `DROP`, `RENAME` | selects and renames columns |
| `LOOKUP JOIN` | joins a reference index with `index.mode: lookup` |

```python
from elasticsearch import Elasticsearch, helpers

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-requests,demo-hosts")
es.indices.create(index="demo-hosts", settings={"index.mode": "lookup"}, mappings={
    "properties": {"host": {"type": "keyword"}, "team": {"type": "keyword"}}})
es.indices.create(index="demo-requests", mappings={
    "properties": {"host": {"type": "keyword"}, "ms": {"type": "integer"}}})
helpers.bulk(es, [{"_index": "demo-hosts", "host": "a", "team": "search"}] +
             [{"_index": "demo-requests", "host": h, "ms": ms}
              for h, ms in [("a", 5), ("a", 15), ("b", 70), ("b", 90)]], refresh=True)

result = es.esql.query(query="""
    FROM demo-requests
    | WHERE ms >= ?min_ms
    | STATS requests = COUNT(*), slowest = MAX(ms) BY host
    | LOOKUP JOIN demo-hosts ON host
    | SORT host
    | LIMIT 10
""", params=[{"min_ms": 10}])
for row in result["values"]:
    print(row)
```

```text
[1, 15, 'a', 'search']
[2, 90, 'b', None]
```

Values are passed as parameters (`?min_ms`), not by string concatenation. Host `b` has no entry in the reference index, so `LOOKUP JOIN` kept it with `null`: it is a left join.

Without `LIMIT` the server adds a limit of 1000 rows itself and returns a warning.

## Data streams and lifecycle

A [data stream](../08-index-lifecycle/basics.en.md) is built the same way: a stream of hidden indices, writes only with `op_type=create`, an `@timestamp` field. Retention can be managed in two ways:

| Mechanism | What it does | When |
|---|---|---|
| Data stream lifecycle (DSL) | rollover and retention driven by one `data_retention` setting | only retention is needed |
| ILM | hot, warm, cold, frozen, delete phases with actions in each | storage tiers and fine tuning are needed |

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete_data_stream(name="demo-events")
es.indices.put_index_template(name="demo-events", index_patterns=["demo-events*"],
    data_stream={}, priority=200, template={"lifecycle": {"data_retention": "7d"}})
es.index(index="demo-events", document={"@timestamp": "2026-12-08T10:00:00Z"})

stream = es.indices.get_data_stream(name="demo-events")["data_streams"][0]
print(stream["next_generation_managed_by"])
print(stream["lifecycle"]["data_retention"])
```

```text
Data stream lifecycle
7d
```

Names like `logs-*-*` are special: a built-in template creates a data stream for them in `logsdb` mode (compact log storage), assigns the ILM policy `logs` and enables the failure store, separate indices for documents that could not be ingested.

## Vector search

The field is `dense_vector`, the search is the `knn` option next to `query`. `k` is how many neighbours to return, `num_candidates` how many candidates to consider on each shard: more is more accurate and slower.

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-vectors")
es.indices.create(index="demo-vectors", mappings={"properties": {
    "v": {"type": "dense_vector", "dims": 3}}})
es.index(index="demo-vectors", id="1", document={"v": [1, 0, 0]}, refresh=True)
es.index(index="demo-vectors", id="2", document={"v": [0, 1, 0]}, refresh=True)

hits = es.search(index="demo-vectors", knn={"field": "v", "query_vector": [1, 0.1, 0],
                                            "k": 2, "num_candidates": 10})["hits"]["hits"]
for hit in hits:
    print(hit["_id"], round(hit["_score"], 4), hit["_source"])
field = es.indices.get_field_mapping(index="demo-vectors", fields="v", include_defaults=True)
mapping = field["demo-vectors"]["mappings"]["v"]["mapping"]["v"]
print(mapping["similarity"], mapping["index_options"]["type"])
```

```text
1 0.9975 {}
2 0.5498 {}
cosine int8_hnsw
```

Note two defaults: the similarity is cosine, and the vector itself is not returned in `_source` (request it with `source={"exclude_vectors": False}`). The index type depends on dimensions: `int8_hnsw` for 3, and `bbq_hnsw` (binary quantization) for 384 on the same node.

## Hybrid search and the license

Combining `query` and `knn` works for free: the scores are added up. Rank-based fusion (RRF), the weighted `linear` retriever and the `semantic_text` field with built-in models return a 403 error on the `basic` license.

```python
from elasticsearch import AuthorizationException, Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-docs")
es.index(index="demo-docs", id="1", document={"text": "wireless mouse"}, refresh=True)
try:
    es.search(index="demo-docs", retriever={"rrf": {"retrievers": [
        {"standard": {"query": {"match": {"text": "mouse"}}}},
        {"standard": {"query": {"match": {"text": "wireless"}}}},
    ]}})
except AuthorizationException as error:
    print(error.status_code, error.body["error"]["reason"])
```

```text
403 current license is non-compliant for [Reciprocal Rank Fusion (RRF)]
```

## Security

In a regular installation (without `xpack.security.enabled=false`) a 9.x node enables authentication and TLS: plain HTTP is not accepted, and `http_ca.crt` and keys appear in `config/certs`. The client gets the CA and an API key:

```py
import os

from elasticsearch import Elasticsearch

es = Elasticsearch("https://localhost:9200",
                   ca_certs="http_ca.crt",
                   api_key=os.environ["ELASTIC_API_KEY"])
```

Roles and API keys with index privileges are available on `basic`. Document and field level security is not: creating such a role returns 403. In [OpenSearch](../11-security/overview.en.md) they are part of the free security plugin.

## Best practices

- Keep the client on the same major version as the server.
- Before designing, check on the subscriptions page which features are paid.
- Use data streams for logs and set the retention explicitly.
- Always write `LIMIT` in ES|QL and pass values as parameters.
- Give an application an API key with minimal privileges, not the `elastic` password.

## Common mistakes

- Building hybrid search on RRF and finding a 403 in production.
- Assuming logs in `logs-*-*` delete themselves.
- Adding BM25 and cosine similarity without normalization and expecting equal contributions.
- Carrying ISM policies over to Elasticsearch as they are.

## Comparison with other tracks

| Task | Elasticsearch | OpenSearch |
|---|---|---|
| Piped language | ES\|QL (`/_query`) | PPL (`/_plugins/_ppl`), SQL |
| Lifecycle | ILM, data stream lifecycle | ISM |
| Vector field | `dense_vector` | `knn_vector` + `index.knn: true` |
| Object as a bag of strings | `flattened` | `flat_object` |
| Point in time | `POST /index/_pit` | `POST /index/_search/point_in_time` |

## Related materials

- Next: [expert theory](expert.en.md)
- [Index lifecycle](../08-index-lifecycle/advanced.en.md), [vector search](../09-vector-search/advanced.en.md)

## Sources

- [Elastic: ES\|QL](https://www.elastic.co/docs/reference/query-languages/esql)
- [Elastic: data streams](https://www.elastic.co/docs/manage-data/data-store/data-streams)
- [Elastic: data stream lifecycle](https://www.elastic.co/docs/manage-data/lifecycle/data-stream)
- [Elastic: index lifecycle management](https://www.elastic.co/docs/manage-data/lifecycle/index-lifecycle-management)
- [Elastic: kNN search](https://www.elastic.co/docs/solutions/search/vector/knn)
- [Elastic: dense_vector](https://www.elastic.co/docs/reference/elasticsearch/mapping-reference/dense-vector)
- [Elastic: hybrid search](https://www.elastic.co/docs/solutions/search/hybrid-search)
- [Elastic: semantic_text](https://www.elastic.co/docs/reference/elasticsearch/mapping-reference/semantic-text)
