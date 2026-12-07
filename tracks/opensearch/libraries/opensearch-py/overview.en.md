---
title: "opensearch-py"
lang: en
track: opensearch
kind: library
doc: overview
slug: opensearch-py
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# opensearch-py

🌐 [Русский](overview.ru.md) · **English**

> The official OpenSearch client for Python: connecting, documents and search, bulk loading, walking large result sets, the DSL and asyncio.

## In short

`opensearch-py` is a thin wrapper over the REST API: client methods match endpoints, request bodies are plain dictionaries. On top of it there are `helpers` for bulk and scroll, an object DSL and an async client. The examples ran with version 3.2.0 on OpenSearch 3.10.1.

## Key ideas

- One client per application: it holds a connection pool.
- Request bodies are the same JSON as in Dev Tools.
- Do mass writes with `helpers`.
- HTTP errors become exceptions.
- The defaults (10 s timeout, a tiny pool) are worth tuning.

## Minimal example

```python
from opensearchpy import OpenSearch

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])
print(client.search(index="books", body={"query": {"match": {"title": "dune"}}})["hits"]["total"])
```

## When to use and when not

| Task | What to use |
|---|---|
| Ordinary requests | client methods and dictionaries |
| Load many documents | `helpers.bulk` / `streaming_bulk` |
| Export everything | a PIT with `search_after`, or `helpers.scan` |
| Build queries from parts | `Search` from the DSL |
| An asyncio application | `AsyncOpenSearch` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the client, documents, search and errors |
| [2. Advanced theory](advanced.en.md) | bulk and scan helpers, retries, pools, PIT, the DSL and asyncio |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch opensearch-py level 5` |
| 6. Tests | not created yet — `/learn opensearch opensearch-py level 6` |

## Related materials

- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [OpenSearch.Client for .NET](../opensearch-net/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md)
