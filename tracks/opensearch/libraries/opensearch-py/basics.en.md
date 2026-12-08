---
title: "opensearch-py: basics"
lang: en
track: opensearch
kind: library
doc: basics
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# opensearch-py: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Connecting, documents, search and errors. Install with `pip install opensearch-py`.

## Connecting

```python
client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}], use_ssl=False)
```

```python
info = client.info()
print(info["version"]["distribution"], info["version"]["number"])
print(client.ping())
```

```text
opensearch 3.10.1
True
```

This is a learning node with security disabled. For a secured cluster:

```python
import os
from opensearchpy import OpenSearch

client = OpenSearch(
    hosts=[{"host": "search.example.internal", "port": 9200}],
    http_auth=(os.environ["OPENSEARCH_USER"], os.environ["OPENSEARCH_PASSWORD"]),
    use_ssl=True,
    verify_certs=True,
    ca_certs="ca.pem",
)
```

## Documents

```python
client.indices.create(index="books", body={"mappings": {"properties": {
    "title": {"type": "text"}, "year": {"type": "integer"}}}})
r = client.index(index="books", id="1", body={"title": "Dune", "year": 1965})
print(r["result"])
print(client.get(index="books", id="1")["_source"])
print(client.update(index="books", id="1", body={"doc": {"year": 1966}})["result"])
print(client.exists(index="books", id="1"), client.exists(index="books", id="2"))
```

```text
created
{'title': 'Dune', 'year': 1965}
updated
True False
```

## Search

```python
client.index(index="books", id="2", body={"title": "Dune Messiah", "year": 1969}, refresh=True)
r = client.search(index="books", body={"query": {"match": {"title": "dune"}}, "sort": [{"year": "asc"}]})
print(r["hits"]["total"]["value"], [h["_source"]["title"] for h in r["hits"]["hits"]])
```

```text
2 ['Dune', 'Dune Messiah']
```

`refresh=True` makes a write searchable at once. Do not set it on every write in production code: it is expensive.

## Errors

```python
from opensearchpy import exceptions

for call in (lambda: client.get(index="books", id="404"),
             lambda: client.search(index="books", body={"query": {"nope": {}}}),
             lambda: client.create(index="books", id="1", body={"title": "x"})):
    try:
        call()
    except exceptions.TransportError as e:
        print(type(e).__name__, e.status_code)

print(client.get(index="books", id="404", params={"ignore": 404})["found"])
```

```text
NotFoundError 404
RequestError 400
ConflictError 409
False
```

All of them derive from `TransportError`. The `ignore` parameter turns an expected status into an ordinary reply.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [OpenSearch.Client for .NET](../opensearch-net/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [opensearch-py user guide](https://github.com/opensearch-project/opensearch-py/blob/main/USER_GUIDE.md)
- [Python client](https://docs.opensearch.org/latest/clients/python-low-level/)
- [Point in Time](https://docs.opensearch.org/latest/search-plugins/searching-data/point-in-time/)
