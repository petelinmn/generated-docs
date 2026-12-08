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
updated: 2026-12-08
---

# Elasticsearch and how it differs from OpenSearch: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [OpenSearch basics](../01-opensearch-basics/basics.en.md), Python, Docker · **Time:** ~1 h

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

## Beginner mistakes

- Taking an OpenSearch example (or an old Elasticsearch one with `body=` and document types) and expecting it to work.
- Leaving `xpack.security.enabled=false` on a node reachable over the network.
- Installing a client one major version newer than the server.
- Not looking at the errors inside the `_bulk` response.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [OpenSearch search queries](../03-search-queries/basics.en.md)

## Sources

- [Elastic: Install Elasticsearch with Docker](https://www.elastic.co/docs/deploy-manage/deploy/self-managed/install-elasticsearch-docker-basic)
- [Elastic: Python client](https://www.elastic.co/docs/reference/elasticsearch/clients/python)
- [Elastic: licensing FAQ](https://www.elastic.co/pricing/faq/licensing)
