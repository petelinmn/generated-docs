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
updated: 2026-12-24
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Search works but on millions of documents queries slow down, responses grow heavy and deep pages do not open at all. In [module 03](../03-search-queries/basics.en.md) conditions were divided into `must` and `filter` and in [module 07](../07-cluster-and-shards/basics.en.md) data was laid out over shards. Now the subject is how not to do extra work in each query. By the end of the module the reader can:

- move exact conditions into `filter` and understand what is then not computed;
- reduce a response (`_source`, `docvalue_fields`);
- control the counting of the total number of matches (`track_total_hits`);
- understand the limit of `from + size` and page deep through `search_after`.

## The model: do not do the superfluous

The query time is composed of finding matches, computing scores, sorting, collecting fields and transferring the response over the network. Each of these parts can be tuned. The **filter context** answers only "fits or not": the score is not computed and the result can be cached. **Pagination** requires each shard to collect the best `from + size` documents so deep pages are expensive and OpenSearch limits `from + size` to `10000`. An analogy: a librarian who is asked for "page 5000 of the catalogue": it is easier to continue from the last card than to count five thousand again.

```mermaid
flowchart LR
  Q[query] --> F["filter: match yes/no, cacheable"]
  Q --> S["must: score every match"]
  F --> C[collect top from+size per shard]
  S --> C
  C --> R["response: _source or only needed fields"]
```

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

## A scenario: 20,000 events and four techniques

The script loads 20,000 events (every tenth is `error`), then compares `must` and `filter`, the size of a response with the full `_source` and with one field from doc values, ways of counting matches, a deep page through `from` and paging through `search_after`. The response size is measured in bytes and depends on the data. The results were obtained on OpenSearch 3.10.1:

`perf.sh`:

```bash
#!/usr/bin/env bash
# Cheap queries: filters, response size, total hits and deep pagination on 20000 events.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'; N='Content-Type: application/x-ndjson'
curl -s -X DELETE "$OSURL/events" >/dev/null
curl -s -X PUT "$OSURL/events" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0},
 "mappings":{"properties":{"ts":{"type":"long"},"user":{"type":"keyword"},"status":{"type":"keyword"},"ms":{"type":"integer"}}}}'
awk 'BEGIN{for(i=0;i<20000;i++) printf "{\"index\":{\"_index\":\"events\",\"_id\":\"%d\"}}\n{\"ts\":%d,\"user\":\"u%d\",\"status\":\"%s\",\"ms\":%d}\n", i, i, i%50, (i%10==0?"error":"ok"), i%900}' > /tmp/events10.ndjson
curl -s -X POST "$OSURL/_bulk?refresh=true&filter_path=errors" -H "$N" --data-binary @/tmp/events10.ndjson; echo
rm -f /tmp/events10.ndjson
s() { curl -s "$OSURL/events/_search$1" -H "$J" -d "$2"; }

echo "--- must scores, filter does not"
s '?filter_path=hits.total.value,hits.hits._score' '{"size":1,"query":{"bool":{"must":[{"term":{"status":"error"}}]}}}'; echo
s '?filter_path=hits.total.value,hits.hits._score' '{"size":1,"query":{"bool":{"filter":[{"term":{"status":"error"}}]}}}'; echo

echo "--- size of a response in bytes: full _source vs one doc value"
echo -n "full:  "; s '' '{"size":100}' | wc -c
echo -n "slim:  "; s '' '{"size":100,"_source":false,"docvalue_fields":["user"]}' | wc -c

echo "--- how many matched"
echo -n "default:              "; s '?filter_path=hits.total' '{"size":0}'; echo
echo -n "track_total_hits true:  "; s '?filter_path=hits.total' '{"size":0,"track_total_hits":true}'; echo
echo -n "track_total_hits false: "; s '?filter_path=hits.total' '{"size":0,"track_total_hits":false}'; echo

echo "--- deep pagination with from"
s '' '{"from":10000,"size":10}' | grep -o 'Result window is too large[^"]*' | head -1

echo "--- search_after"
body='"size":3,"sort":[{"ts":"asc"}],"_source":false'
echo -n "page 1: "; s '?filter_path=hits.hits._id,hits.hits.sort' "{$body}"; echo
echo -n "page 2: "; s '?filter_path=hits.hits._id,hits.hits.sort' "{$body,\"search_after\":[2]}"; echo
curl -s -X DELETE "$OSURL/events" >/dev/null
```

```text
{"errors":false}
--- must scores, filter does not
{"hits":{"total":{"value":2000},"hits":[{"_score":1.0}]}}
{"hits":{"total":{"value":2000},"hits":[{"_score":0.0}]}}
--- size of a response in bytes: full _source vs one doc value
full:  10043
slim:  7133
--- how many matched
default:              {"hits":{"total":{"value":10000,"relation":"gte"}}}
track_total_hits true:  {"hits":{"total":{"value":20000,"relation":"eq"}}}
track_total_hits false: {}
--- deep pagination with from
Result window is too large, from + size must be less than or equal to: [10000] but was [10010]. See the scroll api for a more efficient way to request large data sets. This limit can be set by changing the [index.max_result_window] index level setting.
--- search_after
page 1: {"hits":{"hits":[{"_id":"0","sort":[0]},{"_id":"1","sort":[1]},{"_id":"2","sort":[2]}]}}
page 2: {"hits":{"hits":[{"_id":"3","sort":[3]},{"_id":"4","sort":[4]},{"_id":"5","sort":[5]}]}}
```

### Walkthrough

- The same selection (`status = error`, 2000 documents) gives `_score: 1.0` in `must` and `0.0` in `filter`: the score was not computed. When ranking is not needed a condition goes into `filter`.
- A response for 100 documents with the full `_source` is 10,044 bytes and with `_source: false` and one field from `docvalue_fields` 7,134: fields should be requested as needed and the difference is greater on big documents.
- By default the exact count stops at 10,000 (`"relation": "gte"`: "at least"). `track_total_hits: true` gives an exact 20,000 for extra work and `false` refuses counting altogether (there is no `total` in the response).
- `from: 10000, size: 10` was rejected: `from + size` must not exceed `index.max_result_window` (10,000 by default).
- `search_after` continues from the last sort value: the second page starts with document 3 after the value `2`. The sort order must be unambiguous (for non-repeating values — as here by `ts`; otherwise a second field is added).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| exact conditions: status, category, range | `filter` | `must`: computes an unneeded score |
| a light response | `_source` with a list of fields, `docvalue_fields` | the full `_source` by default |
| only a total or a list is needed | `size: 0` with aggregations | exporting documents |
| an endless feed, an export in order | `search_after` (with point in time) | `from` with a large value |
| the user needs the exact number found | `track_total_hits: true` | the default value |
| the number is not needed | `track_total_hits: false` | counting in every query |

Comparison with analogues: in a relational database deep pages through `OFFSET` also become expensive (see [PostgreSQL: performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/basics.en.md)) and key-based navigation (`WHERE id > last`) is analogous to `search_after`. The cost of storage and the cluster metrics are in [module 12](../12-monitoring-and-snapshots/basics.en.md).

## Try it yourself

1. Run `_search` with `size: 0` and `track_total_hits: 100`. What is returned?
2. Why does `search_after` of the second page use the `sort` value of the last document and not a page number?
3. Why did all documents of the `must` query in the scenario get the same score `1.0`?

<details>
<summary>Answers</summary>

1. Counting stops at 100: `total` will be `{"value": 100, "relation": "gte"}` (checked by running).
2. The server does not keep a cursor position: each page is a new query that must know where to continue and the sort value defines this place unambiguously without skipping `from` documents.
3. A `term` condition on a `keyword` field is an exact match: all found documents fit equally. Different scores would be given by `match` on a `text` field and BM25 ([module 06](../06-relevance-tuning/basics.en.md)).

</details>

## Summary

- Exact conditions go into `filter`: the score is not computed and the result is cached.
- A response is reduced with a list of fields and `docvalue_fields`; for aggregations `size: 0` is enough.
- The exact count of matches is limited to 10,000 by default; `track_total_hits` sets the threshold or turns counting off.
- `from + size` must not exceed `index.max_result_window`; deep pages are paged through `search_after` with an unambiguous sort.
- Speed is first measured and then optimized.

**Next:** queries are optimized. Now access to data must be protected: authentication, roles and encryption — in [module 11](../11-security/basics.en.md).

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
