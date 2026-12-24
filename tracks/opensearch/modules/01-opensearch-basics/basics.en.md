---
title: "OpenSearch basics: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 01-opensearch-basics
part: 1
tags: [opensearch, index, document, shard, replica, refresh, bulk, optimistic-concurrency]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# OpenSearch basics: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A catalogue of products must be stored and searched by text: fast, with relevance and with typos. A relational database is inconvenient for this and a separate search engine solves the task directly. The module introduces OpenSearch: how a cluster, an index and a document are organized, how to write and read data through REST and why a just written document is not found by a search at once. By the end of the module the reader can:

- start a node and create an index;
- create, replace, partially change and delete a document;
- explain how `index` differs from `update` and `create`;
- understand when a document becomes visible to search (`refresh`);
- write in a batch (`_bulk`) and check errors of each operation;
- read the statuses `green`, `yellow` and `red`.

The running example of the track is an online store product catalogue.

## The model: a card file with a table of contents

**OpenSearch** is a distributed search engine: it stores JSON documents and can search quickly by their content. A **document** is one JSON object, for example a product. An **index** is a set of documents with common settings, like a card file box. A **node** is one running OpenSearch process and a **cluster** is one or several nodes with a shared state. An index is divided into **shards** — parts, each of which is an independent Lucene library index; a **replica** is a copy of a shard on another node. An analogy: a library with several halls (shards), each with its own cards; new cards get into the common catalogue not at once but once per second (`refresh`).

```mermaid
flowchart LR
  APP[Application] -->|"REST: PUT /products/_doc/1"| N[node]
  N --> P0[primary shard 0]
  P0 -.->|copy| R0[replica of shard 0]
  P0 -->|refresh, 1 s| S["searchable segment"]
  APP -->|"GET /_search"| S
  APP -->|"GET /_doc/1 (immediately)"| P0
```

## Why it is needed

A relational database answers poorly to "find products like 'wireless mouse' and show the best matches first". OpenSearch builds an [inverted index](../02-mappings-and-analysis/basics.en.md) and computes relevance.

## Core concepts

| Concept | What it is |
|---|---|
| Cluster | one or more nodes with a shared state |
| Node | one OpenSearch process |
| Index | a set of documents with common settings and a mapping |
| Document | a JSON object with an `_id` unique within the index |
| Primary shard | a part of an index; each shard is a Lucene index |
| Replica | a copy of a primary shard on another node |

## Connecting

Start the node with the command from the [track overview](../../overview.en.md#environment).

```python
from opensearchpy import OpenSearch

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])
print(client.info()["version"]["number"])   # 3.10.1
client.indices.create(index="products",
    body={"settings": {"number_of_shards": 1, "number_of_replicas": 0}})
```

The same actions with `curl`:

```bash
curl -X PUT "localhost:9200/products/_doc/1?refresh=true" \
  -H "Content-Type: application/json" -d '{"name":"Blue mug","price":12.5}'
curl "localhost:9200/products/_search?q=name:mug&pretty"
curl "localhost:9200/_cat/indices?v"
```

## CRUD

```python
r = client.index(index="products", id="1", body={"name": "Blue mug", "price": 12.5})
# result: created, _version: 1
r = client.index(index="products", id="1", body={"name": "Blue mug", "price": 13.0})
# result: updated, _version: 2
r = client.update(index="products", id="1", body={"doc": {"price": 14.0}})
# result: updated, _version: 3
r = client.update(index="products", id="1", body={"doc": {"price": 14.0}})
# result: noop, _version: 3
print(client.get(index="products", id="1")["_source"])
# {'name': 'Blue mug', 'price': 14.0}
client.delete(index="products", id="1")          # result: deleted
```

- `index` with a taken `_id` **replaces** the whole document.
- `update` with `doc` merges fields; if nothing changed the result is `noop` and the version does not grow.
- Without an `id` OpenSearch generates one (20 characters in the experiment).
- `create` with a taken `_id` answers `409 version_conflict_engine_exception`.

## When a document becomes searchable

Search sees a document after a **refresh**. A read by `_id` (`get`) sees it immediately.

```python
client.indices.put_settings(index="products", body={"index": {"refresh_interval": "-1"}})
client.index(index="products", id="9", body={"name": "Hidden"})
print(client.get(index="products", id="9")["found"])   # True
print(client.count(index="products")["count"])         # does not include document 9
client.indices.refresh(index="products")
print(client.count(index="products")["count"])         # includes it
client.indices.put_settings(index="products", body={"index": {"refresh_interval": "1s"}})
```

By default `index.refresh_interval` is `1s`. The request parameter `refresh=wait_for` makes a write wait for the next refresh; `refresh=true` refreshes at once and is too expensive for bulk writing.

## Bulk writes

```python
from opensearchpy import helpers

actions = [{"_op_type": "index", "_index": "products", "_id": str(i), "name": f"Item {i}"} for i in range(10, 15)]
actions.append({"_op_type": "create", "_index": "products", "_id": "10", "name": "dup"})
ok, errors = helpers.bulk(client, actions, raise_on_error=False, refresh=True)
print(ok)                                               # 5
print([(e["create"]["_id"], e["create"]["status"]) for e in errors])   # [('10', 409)]
```

`_bulk` is not atomic: some operations can succeed and others fail. Check the errors of each.

## Cluster health

| Status | Meaning |
|---|---|
| `green` | all primaries and replicas are assigned |
| `yellow` | primaries are assigned, some replicas are not |
| `red` | some primary shards are not assigned |

An index created automatically by the first write got 1 primary shard and 1 replica. On a single node there is nowhere to put the replica, hence the `yellow` status.

## A scenario: a product catalogue through REST

The script talks to the node from the [track overview](../../overview.en.md#environment) (in the example port 19200; set your own address in the variable `OSURL`). The function `call` sends a JSON request with a method and a path; `filter_path` leaves only the needed fields in a reply. The script creates an index, changes a document in three ways, tries to create again, shows the invisibility of a document before `refresh`, writes in a batch with one error and compares the status of indexes. The results were obtained on OpenSearch 3.10.1:

`crud.sh`:

```bash
#!/usr/bin/env bash
# CRUD, refresh, bulk and cluster health on a single OpenSearch node.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }   # method path [body]

call DELETE /products >/dev/null; call DELETE /auto >/dev/null

echo "--- create an index"
call PUT /products '{"settings":{"number_of_shards":1,"number_of_replicas":0}}'

echo "--- index, replace, partial update, repeat the update"
call PUT '/products/_doc/1?filter_path=result,_version' '{"name":"Blue mug","price":12.5}'
call PUT '/products/_doc/1?filter_path=result,_version' '{"name":"Blue mug","price":13.0}'
call POST '/products/_update/1?filter_path=result,_version' '{"doc":{"price":14.0}}'
call POST '/products/_update/1?filter_path=result,_version' '{"doc":{"price":14.0}}'
call GET '/products/_doc/1?filter_path=found,_source'

echo "--- create on an existing id"
curl -s -o /dev/null -w 'HTTP %{http_code}\n' -X PUT "$OSURL/products/_create/1" -H "$J" -d '{"name":"dup"}'

echo "--- search does not see a document before refresh"
call PUT /products/_settings '{"index":{"refresh_interval":"-1"}}' >/dev/null
call PUT '/products/_doc/9' '{"name":"Hidden"}' >/dev/null
call GET '/products/_doc/9?filter_path=found'
call GET '/products/_count?filter_path=count'
call POST '/products/_refresh?filter_path=_shards.failed' >/dev/null
call GET '/products/_count?filter_path=count'
call PUT /products/_settings '{"index":{"refresh_interval":"1s"}}' >/dev/null

echo "--- bulk: one operation fails, the others pass"
curl -s -X POST "$OSURL/_bulk?refresh=true&filter_path=errors,items.*.status" -H 'Content-Type: application/x-ndjson' --data-binary $'{"index":{"_index":"products","_id":"10"}}\n{"name":"Item 10"}\n{"index":{"_index":"products","_id":"11"}}\n{"name":"Item 11"}\n{"create":{"_index":"products","_id":"10"}}\n{"name":"dup"}\n'; echo
call GET '/products/_count?filter_path=count'

echo "--- cluster health: explicit index and an auto-created one"
call PUT '/auto/_doc/1' '{"x":1}' >/dev/null
sleep 2
curl -s "$OSURL/_cat/indices/products,auto?h=index,health,pri,rep&s=index"
call DELETE /products >/dev/null; call DELETE /auto >/dev/null
```

```text
--- create an index
{"acknowledged":true,"shards_acknowledged":true,"index":"products"}
--- index, replace, partial update, repeat the update
{"_version":1,"result":"created"}
{"_version":2,"result":"updated"}
{"_version":3,"result":"updated"}
{"_version":3,"result":"noop"}
{"found":true,"_source":{"name":"Blue mug","price":14.0}}
--- create on an existing id
HTTP 409
--- search does not see a document before refresh
{"found":true}
{"count":1}
{"count":2}
--- bulk: one operation fails, the others pass
{"errors":true,"items":[{"index":{"status":201}},{"index":{"status":201}},{"create":{"status":409}}]}
{"count":4}
--- cluster health: explicit index and an auto-created one
auto     yellow 1 1
products green  1 0
```

### Walkthrough

- `PUT /products/_doc/1` created a document (`created`, version 1); a repeat with the same `_id` **replaced** it entirely (`updated`, version 2). `_update` with `doc` merged fields (`updated`, version 3) and a repeated identical change returned `noop`: the version stayed 3.
- `_create` for an occupied `_id` answered `HTTP 409` (`version_conflict_engine_exception`): this protects from accidental overwriting.
- With `refresh_interval = -1` document `9` is read by `_id` (`found: true`) at once but `_count` stayed 1 and grew to 2 only after `_refresh`: search sees data after a refresh and reading by id sees it at once.
- `_bulk` has three operations: two writes passed (`201`), `create` for an occupied `_id` returned `409` while the response has `"errors": true` as a whole. The other operations were not rolled back: `_count` is 4. Each position in `items` must be checked separately.
- The index `products` with `number_of_replicas: 0` is `green`; the index `auto` created by the first write got 1 replica by default. On one node there is nowhere to place the replica so the status is `yellow`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| full-text search over a catalogue with ranking | OpenSearch | `LIKE '%…%'` in [PostgreSQL](../../../postgresql/overview.en.md) |
| replace a whole document | `index` with `_id` | `update` if one field changes |
| change one field | `update` with `doc` | `index`: overwrites the other fields |
| protection from overwriting | `create` | `index` |
| many documents | `_bulk` | a loop of single `index` |
| transactions between documents, the main source of truth | a relational database | OpenSearch |

Comparison with analogues: in PostgreSQL full-text search is built into the database (`tsvector`) and suits small volumes without a separate service while OpenSearch wins on large volumes, ranking and aggregations. [Elasticsearch](../15-elasticsearch/basics.en.md) is a related product from which OpenSearch split off and [Redis](../../../redis/overview.en.md) with search fits when data is already in memory.

## Try it yourself

1. Run `_update` for a nonexistent `_id`. What does the server answer and how can a document be created if it is absent?
2. Run `_bulk` of three `create` for one `_id`. How many operations pass?
3. How can you check whether a document is visible to search right after a write without changing settings?

<details>
<summary>Answers</summary>

1. The error `404 document_missing_exception`; with `"doc_as_upsert": true` the document is created (`result: created`, checked by running).
2. One: the first creates the document and the next two get `409`: `create` does not replace an existing document.
3. Compare the result of `GET /<index>/_doc/<id>` (finds at once) with `_search` or `_count` before and after `POST /<index>/_refresh` as in the scenario.

</details>

## Common beginner mistakes

- Expecting search to see a document right after the write.
- Using `index` where one field needs changing.
- Not checking `_bulk` errors.
- Relying on an automatically created index in production.
- Exposing a node with security disabled to a network.

## Cheat sheet

| Action | REST |
|---|---|
| create an index | `PUT /<index>` |
| write | `PUT /<index>/_doc/<id>` or `POST /<index>/_doc` |
| create only | `PUT /<index>/_create/<id>` |
| read | `GET /<index>/_doc/<id>` |
| change | `POST /<index>/_update/<id>` |
| delete | `DELETE /<index>/_doc/<id>` |
| batch | `POST /_bulk` |
| state | `GET /_cluster/health`, `GET /_cat/indices?v` |

## Summary

- OpenSearch stores JSON documents in indexes; an index is divided into shards and shards are copied by replicas.
- `index` replaces a document, `update` changes fields and `create` refuses an occupied `_id` (`409`).
- Search sees a document after `refresh` (once per second by default); reading by `_id` sees it at once.
- `_bulk` is not atomic: the status of each operation is checked separately.
- `yellow` — primary shards are assigned, replicas are not; on one node that is normal, `red` — primary shards are lost.

**Next:** for search to find "mugs" by the query "mug" the text must be broken into terms. How this is configured — in [module 02](../02-mappings-and-analysis/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Mappings and text analysis](../02-mappings-and-analysis/basics.en.md)
- [Python](../../../python/overview.en.md)

## Sources

- [Index document API](https://opensearch.org/docs/latest/api-reference/document-apis/index-document/)
- [Bulk API](https://opensearch.org/docs/latest/api-reference/document-apis/bulk/)
- [Cluster health](https://opensearch.org/docs/latest/api-reference/cluster-api/cluster-health/)
