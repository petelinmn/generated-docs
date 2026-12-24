---
title: "Indexing at scale: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 05-indexing-at-scale
part: 2
tags: [bulk, index-template, alias, reindex, rollover]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Indexing at scale: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 01](../01-opensearch-basics/basics.en.md) documents were written one at a time and in [module 02](../02-mappings-and-analysis/basics.en.md) it turned out that a field type cannot be changed. In real work data counts millions and the structure changes over time. The module is about how to load data fast and change the structure without stopping the service. By the end of the module the reader can:

- load documents in batches through `_bulk` and check the result of each operation;
- understand why batches are faster than single requests;
- use aliases so that an application does not depend on the name of an index;
- change a mapping through a new index, `_reindex` and an atomic alias swap;
- set an index for writing if an alias points to several indexes.

## The model: a sign on a door

**Bulk writing** is one HTTP request with many operations: like sending one parcel with a hundred products rather than a hundred parcels with one. An **alias** is a second name of an index: a sign on a door that can be moved to another door without changing the address for visitors. **Reindex** is copying documents from one index to another, usually with a new mapping. The scheme of changing a structure: create a new index, pour the data in, move the sign.

```mermaid
flowchart LR
  APP[Application] -->|"read/write: items"| AL{{alias items}}
  AL -.->|before| V1[(items-v1: price text)]
  V1 -->|_reindex| V2[(items-v2: price integer)]
  AL ==>|after atomic swap| V2
```

## Batch writes

```python
from opensearchpy import helpers

def docs(index, n):
    return ({"_index": index, "_id": str(i), "n": i, "msg": f"event {i}"} for i in range(n))

client.indices.create(index="events", body={"settings": {"number_of_replicas": 0}})
print(helpers.bulk(client, docs("events", 1000), chunk_size=500, refresh=True))   # (1000, [])
```

The `_bulk` body is lines of JSON (NDJSON): an action line, then a document line. The `helpers.bulk` helper builds them for you.

## What it gives

A measurement on one node in Docker (one shard, no replicas, short documents, a single thread, connecting to `127.0.0.1`). It shows orders of magnitude, not a target for your system:

| Method | Documents | Speed or time |
|---|---|---|
| one request each | 1000 | 5.0 s |
| one each with `refresh=true` | 1000 | 12.7 s |
| `_bulk` of 1 | 1000 | ≈ 200 docs/s |
| `_bulk` of 100 | 20000 | ≈ 15 000 docs/s |
| `_bulk` of 1000 | 20000 | ≈ 44 000 docs/s |
| `_bulk` of 5000 | 20000 | ≈ 45 000 docs/s |

Past a certain batch size the gain stops. Find the size by measuring; the HTTP body limit `http.max_content_length` is `100mb`.

## Errors in a batch

```python
client.indices.create(index="app-v", body={"mappings": {"properties": {"n": {"type": "long"}}}})
bad = [{"_index": "app-v", "n": 1}, {"_index": "app-v", "n": "x"}]
[(ok, item["index"]["status"]) for ok, item in helpers.streaming_bulk(client, bad, raise_on_error=False)]
# [(True, 201), (False, 400)]
try:
    helpers.bulk(client, [{"_index": "app-v", "n": "x"}])
except helpers.BulkIndexError as e:
    print(len(e.errors))     # 1
```

`helpers.bulk` raises `BulkIndexError` by default; the successful operations of the batch have already been applied.

## Aliases

```python
client.indices.create(index="items-v1", body={"settings": {"number_of_replicas": 0}})
client.index(index="items-v1", id="1", body={"price": "10"}, params={"refresh": "true"})
client.indices.put_alias(index="items-v1", name="items")
client.index(index="items", id="2", body={"price": "20"}, params={"refresh": "true"})
print(client.count(index="items-v1")["count"])   # 2: written through the alias
```

An alias is a second name for one or several indexes.

## Changing structure without downtime

```python
client.indices.create(index="items-v2", body={"settings": {"number_of_replicas": 0},
    "mappings": {"properties": {"price": {"type": "integer"}}}})
r = client.reindex(body={"source": {"index": "items-v1"}, "dest": {"index": "items-v2"}},
                   params={"refresh": "true"})
print(r["total"], r["created"])                  # 2 2
client.indices.update_aliases(body={"actions": [
    {"remove": {"index": "items-v1", "alias": "items"}},
    {"add": {"index": "items-v2", "alias": "items"}}]})
print(list(client.indices.get_alias(name="items")))   # ['items-v2']
```

The actions of one `_aliases` call are applied atomically: readers never see a moment without an index.

## A scenario: loading a thousand documents and changing a mapping

The script builds an NDJSON file of 1000 events and sends it in one `_bulk` request, then sends a batch with one invalid document, creates an alias, pours the data into an index with the type `integer` and switches the alias. The loading time was not measured: on a node in Docker it depends on the hardware. The results were obtained on OpenSearch 3.10.1:

`scale.sh`:

```bash
#!/usr/bin/env bash
# Bulk loading, aliases and a zero-downtime reindex.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'; N='Content-Type: application/x-ndjson'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }
for i in events app-v items-v1 items-v2; do curl -s -X DELETE "$OSURL/$i" >/dev/null; done

echo "--- 1000 documents in one _bulk request (NDJSON built with awk)"
call PUT /events '{"settings":{"number_of_shards":1,"number_of_replicas":0}}' >/dev/null
awk 'BEGIN{for(i=0;i<1000;i++) printf "{\"index\":{\"_index\":\"events\",\"_id\":\"%d\"}}\n{\"n\":%d,\"msg\":\"event %d\"}\n", i, i, i}' > /tmp/events.ndjson
curl -s -X POST "$OSURL/_bulk?refresh=true&filter_path=errors,took" -H "$N" --data-binary @/tmp/events.ndjson | sed 's/"took":[0-9]*,//'; echo
call GET '/events/_count?filter_path=count'

echo "--- errors are reported per operation"
call PUT /app-v '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"n":{"type":"long"}}}}' >/dev/null
curl -s -X POST "$OSURL/_bulk?refresh=true&filter_path=errors,items.*.status,items.*.error.type" -H "$N" --data-binary $'{"index":{"_index":"app-v"}}\n{"n":1}\n{"index":{"_index":"app-v"}}\n{"n":"x"}\n'; echo
call GET '/app-v/_count?filter_path=count'

echo "--- an alias is a second name for an index"
call PUT /items-v1 '{"settings":{"number_of_shards":1,"number_of_replicas":0}}' >/dev/null
call PUT '/items-v1/_doc/1?refresh=true' '{"price":"10"}' >/dev/null
call PUT /items-v1/_alias/items >/dev/null
call PUT '/items/_doc/2?refresh=true&filter_path=_index,result' '{"price":"20"}'
call GET '/items-v1/_count?filter_path=count'

echo "--- reindex into an index with a better mapping, then swap the alias"
call PUT /items-v2 '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"price":{"type":"integer"}}}}' >/dev/null
call POST '/_reindex?refresh=true&filter_path=total,created,failures' '{"source":{"index":"items-v1"},"dest":{"index":"items-v2"}}'
call POST /_aliases '{"actions":[{"remove":{"index":"items-v1","alias":"items"}},{"add":{"index":"items-v2","alias":"items"}}]}'
curl -s "$OSURL/_alias/items?filter_path=*.aliases"; echo
call POST '/items/_search?filter_path=hits.hits._source' '{"query":{"range":{"price":{"gte":15}}}}'
for i in events app-v items-v1 items-v2; do curl -s -X DELETE "$OSURL/$i" >/dev/null; done
rm -f /tmp/events.ndjson
```

```text
--- 1000 documents in one _bulk request (NDJSON built with awk)
{"errors":false}
{"count":1000}
--- errors are reported per operation
{"errors":true,"items":[{"index":{"status":201}},{"index":{"status":400,"error":{"type":"mapper_parsing_exception"}}}]}
{"count":1}
--- an alias is a second name for an index
{"_index":"items-v1","result":"created"}
{"count":2}
--- reindex into an index with a better mapping, then swap the alias
{"total":2,"created":2,"failures":[]}
{"acknowledged":true}
{"items-v2":{"aliases":{"items":{}}}}
{"hits":{"hits":[{"_source":{"price":"20"}}]}}
```

### Walkthrough

- The `_bulk` body is NDJSON: an action line and then a document line; every line ends with a newline. One request wrote 1000 documents (`errors: false`, `count: 1000`).
- In the second batch the invalid document (`"n": "x"` with the type `long`) got `400 mapper_parsing_exception` while the valid one got `201`. The HTTP reply for the whole batch is successful so the flag `errors: true` and the status of each position must be checked: 1 document remained in the index.
- A write through the alias `items` landed in `items-v1` (`_index: items-v1`) and `count` of the index `items-v1` is 2.
- `_reindex` moved both documents into `items-v2` (`total: 2, created: 2, failures: []`); the string `"10"` was converted to a number on writing into the `integer` field.
- One `_aliases` action with `remove` and `add` is executed atomically: now `items` points to `items-v2` and a range query `price >= 15` returned the document with the price `20` (the source keeps the original string `"20"`).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| loading thousands of documents | `_bulk` in batches (hundreds and thousands of documents, chosen by measuring) | single `index` |
| an application must not know the version of an index | an alias | accessing `items-v1` directly |
| change a field type | a new index + `_reindex` + an alias swap | editing the mapping in place (impossible) |
| see new data right after each write | `refresh=wait_for` for a single write | `refresh=true` for each document of a batch |
| an alias over several indexes and writing | `is_write_index` on one index | writing without specifying |

Comparison with analogues: in a relational database a column is changed with `ALTER TABLE` (sometimes with a table lock) while in OpenSearch the same result is given by a new index and an alias that replaces a migration; for streaming delivery of events into an index a queue such as [Kafka](../../../kafka/overview.en.md) is often put in front with batch writing on the consumer side.

## Try it yourself

1. Run `_reindex` from an index where `price` is `"abc"` into an index with the type `integer`. What is returned?
2. Add one alias to two indexes and write a document through it. What does the server answer?
3. How to make a write through such an alias pass?

<details>
<summary>Answers</summary>

1. `total: 1`, `created: 0` and a list `failures` with `mapper_parsing_exception` (`number_format_exception` as the cause): documents with an unsuitable value are not transferred so before switching the alias `created` and `failures` are checked.
2. The error `no write index is defined for alias [both]…`: with two indexes writing is ambiguous.
3. Mark one write index: in the `add` action specify `"is_write_index": true`; the write passes into this index (checked by running).

</details>

## Common beginner mistakes

- Writing one document at a time.
- Addressing `items-v1` directly from the application.
- Expecting `reindex` to carry the mapping over: create the target index first.
- Forgetting that writes arriving during a `reindex` have to be caught up.

## Summary

- `_bulk` accepts NDJSON and writes many documents in one request; HTTP success does not mean success of each operation.
- Batches are faster than single requests; the size is chosen by measuring.
- An alias is a second name of an index; the application works with it and not with `items-v1`.
- A field type is changed with a new index: `_reindex`, then an atomic alias swap in one `_aliases` call.
- Before switching `failures` in the `_reindex` reply are checked.

**Next:** data is loaded but the order of results is determined by the relevance score. How to tune it — in [module 06](../06-relevance-tuning/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Basics](../01-opensearch-basics/basics.en.md)

## Sources

- [Bulk API](https://docs.opensearch.org/latest/api-reference/document-apis/bulk/)
- [Index aliases](https://docs.opensearch.org/latest/im-plugin/index-alias/)
- [Reindex data](https://docs.opensearch.org/latest/im-plugin/reindex-data/)
