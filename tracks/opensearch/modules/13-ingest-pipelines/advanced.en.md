---
title: "Ingest pipelines: advanced"
lang: en
track: opensearch
kind: module
doc: advanced
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Ingest pipelines: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Failures, conditions and settings.

## What happens on failure

```python
from opensearchpy.exceptions import RequestError

try:
    client.index(index="logs", body={"message": "garbage"}, params={"pipeline": "access"})
except RequestError as e:
    print(e.status_code, e.info["error"]["type"])
```

```text
400 illegal_argument_exception
```

```python
body = [{"index": {}}, {"message": "10.0.0.1 GET /a 200 1"}, {"index": {}}, {"message": "garbage"}]
r = client.bulk(body=body, index="logs", params={"pipeline": "access"})
print("errors:", r["errors"], [i["index"]["status"] for i in r["items"]])
```

```text
errors: True [201, 400]
```

In a bulk request one failing document does not cancel the rest: check `errors` and the item statuses.

## on_failure

```python
client.ingest.put_pipeline(id="safe", body={"processors": [
    {"grok": {"field": "message", "patterns": ["%{IP:client}"]}}],
    "on_failure": [{"set": {"field": "_index", "value": "logs-failed"}},
                   {"set": {"field": "error", "value": "{{ _ingest.on_failure_message }}"}}]})
r = client.index(index="logs", body={"message": "garbage"}, params={"pipeline": "safe"}, refresh=True)
print(r["_index"])
print(client.search(index="logs-failed")["hits"]["hits"][0]["_source"]["error"][:60])
```

```text
logs-failed
Provided Grok expressions do not match field value: [garbage
```

The document is not lost: it went to a separate index with the reason. `on_failure` can also be set on a single processor, and `ignore_failure: true` simply skips it.

## Conditions and scripts

```console
POST /_ingest/pipeline/_simulate
{
  "pipeline": {
    "processors": [
      {
        "set": {
          "field": "level",
          "value": "error",
          "if": "ctx.status != null && ctx.status >= 500"
        }
      },
      {
        "drop": {
          "if": "ctx.path == '/health'"
        }
      },
      {
        "script": {
          "source": "ctx.slow = ctx.ms > params.limit",
          "params": {
            "limit": 500
          }
        }
      }
    ]
  },
  "docs": [
    {
      "_source": {
        "status": 503,
        "path": "/a",
        "ms": 900
      }
    },
    {
      "_source": {
        "status": 200,
        "path": "/health",
        "ms": 1
      }
    }
  ]
}
```

```json
{
  "docs": [
    {
      "path": "/a",
      "slow": true,
      "level": "error",
      "ms": 900,
      "status": 503
    },
    null
  ]
}
```

`drop` discards the whole document (`null` in the reply). Painless scripts are powerful but costlier than built-in processors.

## A default pipeline

```python
client.indices.create(index="app", body={"settings": {"index.default_pipeline": "access", "number_of_replicas": 0}})
client.index(index="app", body={"message": "10.0.0.9 GET /x 404 3"}, refresh=True)
print(client.search(index="app")["hits"]["hits"][0]["_source"]["status"])
client.index(index="app", body={"message": "raw"}, params={"pipeline": "_none"}, refresh=True)
print(client.count(index="app")["count"])
```

```text
404
2
```

`index.default_pipeline` applies when a request names none; `_none` turns it off. `index.final_pipeline` always runs last and a request cannot disable it.

## Related materials

- [Expert theory](expert.en.md)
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
