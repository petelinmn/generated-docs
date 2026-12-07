---
title: "Performance: advanced"
lang: en
track: opensearch
kind: module
doc: advanced
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Diagnostics and caches.

## The profiler

```python
r = client.search(index="events", body={"profile": True, "size": 0, "query": {"bool": {
    "must": [{"match": {"message": "timeout"}}], "filter": [{"range": {"ms": {"gte": 500}}}]}}})


def walk(node, depth=0):
    print("  " * depth + node["type"], "-", node["description"][:50])
    for child in node.get("children", []):
        walk(child, depth + 1)


walk(r["profile"]["shards"][0]["searches"][0]["query"][0])
```

```text
ConstantScoreQuery - ConstantScore(#message:timeout #IndexOrDocValuesQu
  BooleanQuery - #message:timeout #IndexOrDocValuesQuery(indexQuery
    TermQuery - message:timeout
    IndexOrDocValuesQuery - IndexOrDocValuesQuery(indexQuery=ms:[500 TO 214748
```

`profile: true` shows what the query became and the time spent in each node of the tree. Profiling itself slows the query.

## Expensive queries

| Technique | Why expensive | Alternative |
|---|---|---|
| a leading-`*` `wildcard` | scans terms | the `wildcard` field type, n-grams, a reversed field |
| a `script` in a query or sort | runs per document | compute at index time |
| `terms` with thousands of values | a huge query | terms lookup, remodelling |
| an aggregation with a huge `size` | memory | composite with paging |
| `join`, `nested` | extra joins | denormalisation |

## Caches

```python
def stats():
    s = client.indices.stats(index="events", metric="request_cache")["_all"]["total"]["request_cache"]
    return s["hit_count"], s["miss_count"]


client.indices.clear_cache(index="events")
before = stats()
body = {"size": 0, "aggs": {"by_status": {"terms": {"field": "status"}}}}
for _ in range(3):
    client.search(index="events", body=body)
after = stats()
print("hits:", after[0] - before[0], "misses:", after[1] - before[1])
```

```text
hits: 2 misses: 1
```

The request cache keeps per-shard results for `size: 0` requests and is invalidated by a refresh with changes. The first request misses, the next ones hit.

| Cache | Holds |
|---|---|
| request cache | shard responses (aggregations, counts) |
| query cache | filter results |
| field data | `text` field columns on the heap |
| OS page cache | segment files |

## Aggregating on text

```python
from opensearchpy.exceptions import RequestError

try:
    client.search(index="events", body={"size": 0, "aggs": {"m": {"terms": {"field": "message"}}}})
except RequestError as e:
    print(e.info["error"]["root_cause"][0]["reason"][:75])
```

```text
Text fields are not optimised for operations that require per-document fiel
```

Aggregate on `keyword`; enabling `fielddata` on `text` costs a lot of memory.

## Related materials

- [Expert theory](expert.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- module 12 of the roadmap (Monitoring and snapshots)
- [PostgreSQL: performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)

## Sources

- [Query and filter context](https://docs.opensearch.org/latest/query-dsl/query-filter-context/)
- [Paginate results](https://docs.opensearch.org/latest/search-plugins/searching-data/paginate/)
- [Profile API](https://docs.opensearch.org/latest/api-reference/search-apis/profile/)
- [Index request cache](https://docs.opensearch.org/latest/search-plugins/caching/request-cache/)
- [Search shard slow logs](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/logs/)
- [Tuning for indexing speed](https://docs.opensearch.org/latest/tuning-your-cluster/performance/)
