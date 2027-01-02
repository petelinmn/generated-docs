---
title: "Ingest pipelines"
lang: en
track: opensearch
kind: module
doc: overview
slug: 13-ingest-pipelines
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Ingest pipelines

🌐 [Русский](overview.ru.md) · **English**

> Transforming documents before indexing: parsing lines, enriching, filtering — with OpenSearch itself and Data Prepper.

## In short

An ingest pipeline is a list of processors the node applies to a document before writing it. It is tested with `_simulate`, chosen by a request parameter or an index setting, and handles errors with `on_failure`. For heavy processing and ingestion from external sources there is a separate service, Data Prepper. The ingest and search pipeline examples ran on OpenSearch 3.10.1; Data Prepper was not run.

## Key ideas

- Processors run in order.
- Test a pipeline before writing data.
- A processor failure rejects the document unless handled.
- An index can set a default pipeline.
- Heavy parsing loads the cluster nodes.

## Minimal example

```console
PUT /_ingest/pipeline/env
{"processors": [{"set": {"field": "env", "value": "dev"}}]}
```

## When to use and when not

| Task | Tool |
|---|---|
| Parse a line, add a field | an ingest pipeline |
| Buffering, many sources and sinks | Data Prepper or Kafka with a processor |
| Alter a search request or response | a search pipeline |
| Recompute existing documents | `_reindex` or `_update_by_query` with a pipeline |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a pipeline and processors, simulate |
| [2. Advanced theory](advanced.en.md) | conditions, failures, defaults, search pipelines and Data Prepper |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch 13-ingest-pipelines level 5` |
| 6. Tests | not created yet — `/learn opensearch 13-ingest-pipelines level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [08 · Index lifecycle](../../modules/08-index-lifecycle/overview.en.md)
- [02 · Mappings and analysis](../../modules/02-mappings-and-analysis/overview.en.md)
- [Recipe: log analytics](../../recipes/log-analytics/overview.en.md)
