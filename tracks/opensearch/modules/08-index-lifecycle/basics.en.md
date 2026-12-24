---
title: "Index lifecycle: fundamentals"
lang: en
track: opensearch
kind: module
doc: basics
slug: 08-index-lifecycle
part: 2
tags: [index-lifecycle, data-stream, ism, retention, rollover]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Index lifecycle: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Logs and metrics only arrive: in a year there are billions and only the latest weeks are needed. In [module 05](../05-indexing-at-scale/basics.en.md) indexes were replaced with an alias by hand; for a stream of events this must be done automatically and without losses. By the end of the module the reader can:

- explain why data is kept in a series of indexes and not in one;
- create a data stream through an index template;
- perform a rollover and understand which index a new write goes to;
- name the operations forbidden for a stream and the reasons;
- delete old data by whole indexes.

## The model: a journal with replaceable notebooks

A **data stream** is one name for writing and searching behind which a series of **backing indexes** is hidden. An analogy: an accounting journal into which entries go to the current notebook while old notebooks are put into an archive and in time thrown away whole without tearing out sheets. **Rollover** is creating a new current notebook; after it writes go to the new index and reads go over all. Deleting an index is almost instant while deleting millions of documents by `_delete_by_query` loads the disk and segments.

```mermaid
flowchart LR
  APP[Logger] -->|"POST logs-app/_doc"| DS{{data stream logs-app}}
  DS -->|write| W[".ds-logs-app-000002 (write index)"]
  DS -.->|read| O[".ds-logs-app-000001 (old)"]
  DS -.->|read| W
  O -->|delete when old| X[removed]
```

## Why

Logs and metrics only keep arriving, and the recent ones are what you need. Deleting documents one by one is expensive, dropping a whole index is cheap. So data goes into a sequence of indices: a new one starts by age or size, old ones become cheaper and are deleted.

## Data stream

A data stream is one name over hidden backing indices. Writes go to the newest, searches cover all. It needs a template with `data_stream`, and every document needs an `@timestamp` field.

```python
from opensearchpy import OpenSearch
from opensearchpy.exceptions import RequestError

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])

def api(method, path, body=None, **params):
    return client.transport.perform_request(method, path, body=body, params=params)

api("PUT", "/_index_template/logs", {"index_patterns": ["logs-app*"], "data_stream": {}, "priority": 100,
    "template": {"settings": {"number_of_shards": 1, "number_of_replicas": 0}}})

client.index(index="logs-app", body={"@timestamp": "2026-11-25T10:00:00Z", "msg": "start"},
             params={"refresh": "true"})["_index"]        # '.ds-logs-app-000001'
```

```python
ds = api("GET", "/_data_stream/logs-app")["data_streams"][0]
ds["generation"], [i["index_name"] for i in ds["indices"]]    # (1, ['.ds-logs-app-000001'])

api("POST", "/logs-app/_rollover")["new_index"]               # '.ds-logs-app-000002'
client.index(index="logs-app", body={"@timestamp": "2020-01-01T00:00:00Z", "msg": "late"},
             params={"refresh": "true"})["_index"]            # '.ds-logs-app-000002'
client.count(index="logs-app")["count"]                       # 2
```

The document dated 2020 went into the new index: the current write index is always used, not one "matching the date".

## What is not allowed

```python
def refused(call):
    try:
        call()
    except RequestError as e:
        return e.error

refused(lambda: client.index(index="logs-app", body={"msg": "no time"}))
# 'mapper_parsing_exception'
refused(lambda: client.index(index="logs-app", id="1", body={"@timestamp": "2026-11-25T10:00:00Z"}))
# 'illegal_argument_exception'    only op_type=create is allowed
client.create(index="logs-app", id="1", body={"@timestamp": "2026-11-25T10:00:00Z"}, params={"refresh": "true"})["result"]
# 'created'
refused(lambda: client.delete(index="logs-app", id="1"))
# 'illegal_argument_exception'
refused(lambda: client.indices.delete(index=".ds-logs-app-000002"))
# 'illegal_argument_exception'    the write index cannot be deleted
```

A stream is built for appending. If data is often changed by `_id`, use an ordinary index.

## Removing old data

```python
api("DELETE", "/_data_stream/logs-app")       # the stream and all its backing indices
```

Individual old backing indices can be deleted by hand too. ISM does it automatically — see the [next level](advanced.en.md).

## A scenario: a log stream, rollover and prohibitions

The script creates an index template with `data_stream`, creates the stream `logs-app` with the first write, performs a rollover, writes a document with an old date, checks the forbidden operations and deletes a backing index and the stream. The function `errtype` shows the error type of a reply. The results were obtained on OpenSearch 3.10.1:

`ds.sh`:

```bash
#!/usr/bin/env bash
# A data stream: backing indexes, rollover and what is not allowed.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }
errtype() { grep -o '"type":"[a-z_]*"' | head -1; }   # first error type of a reply
curl -s -X DELETE "$OSURL/_data_stream/logs-app" >/dev/null
curl -s -X DELETE "$OSURL/_index_template/logs" >/dev/null

echo "--- a template with data_stream turns the first write into a stream"
call PUT /_index_template/logs '{"index_patterns":["logs-app*"],"data_stream":{},"priority":100,"template":{"settings":{"number_of_shards":1,"number_of_replicas":0}}}'
call POST '/logs-app/_doc?refresh=true&filter_path=_index,result' '{"@timestamp":"2026-11-25T10:00:00Z","msg":"start"}'
call GET '/_data_stream/logs-app?filter_path=data_streams.generation,data_streams.indices.index_name'

echo "--- rollover starts a new backing index; a late document goes to the newest one"
call POST '/logs-app/_rollover?filter_path=old_index,new_index'
call POST '/logs-app/_doc?refresh=true&filter_path=_index' '{"@timestamp":"2020-01-01T00:00:00Z","msg":"late"}'
call GET '/logs-app/_count?filter_path=count'

echo "--- what is refused"
echo -n "no @timestamp:        "; curl -s -X POST "$OSURL/logs-app/_doc" -H "$J" -d '{"msg":"no time"}' | errtype
echo -n "index with an id:     "; curl -s -X PUT "$OSURL/logs-app/_doc/1" -H "$J" -d '{"@timestamp":"2026-11-25T10:00:00Z"}' | errtype
echo -n "create with an id:    "; curl -s -X PUT "$OSURL/logs-app/_create/1?refresh=true&filter_path=result" -H "$J" -d '{"@timestamp":"2026-11-25T10:00:00Z"}'; echo
echo -n "delete by id:         "; curl -s -X DELETE "$OSURL/logs-app/_doc/1" | errtype
echo -n "delete the write index: "; curl -s -X DELETE "$OSURL/.ds-logs-app-000002" | errtype

echo "--- deleting an old backing index is allowed"
call DELETE /.ds-logs-app-000001
call GET '/logs-app/_count?filter_path=count'
echo "--- deleting the stream removes all its indexes"
call DELETE /_data_stream/logs-app
curl -s -o /dev/null -w 'HTTP %{http_code}\n' "$OSURL/.ds-logs-app-000002"
curl -s -X DELETE "$OSURL/_index_template/logs" >/dev/null
```

```text
--- a template with data_stream turns the first write into a stream
{"acknowledged":true}
{"_index":".ds-logs-app-000001","result":"created"}
{"data_streams":[{"indices":[{"index_name":".ds-logs-app-000001"}],"generation":1}]}
--- rollover starts a new backing index; a late document goes to the newest one
{"old_index":".ds-logs-app-000001","new_index":".ds-logs-app-000002"}
{"_index":".ds-logs-app-000002"}
{"count":2}
--- what is refused
no @timestamp:        "type":"mapper_parsing_exception"
index with an id:     "type":"illegal_argument_exception"
create with an id:    {"result":"created"}
delete by id:         "type":"illegal_argument_exception"
delete the write index: "type":"illegal_argument_exception"
--- deleting an old backing index is allowed
{"acknowledged":true}
{"count":2}
--- deleting the stream removes all its indexes
{"acknowledged":true}
HTTP 404
```

### Walkthrough

- A template with `"data_stream": {}` for the names `logs-app*` turns the first write into creating a stream: the document went to the hidden index `.ds-logs-app-000001`, the `generation` is 1.
- `_rollover` created `.ds-logs-app-000002`. The document with the date 2020 went to the **new** index: writes always go to the current write index and not to the one "fitting by time". `_count` over the stream is 2: search goes over all backing indexes.
- Forbidden: a write without `@timestamp` (`mapper_parsing_exception`), `index` with an `_id` (only `create` is allowed), deleting a document by `_id` and deleting the current write index. The stream is meant for appending and not for changing.
- An old backing index can be deleted: `_count` became 2 because the document `start` disappeared and `late` and the document `1` remained.
- `DELETE /_data_stream/logs-app` removes the stream with all its indexes (`.ds-logs-app-000002` — `HTTP 404`).

## When to use what

| Data | Suits | Does not suit, better |
|---|---|---|
| logs, metrics, events — append only | a data stream | one growing index |
| documents change often by `_id` | an ordinary index with an alias | a data stream: `index` and `delete` by `_id` are forbidden |
| cleanup by age | deleting backing indexes (by hand or ISM) | `_delete_by_query` |
| a small volume of logs | one index per month | an index per day: hundreds of tiny shards |
| automatic rollover and deletion | an ISM policy ([advanced theory](advanced.en.md)) | manual commands on a schedule |

Comparison with analogues: [Elasticsearch](../15-elasticsearch/basics.en.md) has a similar mechanism with ILM instead of ISM; in [ClickHouse](../../../clickhouse/overview.en.md) retention by time is handled by TTL and partitions; in [PostgreSQL](../../../postgresql/modules/10-partitioning/basics.en.md) partitioning with dropping partitions serves the same purpose.

## Try it yourself

1. Write a document into the stream with `_create` and an `_id`, then repeat the same `_create`. What does the server answer?
2. Why did the document with the date 2020 not go to the old index?
3. Which command deletes the whole stream?

<details>
<summary>Answers</summary>

1. The first request is `created`, the repeat returns a version conflict `409` (`_create` does not replace an existing document as in [module 01](../01-opensearch-basics/basics.en.md)). Only `create` is allowed for a stream.
2. A write always goes to the current write index (the last backing index); the date of a document does not affect the choice of an index.
3. `DELETE /_data_stream/logs-app`; the template is removed separately (`DELETE /_index_template/logs`).

</details>

## Common beginner mistakes

- Cleaning logs with `_delete_by_query` instead of deleting indices.
- Forgetting `@timestamp` in the log shipper.
- An index per day at low volume: hundreds of tiny shards.

## Summary

- Log data is kept in a series of indexes: old ones are deleted whole and not by documents.
- A data stream is one name over backing indexes; writes go to the last and search over all; a template with `data_stream` and the field `@timestamp` are needed.
- Rollover creates a new write index; the date of a document does not affect the choice of an index.
- In a stream `index` with an `_id`, `delete` by `_id` and deleting the current write index are forbidden; `create` is allowed.
- Rollover and deletion are automated with ISM policies.

**Next:** indexes with text are searched by words. Search by meaning, where a query and a document need not contain the same words, is in [module 09](../09-vector-search/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Indexing: templates, aliases, rollover](../05-indexing-at-scale/basics.en.md)

## Sources

- [Data streams](https://docs.opensearch.org/latest/im-plugin/data-streams/)
