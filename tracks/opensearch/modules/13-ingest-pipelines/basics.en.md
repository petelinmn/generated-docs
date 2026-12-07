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
updated: 2026-12-07
---

# Ingest pipelines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A pipeline for lines of the form "IP method path status milliseconds".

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
