---
title: "Ingest pipelines: basics"
lang: en
track: opensearch
kind: module
doc: basics
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-24
---

# Ingest pipelines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 05](../05-indexing-at-scale/basics.en.md) data was loaded in batches already in the needed form. Real logs come as lines like `10.0.0.7 POST /api/orders 500 840` and before writing, fields must be extracted from them, types converted and service values added. An ingest pipeline serves for this. By the end of the module the reader can:

- create a pipeline of the processors `grok`, `lowercase`, `set`, `remove`;
- check a pipeline on samples without writing (`_simulate`);
- write documents through a pipeline with the parameter `pipeline`;
- handle parsing errors through `on_failure`;
- understand how an ingest pipeline differs from data collection by an external agent.

## The model: an assembly line

An **ingest pipeline** is a sequence of **processors** that transform a document on the node before it is written to an index. An analogy: an assembly line in a warehouse: a parcel passes stations — unpacking, labelling, weighing — and only then lands on a shelf. **Grok** is a processor that cuts named fields out of a string by a pattern (`%{IP:client}`). If a station fails (a line did not match) the document is by default rejected as a whole and `on_failure` allows marking the error and keeping the document.

```mermaid
flowchart LR
  L["10.0.0.7 POST /api/orders 500 840"] --> G[grok: client, method, path, status, ms]
  G --> LC[lowercase: method]
  LC --> S["set: env = dev"]
  S --> R[remove: message]
  R --> IDX[(index logs)]
  G -.->|no match| F["error 400 or on_failure"]
```

## Creating a pipeline

```console
PUT /_ingest/pipeline/access
{
  "description": "parse access lines",
  "processors": [
    {
      "grok": {
        "field": "message",
        "patterns": [
          "%{IP:client} %{WORD:method} %{URIPATH:path} %{NUMBER:status:int} %{NUMBER:ms:int}"
        ]
      }
    },
    {
      "lowercase": {
        "field": "method"
      }
    },
    {
      "set": {
        "field": "env",
        "value": "dev"
      }
    },
    {
      "remove": {
        "field": "message"
      }
    }
  ]
}
```

```json
{
  "acknowledged": true
}
```

## Testing with simulate

```console
POST /_ingest/pipeline/access/_simulate
{
  "docs": [
    {
      "_source": {
        "message": "10.0.0.5 GET /api/items 200 12"
      }
    },
    {
      "_source": {
        "message": "garbage"
      }
    }
  ]
}
```

```json
{
  "docs": [
    {
      "_source": {
        "path": "/api/items",
        "method": "get",
        "ms": 12,
        "client": "10.0.0.5",
        "env": "dev",
        "status": 200
      }
    },
    {
      "error": "illegal_argument_exception",
      "reason": "Provided Grok expressions do not match field value: [garbage]"
    }
  ]
}
```

The second document does not match the grok pattern — the error shows before any data is written.

## Using it

```python
client.index(index="logs", body={"message": "10.0.0.7 POST /api/orders 500 840"}, params={"pipeline": "access"}, refresh=True)
doc = client.search(index="logs")["hits"]["hits"][0]["_source"]
print(sorted(doc.items()))
```

```text
[('client', '10.0.0.7'), ('env', 'dev'), ('method', 'post'), ('ms', 840), ('path', '/api/orders'), ('status', 500)]
```

`status` and `ms` became numbers thanks to `:int` in the pattern, and the raw line was removed.

## A scenario: parsing access log lines

The script creates the pipeline `access`, checks it through `_simulate` on a correct and a broken line, writes a document through the parameter `pipeline`, shows a rejection of an unrecognized line and the pipeline `access-safe` with `on_failure`. Only the needed fields are left in the `_simulate` reply. The results were obtained on OpenSearch 3.10.1:

`ing.sh`:

```bash
#!/usr/bin/env bash
# An ingest pipeline: grok, lowercase, set, remove; simulate first, then use it.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }
call DELETE /logs >/dev/null; call DELETE /_ingest/pipeline/access >/dev/null

echo "--- create the pipeline"
call PUT /_ingest/pipeline/access '{"description":"parse access lines","processors":[
  {"grok":{"field":"message","patterns":["%{IP:client} %{WORD:method} %{URIPATH:path} %{NUMBER:status:int} %{NUMBER:ms:int}"]}},
  {"lowercase":{"field":"method"}},
  {"set":{"field":"env","value":"dev"}},
  {"remove":{"field":"message"}}]}'

echo "--- simulate: a good line and a broken one"
call POST '/_ingest/pipeline/access/_simulate?filter_path=docs.doc._source,docs.error.reason' '{"docs":[{"_source":{"message":"10.0.0.5 GET /api/items 200 12"}},{"_source":{"message":"garbage"}}]}'

echo "--- index through the pipeline"
call PUT '/logs/_doc/1?pipeline=access&refresh=true&filter_path=result' '{"message":"10.0.0.7 POST /api/orders 500 840"}'
call GET '/logs/_doc/1?filter_path=_source'
echo "--- a broken line is rejected, nothing is written"
curl -s -o /dev/null -w 'HTTP %{http_code}\n' -X PUT "$OSURL/logs/_doc/2?pipeline=access" -H "$J" -d '{"message":"garbage"}'
call GET '/logs/_count?filter_path=count'

echo "--- on_failure: keep the document and mark the error"
call PUT /_ingest/pipeline/access-safe '{"processors":[
  {"grok":{"field":"message","patterns":["%{IP:client} %{WORD:method} %{URIPATH:path} %{NUMBER:status:int} %{NUMBER:ms:int}"],
           "on_failure":[{"set":{"field":"parse_error","value":"{{_ingest.on_failure_message}}"}}]}}]}'
call PUT '/logs/_doc/3?pipeline=access-safe&refresh=true&filter_path=result' '{"message":"garbage"}'
call GET '/logs/_doc/3?filter_path=_source'
call DELETE /logs >/dev/null; call DELETE /_ingest/pipeline/access >/dev/null; call DELETE /_ingest/pipeline/access-safe >/dev/null
```

```text
--- create the pipeline
{"acknowledged":true}
--- simulate: a good line and a broken one
{"docs":[{"doc":{"_source":{"path":"/api/items","method":"get","ms":12,"client":"10.0.0.5","env":"dev","status":200}}},{"error":{"reason":"Provided Grok expressions do not match field value: [garbage]"}}]}
--- index through the pipeline
{"result":"created"}
{"_source":{"path":"/api/orders","method":"post","ms":840,"client":"10.0.0.7","env":"dev","status":500}}
--- a broken line is rejected, nothing is written
HTTP 400
{"count":1}
--- on_failure: keep the document and mark the error
{"acknowledged":true}
{"result":"created"}
{"_source":{"message":"garbage","parse_error":"Provided Grok expressions do not match field value: [garbage]"}}
```

### Walkthrough

- A pipeline of four processors: `grok` cut out `client`, `method`, `path`, `status`, `ms`; `lowercase` lowered the method; `set` added `env: dev`; `remove` removed the original string `message`.
- `_simulate` checked the pipeline without writing: the first line is parsed (`status` and `ms` became numbers thanks to `:int`) and on the second there is the error "Provided Grok expressions do not match field value: [garbage]". The error is visible before writing data.
- Through the parameter `pipeline` the document is written already processed: the index has no `message` and `method` is `post`.
- The broken line with `pipeline=access` was rejected as a whole (`HTTP 400`) so `_count` stayed 1.
- In the pipeline `access-safe` the error was caught by an `on_failure` block: the document is saved with the original `message` and a field `parse_error` with the error text (`{{_ingest.on_failure_message}}`). Such documents are later found by searching `parse_error` and examined.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| simple processing on write: parsing a line, renaming, a type | an ingest pipeline | processing in each application in its own way |
| processing must be checked in advance | `_simulate` | writing trial documents into a working index |
| documents must not be lost due to a parsing error | `on_failure` with an error field | a pipeline without error handling |
| heavy transformation, buffering, several sources | an external collector (Data Prepper, Logstash; see [advanced theory](advanced.en.md)) | heavy load on data nodes |
| delivery of events with guarantees | a queue ([Kafka](../../../kafka/overview.en.md)) before the index | writing directly from an application |

Comparison with analogues: [Elasticsearch](../15-elasticsearch/basics.en.md) has the same ingest pipelines and grok; in [ClickHouse](../../../clickhouse/overview.en.md) transformation is done in materialized views and in [PostgreSQL](../../../postgresql/overview.en.md) in triggers or on loading (`COPY` + SQL). A ready log collection chain is described in the recipe [Log analytics](../../recipes/log-analytics/overview.en.md).

## Try it yourself

1. Remove `remove` from the pipeline and write a document. What changes in `_source`?
2. Write the line `10.0.0.7 POST /api/orders 500` (without the time) through `access`. What happens?
3. How is `_simulate` more useful than a trial write?

<details>
<summary>Answers</summary>

1. The original string `message` stays in the document next to the parsed fields.
2. The pattern does not match and the document is rejected with `HTTP 400` and the text `Provided Grok expressions do not match field value` as for the string `garbage`.
3. `_simulate` writes no data and shows the result of each document including errors so a pipeline is debugged without garbage in the index.

</details>

## Summary

- An ingest pipeline is a sequence of processors executed on the node before a document is written.
- `grok` cuts fields by a pattern, `:int` converts the type; `lowercase`, `set`, `remove` complement.
- `_simulate` checks a pipeline on samples without writing and `?pipeline=` connects it on writing.
- An unrecognized line is rejected as a whole by default; `on_failure` saves the document with a description of the error.
- Heavy processing and several sources are moved to an external collector.

**Next:** OpenSearch rarely lives alone: more often it is run in Kubernetes. How this is done and what to consider — in [module 14](../14-kubernetes/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [08 · Index lifecycle](../../modules/08-index-lifecycle/overview.en.md)
- [02 · Mappings and analysis](../../modules/02-mappings-and-analysis/overview.en.md)
- [Log analytics](../../recipes/log-analytics/overview.en.md)

## Sources

- [Ingest pipelines](https://docs.opensearch.org/latest/ingest-pipelines/)
- [Ingest processors](https://docs.opensearch.org/latest/ingest-pipelines/processors/index-processors/)
- [Handling pipeline failures](https://docs.opensearch.org/latest/ingest-pipelines/pipeline-failures/)
- [Search pipelines](https://docs.opensearch.org/latest/search-plugins/search-pipelines/index/)
- [Data Prepper](https://docs.opensearch.org/latest/data-prepper/)
