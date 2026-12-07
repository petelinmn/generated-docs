---
title: "Performance: basics"
lang: en
track: opensearch
kind: module
doc: basics
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Three habits that give most of the gain.

## Filters instead of scoring

```console
GET /events/_search
{
  "size": 1,
  "query": {
    "bool": {
      "filter": [
        {
          "term": {
            "status": "error"
          }
        }
      ]
    }
  },
  "_source": [
    "user",
    "ms"
  ]
}
```

```json
{
  "hits": {
    "total": {
      "value": 2000,
      "relation": "eq"
    },
    "max_score": 0.0,
    "hits": [
      {
        "_index": "events",
        "_id": "0",
        "_score": 0.0,
        "_source": {
          "ms": 0,
          "user": "u0"
        }
      }
    ]
  }
}
```

In `filter` context no score is computed (`0.0`) and the filter result can be cached.

## Response size

```python
full = client.search(index="events", body={"size": 100})
slim = client.search(index="events", body={"size": 100, "_source": False, "docvalue_fields": ["user"]})
print(len(json.dumps(full["hits"])), len(json.dumps(slim["hits"])))
print(slim["hits"]["hits"][0]["fields"])
```

```text
16474 7954
{'user': ['u0']}
```

`_source: false` with `docvalue_fields` returns only what is needed: here the response is about half the size, and larger documents widen the gap.

## How many matched

```python
for track in (None, True, False):
    body = {"size": 0} if track is None else {"size": 0, "track_total_hits": track}
    print(track, client.search(index="events", body=body)["hits"].get("total"))
```

```text
None {'value': 10000, 'relation': 'gte'}
True {'value': 20000, 'relation': 'eq'}
False None
```

By default counting stops at 10,000 (`relation: gte`). `track_total_hits` asks for an exact number or none at all.

## Pagination

```python
from opensearchpy.exceptions import RequestError

try:
    client.search(index="events", body={"from": 10000, "size": 10})
except RequestError as e:
    print(e.status_code, e.info["error"]["root_cause"][0]["reason"][:96])
```

```text
400 Result window is too large, from + size must be less than or equal to: [10000] but was [10010]. 
```

```python
body = {"size": 3, "sort": [{"ts": "asc"}, {"user": "asc"}, {"ms": "asc"}], "_source": False}
first = client.search(index="events", body=body)["hits"]["hits"]
second = client.search(index="events", body={**body, "search_after": first[-1]["sort"]})["hits"]["hits"]
print([h["_id"] for h in first])
print([h["_id"] for h in second])
```

```text
['0', '17500', '14000']
['10500', '7000', '3500']
```

`search_after` continues from the last sort value without accumulating skipped documents. The order must be unambiguous; use a point in time to keep a stable view while paging.

## Related materials

- [Advanced theory](advanced.en.md)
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
