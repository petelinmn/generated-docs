---
title: "Elasticsearch and how it differs from OpenSearch: basics"
lang: en
track: opensearch
kind: module
doc: basics
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-24
---

# Elasticsearch and how it differs from OpenSearch: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [OpenSearch basics](../01-opensearch-basics/basics.en.md), Python, Docker · **Time:** ~1 h

## What this module is about

Most guides, answers and articles on the internet are written about Elasticsearch and a reader of OpenSearch constantly runs into them. Some of them fit unchanged and some do not. The module explains why two projects appeared, what they have in common and where the client and start-up differ and shows the same operations from [modules 01–04](../01-opensearch-basics/basics.en.md) on Elasticsearch 9.6. By the end of the module the reader can:

- explain the origin and the license differences of the two projects;
- start Elasticsearch and connect with the client `elasticsearch`;
- carry queries and aggregations between the products and notice what differs (client parameters, `body=`);
- check errors inside a `_bulk` reply;
- choose a product for a task.

## The model: two branches of one road

Until version 7.10.2 Elasticsearch and Kibana were one project under the Apache 2.0 license. After the license change AWS continued the 7.10.2 branch as OpenSearch while Elastic develops Elasticsearch itself. An analogy: two books grown from one textbook; the main chapters coincide (index, document, `match`, `bool`, aggregations) but each edition added its own. So the REST interface and the query language mostly coincide while client libraries, subscription features and parts of plugins differ.

```mermaid
flowchart TB
  ES710["Elasticsearch 7.10.2 (Apache 2.0)"] --> ES["Elasticsearch 7.11 and later: SSPL / Elastic License / AGPLv3"]
  ES710 --> OS["OpenSearch (Apache 2.0, fork by AWS)"]
  ES --> ES9["Elasticsearch 9.x"]
  OS --> OS3["OpenSearch 3.x"]
```

## Why there are two projects

In 2021, starting with version 7.11, Elastic moved Elasticsearch and Kibana from Apache 2.0 to a dual SSPL / Elastic License. AWS responded with a fork of 7.10.2: OpenSearch under Apache 2.0. In 2024 Elastic added AGPLv3 as a third option for the source code; the default distribution is still shipped under Elastic License 2.0.

| | Elasticsearch | OpenSearch |
|---|---|---|
| Visualization | Kibana | OpenSearch Dashboards |
| Source license | AGPLv3, SSPL or ELv2, your choice | Apache 2.0 |
| Paid features | yes (subscription tiers) | no |
| Python client | `elasticsearch` | `opensearch-py` |

## Running it and the client

A throwaway node in a separate container. Authentication is off, so the port is bound to `127.0.0.1` only.

```bash
docker run -d --name elasticsearch -p 127.0.0.1:9200:9200 \
  -e discovery.type=single-node -e xpack.security.enabled=false \
  -e "ES_JAVA_OPTS=-Xms512m -Xmx512m" \
  docker.elastic.co/elasticsearch/elasticsearch:9.6.0
pip install "elasticsearch>=9.6,<10"
```

The 9.x client takes request parameters as keyword arguments rather than one `body` dictionary.

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")

info = es.info()
print(info["version"]["number"], "Lucene", info["version"]["lucene_version"])
print(es.license.get()["license"]["type"])
```

```text
9.6.0 Lucene 10.5.2
basic
```

The `basic` license is free and is the default.

## Documents and search

It is all familiar from the [basics](../01-opensearch-basics/basics.en.md): a mapping with `text` and `keyword`, `match`, filters in `bool`, `refresh`.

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

hits = es.search(index="demo-products", query={"bool": {
    "must": {"match": {"name": "wireless mouse"}},
    "filter": {"range": {"price": {"lte": 30}}},
}})["hits"]["hits"]
for hit in hits:
    print(hit["_source"]["name"], round(hit["_score"], 3))
```

```text
wireless mouse 0.94
wired mouse 0.47
```

Aggregations are written as in the [aggregations module](../04-aggregations/basics.en.md):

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

response = es.search(index="demo-products", size=0, aggs={
    "brands": {"terms": {"field": "brand"},
               "aggs": {"avg_price": {"avg": {"field": "price"}}}}})
for bucket in response["aggregations"]["brands"]["buckets"]:
    print(bucket["key"], bucket["doc_count"], bucket["avg_price"]["value"])
```

```text
acme 2 15.0
globex 1 45.0
```

## Bulk loading

The `helpers.bulk` function splits a stream of actions into `_bulk` requests. Per-document errors must be checked: with `raise_on_error=False` they are returned as a list.

```python
from elasticsearch import Elasticsearch, helpers

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-bulk")
es.indices.create(index="demo-bulk", mappings={"properties": {"n": {"type": "integer"}}})
actions = [{"_index": "demo-bulk", "_id": "1", "n": 1},
           {"_index": "demo-bulk", "_id": "2", "n": "not a number"},
           {"_op_type": "create", "_index": "demo-bulk", "_id": "1", "n": 3}]
ok, errors = helpers.bulk(es, actions, raise_on_error=False, refresh=True)
print("ok:", ok)
for item in errors:
    (operation, result), = item.items()
    print(operation, result["status"], result["error"]["type"])
```

```text
ok: 1
index 400 document_parsing_exception
create 409 version_conflict_engine_exception
```

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a fully free Apache 2.0 license is needed | OpenSearch | Elasticsearch: code under AGPLv3, SSPL or ELv2 |
| the AWS cloud service | Amazon OpenSearch Service | a self-run Elasticsearch |
| Elastic subscription features (advanced security, ML) | Elasticsearch with a paid tier | OpenSearch: the equivalents are arranged differently |
| a ready application on the `elasticsearch` client | a compatible Elasticsearch version | `opensearch-py` without a compatibility check |
| a learning example from the internet | check the version and client, run on the needed product | copying without checking |

Comparison with analogues: for search over large text and logs both products give close features; for analytics over billions of rows [ClickHouse](../../../clickhouse/overview.en.md) suits better and for small volumes the full-text search in [PostgreSQL](../../../postgresql/overview.en.md) is enough.

## Try it yourself

1. In the `bool` example replace `lte: 30` with `lte: 15`. Which documents are returned?
2. What changes in the client code if the example is moved from Elasticsearch to `opensearch-py`?
3. Why with `helpers.bulk(..., raise_on_error=False)` does the reply show 1 successful operation of 3?

<details>
<summary>Answers</summary>

1. Only `wired mouse` (price 10): `wireless mouse` costs 20 and is cut off by the filter. A filter does not change the score so the words of the query are counted as before.
2. The package and the class change (`opensearchpy.OpenSearch`) and queries are passed as a dictionary `body=...` instead of named arguments; the REST requests and the query language are the same.
3. The second operation failed parsing (`"not a number"` in an `integer` field, `400`), the third is `create` for an existing `_id` (`409`); the first was executed. The reply must be examined per position.

</details>

## Beginner mistakes

- Taking an OpenSearch example (or an old Elasticsearch one with `body=` and document types) and expecting it to work.
- Leaving `xpack.security.enabled=false` on a node reachable over the network.
- Installing a client one major version newer than the server.
- Not looking at the errors inside the `_bulk` response.

## Summary

- Elasticsearch and OpenSearch grew from one code base 7.10.2: the REST interface, `match`, `bool` and aggregations mostly coincide.
- The license (AGPLv3, SSPL, ELv2 against Apache 2.0), client libraries and paid features differ.
- The `elasticsearch` 9.x client takes parameters as named arguments; the client must match the major version of the server.
- Examples from the internet must be checked by version and client; errors inside `_bulk` are checked per operation.
- The choice of a product is determined by the license, the cloud and the needed features.

**Next:** the basic part of the track is finished. For practice — the [recipes](../../overview.en.md) and the advanced files of the modules; for consolidation — the quiz and exercises.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [OpenSearch search queries](../03-search-queries/basics.en.md)

## Sources

- [Elastic: Install Elasticsearch with Docker](https://www.elastic.co/docs/deploy-manage/deploy/self-managed/install-elasticsearch-docker-basic)
- [Elastic: Python client](https://www.elastic.co/docs/reference/elasticsearch/clients/python)
- [Elastic: licensing FAQ](https://www.elastic.co/pricing/faq/licensing)
