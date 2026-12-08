---
title: "Elasticsearch and how it differs from OpenSearch: expert"
lang: en
track: opensearch
kind: module
doc: expert
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Elasticsearch and how it differs from OpenSearch: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Both engines are a distributed layer over Lucene: [shards](../07-cluster-and-shards/expert.en.md), replicas, the translog, refresh and segment merging are inherited from the common code. Differences accumulate in the layers above and in which Lucene versions and defaults are used.

ES|QL is not rewritten into Query DSL: it has its own planner and compute engine that processes data in columnar blocks, pushing filters and sorting down to Lucene where possible. That is why the response has `columns` and `values` rather than `hits`.

The Elasticsearch 9 client sends the compatibility header `application/vnd.elasticsearch+json; compatible-with=9` and checks that a real Elasticsearch is answering. OpenSearch rejects that `Content-Type` with status 406.

The `logsdb` mode sorts the index by host and time and applies specialized codecs. On the `basic` license the `_source` of such an index stayed in `STORED` mode rather than synthetic in our check.

## Reference

### What matches

Documents and CRUD, `_bulk`, `_seq_no` and `_primary_term`, the `text`, `keyword`, numeric, `date`, `nested` and `match_only_text` types, analyzers, Query DSL, aggregations, aliases, composable index templates, `_reindex`, ingest pipelines, snapshots in repositories, the `from + size` limit of 10,000.

### What differs

| Area | Elasticsearch 9.6 | OpenSearch 3.10 |
|---|---|---|
| Client | `elasticsearch`, keyword arguments | `opensearch-py`, parameters in `body` |
| Query languages | Query DSL, ES\|QL, SQL | Query DSL, PPL, SQL |
| Result fusion | `retriever` (`rrf`, `linear`) | search pipelines |
| kNN | the `knn` search option | the `{"query": {"knn": …}}` query |
| Default similarity | cosine | L2 |
| Vector in `_source` | excluded | returned |
| Lifecycle | ILM, DSL (`/_ilm`, `/_lifecycle`) | ISM (`/_plugins/_ism`) |
| Semantic field | `semantic_text` | `semantic` and neural search |
| `logs-*-*` | built-in data stream | ordinary index |
| Security | partly free, partly by subscription | Apache 2.0 plugin |
| Licenses | `GET /_license` | no such concept |

### Checked on the basic license

| Feature | Result |
|---|---|
| Full-text search, aggregations, ES\|QL, `LOOKUP JOIN` | works |
| `knn`, `knn` together with `query` | works |
| ILM, data stream lifecycle, failure store | works |
| TLS, roles, API keys | works |
| `retriever` with `rrf` or `linear` | 403 |
| Indexing into `semantic_text` | 403 (inference) |
| Role with document or field level security | 403 |

### Moving between engines

| Method | When |
|---|---|
| Reindexing from the source of truth | always preferred |
| Reading the old cluster and `_bulk` into the new one | there is no source; writes must stop or changes be caught up |
| `_reindex` from a remote cluster | a direct connection is allowed by a setting |
| Snapshot restore | only for officially supported version pairs |

Mappings, templates, policies and client code are moved separately. Upgrading Elasticsearch to 9.x goes through 8.19; the minimum index compatibility version a 9.6 node reports is 8.0.0.

## Gotchas

### BM25 scores differ by a factor of 2.2

The same document and query: the order matches, the numbers do not.

```python
import json
import urllib.error
import urllib.request


def top_score(url):
    def call(method, path, body=None):
        request = urllib.request.Request(url + path, method=method,
            data=json.dumps(body).encode() if body else None,
            headers={"Content-Type": "application/json"})
        return json.load(urllib.request.urlopen(request))

    try:
        call("DELETE", "/demo-score")
    except urllib.error.HTTPError:
        pass
    call("PUT", "/demo-score", {"mappings": {"properties": {"name": {"type": "text"}}}})
    for i, name in enumerate(["wireless mouse", "wired mouse", "wireless keyboard"]):
        call("PUT", f"/demo-score/_doc/{i}?refresh=true", {"name": name})
    return call("POST", "/demo-score/_search",
                {"query": {"match": {"name": "wireless mouse"}}})["hits"]["max_score"]


es_score = top_score("http://localhost:9200")
os_score = top_score("http://localhost:9202")
print(round(es_score, 4), round(os_score, 4), round(es_score / os_score, 2))
```

```text
0.94 0.4273 2.2
```

OpenSearch runs on port 9202 for this example. Elasticsearch still includes the `k1 + 1` factor in the BM25 numerator (2.2 with `k1 = 1.2`), while OpenSearch 3 dropped it. The ranking does not change, but thresholds such as `min_score` and weights used when adding other scores do not carry over.

### The Elasticsearch client does not work with OpenSearch

```python
from elasticsearch import Elasticsearch, UnsupportedProductError

wrong = Elasticsearch("http://localhost:9202")  # an OpenSearch node
try:
    wrong.info()
except UnsupportedProductError:
    print("UnsupportedProductError")
```

```text
UnsupportedProductError
```

The opposite direction (`info` and a simple `search` through `opensearch-py` against Elasticsearch 9.6) worked in our checks but is not supported.

### A broken document is written "successfully"

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete_data_stream(name="logs-demo-default")
es.index(index="logs-demo-default", document={"@timestamp": "2026-12-08T10:00:00Z"})
response = es.index(index="logs-demo-default", document={"@timestamp": "yesterday"})
print(response["result"], response.get("failure_store"))
print(response["_index"].startswith(".fs-"))
```

```text
created used
True
```

`logs-*-*` streams have the failure store enabled: a rejected document goes there and the client gets `created`. Check the `failure_store` field in the response and monitor those indices.

### Retention is set but not applied

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete_data_stream(name="logs-demo-default")
es.index(index="logs-demo-default", document={"@timestamp": "2026-12-08T10:00:00Z"})
es.indices.put_data_lifecycle(name="logs-demo-default", data_retention="7d")
stream = es.indices.get_data_stream(name="logs-demo-default")["data_streams"][0]
print(stream["lifecycle"]["effective_retention"])
print(stream["next_generation_managed_by"], stream["prefer_ilm"])
```

```text
7d
Index Lifecycle Management True
```

While the stream has an ILM policy and `prefer_ilm: true`, ILM manages it, and the `logs` policy only rolls over (30 days or 50 GB) and deletes nothing. Change the ILM policy, or turn `prefer_ilm` off and detach the policy.

### A multivalued field yields null in ES|QL

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-tags")
es.index(index="demo-tags", id="1", document={"sizes": [3, 1, 2]}, refresh=True)
result = es.esql.query(query="""
    FROM demo-tags | EVAL plus_one = sizes + 1, total = MV_SUM(sizes)
    | KEEP sizes, plus_one, total | LIMIT 1""")
print(result["values"][0])
```

```text
[[1, 2, 3], None, 6]
```

A scalar operation on several values returns `null` with a warning instead of an error. Use the `MV_*` functions or `MV_EXPAND`. The order of the values changed too: they are read from doc values, sorted.

### Same vectors, different scores

For the vector `[1, 0, 0]` and the query `[1, 0.1, 0]` Elasticsearch returned `0.9975` (cosine: `(1 + cos) / 2`), and OpenSearch with default settings `0.9901` (L2: `1 / (1 + d²)`). Always set the similarity explicitly.

## Trade-offs and alternatives

- Elasticsearch versus OpenSearch: the license, the paid features you need, the ecosystem (Kibana and Elastic solutions) and the managed service available to you decide.
- ES|QL is convenient for analysis and transformations, Query DSL for search with fine relevance control and the full set of query features.
- ILM gives storage tiers, data stream lifecycle fewer knobs.
- For analytics over large volumes of events without full-text search, a columnar database such as [ClickHouse](../../../clickhouse/overview.en.md) is often cheaper.

## Interview questions

**1. How are Elasticsearch and OpenSearch related?**

<details><summary>Answer</summary>

OpenSearch is a fork of Elasticsearch and Kibana 7.10.2 made after the 2021 license change. They have been independent projects since.

</details>

**2. Under which licenses is Elasticsearch now?**

<details><summary>Answer</summary>

The source code is under AGPLv3, SSPL or Elastic License 2.0 at your choice; the default distribution is under ELv2, with some features unlocked by a subscription.

</details>

**3. Can an application switch from one to the other by changing the address?**

<details><summary>Answer</summary>

No. The official clients differ, so do the lifecycle, vector search, point in time and security APIs, and BM25 scores differ in absolute values.

</details>

**4. What is ES|QL and how does it differ from Query DSL?**

<details><summary>Answer</summary>

A piped language with its own columnar engine: it returns a table and supports computed columns and lookup joins. Query DSL is JSON requests returning scored documents and aggregations.

</details>

**5. What do `k` and `num_candidates` mean?**

<details><summary>Answer</summary>

`k` is how many nearest neighbours to return; `num_candidates` how many candidates to collect on each shard while traversing the graph. Raising the latter improves recall at the cost of time.

</details>

**6. ILM or data stream lifecycle?**

<details><summary>Answer</summary>

DSL when only rollover and retention are needed. ILM when phases and tier movement are needed. If both are set and `prefer_ilm: true`, ILM wins.

</details>

**7. How do you do hybrid search without a paid subscription?**

<details><summary>Answer</summary>

Send `query` and `knn` in one request and tune `boost`, or run two requests and fuse the ranks with RRF in the application.

</details>

**8. What is the failure store?**

<details><summary>Answer</summary>

Separate indices of a data stream for documents that could not be ingested, for example because of a mapping error. The write counts as successful, and the response field `failure_store` reports the redirection.

</details>

**9. How do you move data from OpenSearch to Elasticsearch?**

<details><summary>Answer</summary>

Preferably reindex from the source of truth. Otherwise read the documents (point in time with `search_after`) and write them with `_bulk` after creating mappings and templates; changes made during the move must be caught up or writes stopped.

</details>

**10. Which security settings are on by default in 9.x?**

<details><summary>Answer</summary>

Authentication and TLS are enabled: you need HTTPS, trust in the generated CA and credentials or an API key.

</details>

## Cheat sheet

| I want | Elasticsearch |
|---|---|
| Piped query | `es.esql.query(query="FROM i \| LIMIT 10")` |
| kNN | `es.search(knn={"field": …, "query_vector": …, "k": 5, "num_candidates": 50})` |
| Return vectors | `source={"exclude_vectors": False}` |
| Stream retention | `es.indices.put_data_lifecycle(name=…, data_retention="7d")` |
| Who manages a stream | `next_generation_managed_by` in `get_data_stream` |
| License type | `es.license.get()` |
| Point in time | `es.open_point_in_time(index=…, keep_alive="1m")` |

## Related materials

- [Cluster and shards](../07-cluster-and-shards/expert.en.md), [performance](../10-performance/expert.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Elastic: licensing FAQ](https://www.elastic.co/pricing/faq/licensing)
- [Elastic: subscriptions](https://www.elastic.co/subscriptions)
- [Elastic: ES\|QL](https://www.elastic.co/docs/reference/query-languages/esql)
- [Elastic: dense_vector](https://www.elastic.co/docs/reference/elasticsearch/mapping-reference/dense-vector)
- [Elastic: data stream lifecycle](https://www.elastic.co/docs/manage-data/lifecycle/data-stream)
- [Elastic: failure store](https://www.elastic.co/docs/manage-data/data-store/data-streams/failure-store)
- [OpenSearch: documentation](https://docs.opensearch.org/latest/about/)
