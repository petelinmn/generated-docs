---
title: "opensearch-py: advanced"
lang: en
track: opensearch
kind: library
doc: advanced
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# opensearch-py: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Bulk writes, walking result sets and connection settings.

## helpers.bulk

```python
actions = ({"_index": "numbers", "_id": i, "n": i} for i in range(1200))
ok, errors = helpers.bulk(client, actions, chunk_size=500, refresh=True)
print(ok, errors)
print(client.count(index="numbers")["count"])
```

```text
1200 []
1200
```

A generator avoids holding all documents in memory: the helper cuts the stream into batches by `chunk_size` (500 by default) and `max_chunk_bytes` (100 MiB).

## Bulk failures

```python
client.indices.create(index="typed", body={"mappings": {"properties": {"n": {"type": "integer"}}}})
docs = [{"_index": "typed", "n": 1}, {"_index": "typed", "n": "abc"}]
try:
    helpers.bulk(client, docs)
except helpers.BulkIndexError as e:
    print("raised:", len(e.errors), e.errors[0]["index"]["error"]["type"])

for ok, item in helpers.streaming_bulk(client, docs, raise_on_error=False):
    print(ok, item["index"]["status"])
```

```text
raised: 1 mapper_parsing_exception
True 201
False 400
```

`bulk` raises `BulkIndexError` by default, but the successful documents are already written by then. Reloading without explicit `_id`s creates duplicates — set identifiers. `streaming_bulk`'s `max_retries` (0 by default) retries documents rejected with status 429.

## parallel_bulk

```python
actions = ({"_index": "par", "n": i} for i in range(3000))
results = helpers.parallel_bulk(client, actions, thread_count=4, chunk_size=500)
print(sum(ok for ok, _ in results))

lazy = helpers.parallel_bulk(client, [{"_index": "never", "n": 1}])
print(client.indices.exists(index="never"))
```

```text
3000
False
```

`parallel_bulk` is lazy: nothing is sent until the result is consumed (the `never` index never appeared). A common cause of "missing" data.

## Walking all documents

```python
found = helpers.scan(client, index="numbers", query={"query": {"range": {"n": {"lt": 2500}}}}, size=500)
print(sum(1 for _ in found))
```

```text
1200
```

`helpers.scan` uses scroll. For sorted paging a PIT is preferable:

```python
pit = client.create_pit(index="numbers", params={"keep_alive": "1m"})["pit_id"]
after, seen = None, 0
while True:
    body = {"size": 500, "pit": {"id": pit, "keep_alive": "1m"}, "sort": [{"n": "asc"}]}
    if after:
        body["search_after"] = after
    hits = client.search(body=body)["hits"]["hits"]
    if not hits:
        break
    seen += len(hits)
    after = hits[-1]["sort"]
    print(len(hits), "up to", after[0])
print(seen)
client.delete_pit(body={"pit_id": [pit]})
```

```text
500 up to 499
500 up to 999
200 up to 1199
1200
```

The sort must order documents unambiguously; with repeated values add a second field. Close the PIT.

## Pool, timeouts and retries

```python
def maxsize(**kwargs):
    c = OpenSearch(hosts=[{"host": "localhost", "port": 9200}], **kwargs)
    conn = c.transport.get_connection()
    return conn.pool.pool.maxsize, conn.timeout, c.transport.max_retries, c.transport.retry_on_timeout


print(maxsize())
print(maxsize(pool_maxsize=20, timeout=30, max_retries=5, retry_on_timeout=True))
```

```text
(1, 10, 3, False)
(20, 30, 5, True)
```

Defaults: one pooled connection per node, a 10 second timeout, 3 retries on statuses 502, 503, 504 and connection errors, but not on timeouts. In a threaded application raise `pool_maxsize`. Retrying on timeout may apply a non-idempotent write twice.

## Related materials

- [Expert theory](expert.en.md)
- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [OpenSearch.Client for .NET](../opensearch-net/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [opensearch-py user guide](https://github.com/opensearch-project/opensearch-py/blob/main/USER_GUIDE.md)
- [Python client](https://docs.opensearch.org/latest/clients/python-low-level/)
- [Point in Time](https://docs.opensearch.org/latest/search-plugins/searching-data/point-in-time/)
