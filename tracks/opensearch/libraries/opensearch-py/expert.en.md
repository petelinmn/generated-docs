---
title: "opensearch-py: expert"
lang: en
track: opensearch
kind: library
doc: expert
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# opensearch-py: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The low level, the DSL, asyncio and operations.

## Parameters and raw requests

```python
print(client.transport.perform_request("GET", "/_cat/count/numbers", params={"h": "count"}).strip())
r = client.search(index="numbers", params={"filter_path": "hits.total.value", "request_timeout": 30})
print(r)
```

```text
1200
{'hits': {'total': {'value': 1200}}}
```

`perform_request` covers endpoints without a method. `params` go into the query string; `request_timeout` and `ignore` are handled by the client itself.

## The object DSL

```python
from opensearchpy import Document, Integer, Search, Text


class Book(Document):
    title = Text()
    year = Integer()

    class Index:
        name = "dsl-books"


Book.init(using=client)
Book(title="Emma", year=1815).save(using=client, refresh=True)
Book(title="Ulysses", year=1922).save(using=client, refresh=True)
s = Search(using=client, index="dsl-books").query("match", title="emma").filter("range", year={"lt": 1900})
print(s.to_dict())
print([(h.title, h.year) for h in s.execute()])
```

```text
{'query': {'bool': {'filter': [{'range': {'year': {'lt': 1900}}}], 'must': [{'match': {'title': 'emma'}}]}}}
[('Emma', 1815)]
```

The DSL builds the same JSON: inspect `to_dict()` when a query surprises you. `Document.init` creates the mapping; it cannot change the type of an existing field.

## The async client

It needs an extra: `pip install "opensearch-py[async]"` (installs aiohttp).

```python
import asyncio
from opensearchpy import AsyncOpenSearch
from opensearchpy.helpers import async_bulk


async def main():
    async with AsyncOpenSearch(hosts=[{"host": "localhost", "port": 9200}]) as aclient:
        ok, _ = await async_bulk(aclient, [{"_index": "a", "n": i} for i in range(10)], refresh=True)
        counts = await asyncio.gather(aclient.count(index="a"), aclient.count(index="numbers"))
        print(ok, [c["count"] for c in counts])


asyncio.run(main())
```

```text
10 [10, 1200]
```

`async with` closes the connections. Do not use the synchronous client inside an event loop: it blocks it.

## Clusters, proxies and AWS

| Setting | Purpose |
|---|---|
| `hosts` with several nodes | requests rotate between them, a failing node is set aside for a while |
| `sniff_on_start`, `sniff_on_connection_fail` | discover nodes from the cluster; keep off behind a load balancer |
| `http_compress=True` | compress request bodies |
| `opaque_id` | tag requests for the slow log and tasks API |
| `RequestsHttpConnection`, `AWSV4SignerAuth` | request signing for Amazon OpenSearch Service |
| `client_cert`, `client_key` | client certificate login |

> ⚠️ Check: AWS signing and multi-node behaviour were not run.

## Gotchas

- A new client per request means new connections and TLS handshakes.
- `client.search` without `size` returns only 10 documents.
- `hits.total` may be a lower bound (`relation: gte`) beyond 10,000.
- Do not use recent Elasticsearch clients: they refuse to talk to OpenSearch.
- Do not disable `verify_certs` outside a learning setup.
- `body` and `params` differ: `refresh` is a parameter, not part of the document.

## Interview questions

<details><summary>1. How many clients to create?</summary>

One per application.

→ [basics](basics.en.md#connecting)

</details>

<details><summary>2. Why is a just-written document not found?</summary>

No refresh has happened yet.

→ [basics](basics.en.md#search)

</details>

<details><summary>3. Base class of HTTP errors?</summary>

`TransportError`.

→ [basics](basics.en.md#errors)

</details>

<details><summary>4. Default `helpers.bulk` batch size?</summary>

500 documents.

→ [advanced](advanced.en.md#helpersbulk)

</details>

<details><summary>5. Are successful documents rolled back on `BulkIndexError`?</summary>

No.

→ [advanced](advanced.en.md#bulk-failures)

</details>

<details><summary>6. Why does `parallel_bulk` "do nothing"?</summary>

The result is not consumed.

→ [advanced](advanced.en.md#parallel_bulk)

</details>

<details><summary>7. Why a PIT over scroll for paging?</summary>

A consistent view not tied to one query.

→ [advanced](advanced.en.md#walking-all-documents)

</details>

<details><summary>8. Is a timeout retried by default?</summary>

No.

→ [advanced](advanced.en.md#pool-timeouts-and-retries)

</details>

<details><summary>9. How to see the DSL's JSON?</summary>

`to_dict()`.

→ [expert](expert.en.md#the-object-dsl)

</details>

<details><summary>10. What does `AsyncOpenSearch` need?</summary>

The `async` extra with aiohttp.

→ [expert](expert.en.md#the-async-client)

</details>

<details><summary>11. When not to enable sniffing?</summary>

Behind a load balancer or proxy.

→ [expert](expert.en.md#clusters-proxies-and-aws)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [OpenSearch.Client for .NET](../opensearch-net/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [opensearch-py user guide](https://github.com/opensearch-project/opensearch-py/blob/main/USER_GUIDE.md)
- [Python client](https://docs.opensearch.org/latest/clients/python-low-level/)
- [Point in Time](https://docs.opensearch.org/latest/search-plugins/searching-data/point-in-time/)
