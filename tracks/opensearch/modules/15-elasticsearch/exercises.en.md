---
title: "Exercises: elasticsearch and how it differs from OpenSearch"
lang: en
track: opensearch
kind: module
doc: exercises
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Exercises: elasticsearch and how it differs from OpenSearch

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A report in ES|QL

**Task:** Create an orders index with `city` (keyword) and `total` (integer), load the six orders from the solution and use ES|QL to get cities whose order sum exceeds 100: city, number of orders, sum, ordered by the sum descending.

**Expected result:**

```text
Bern 2 205
Oslo 2 130
```

<details><summary>Hint</summary>

After `STATS … BY` you can write `WHERE` again: it replaces `HAVING`.

</details>

<details><summary>Solution</summary>

```python
from elasticsearch import Elasticsearch, helpers

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-orders")
es.indices.create(index="demo-orders", mappings={"properties": {
    "city": {"type": "keyword"}, "total": {"type": "integer"}}})
orders = [("Oslo", 60), ("Oslo", 70), ("Riga", 40), ("Riga", 30), ("Bern", 200), ("Bern", 5)]
helpers.bulk(es, [{"_index": "demo-orders", "city": c, "total": t} for c, t in orders],
             refresh=True)

result = es.esql.query(query="""
    FROM demo-orders
    | STATS orders = COUNT(*), revenue = SUM(total) BY city
    | WHERE revenue > 100
    | SORT revenue DESC
    | KEEP city, orders, revenue
    | LIMIT 10
""")
for row in result["values"]:
    print(*row)
```

```text
Bern 2 205
Oslo 2 130
```

The same report in Query DSL is a `terms` aggregation with a nested `sum` and a `bucket_selector`.

</details>

## 2. 🟡 RRF by hand

**Task:** RRF is unavailable on basic. Run two searches on the `text` field ("wireless" and "mouse pad") and fuse the ranks: a document scores the sum of `1 / (60 + rank)`. Print the ids by score descending.

**Expected result:**

```text
3 wireless mouse 0.0323
1 wireless keyboard 0.0164
2 mouse pad 0.0164
```

<details><summary>Hint</summary>

Ranks start at 1. A document missing from one list gets a contribution only from the other.

</details>

<details><summary>Solution</summary>

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-rrf")
texts = {"1": "wireless keyboard", "2": "mouse pad", "3": "wireless mouse", "4": "usb cable"}
for key, text in texts.items():
    es.index(index="demo-rrf", id=key, document={"text": text}, refresh=True)


def rrf(queries, k=60):
    scores = {}
    for query in queries:
        hits = es.search(index="demo-rrf", query={"match": {"text": query}},
                         search_type="dfs_query_then_fetch")["hits"]["hits"]
        for rank, hit in enumerate(hits, 1):
            scores[hit["_id"]] = scores.get(hit["_id"], 0) + 1 / (k + rank)
    return sorted(scores.items(), key=lambda item: (-item[1], item[0]))


for doc_id, score in rrf(["wireless", "mouse pad"]):
    print(doc_id, texts[doc_id], round(score, 4))
```

```text
3 wireless mouse 0.0323
1 wireless keyboard 0.0164
2 mouse pad 0.0164
```

RRF uses ranks only, which is why it can fuse BM25 and vector search: the scales of their scores do not matter.

</details>

## 3. 🔴 Moving from OpenSearch

**Task:** Run OpenSearch on port 9202. Move an index with three documents from it into Elasticsearch keeping the ids, and compare the counts. Use both clients.

**Expected result:**

```text
moved: 3
source: 3 target: 3
{'name': 'cup'}
```

<details><summary>Hint</summary>

Both clients have `helpers`: `scan` reads all documents, `bulk` writes. Create the mapping explicitly.

</details>

<details><summary>Solution</summary>

```python
from elasticsearch import Elasticsearch, helpers as es_helpers
from opensearchpy import OpenSearch, helpers as os_helpers

source = OpenSearch(hosts=["http://localhost:9202"])
target = Elasticsearch("http://localhost:9200")
mappings = {"properties": {"name": {"type": "keyword"}}}

source.indices.delete(index="demo-move", ignore_unavailable=True)
source.indices.create(index="demo-move", body={"mappings": mappings})
for key, name in [("a", "mug"), ("b", "cup"), ("c", "jar")]:
    source.index(index="demo-move", id=key, body={"name": name}, refresh=True)

target.options(ignore_status=404).indices.delete(index="demo-move")
target.indices.create(index="demo-move", mappings=mappings)
actions = ({"_index": "demo-move", "_id": hit["_id"], "_source": hit["_source"]}
           for hit in os_helpers.scan(source, index="demo-move"))
moved, _ = es_helpers.bulk(target, actions, refresh=True)

print("moved:", moved)
print("source:", source.count(index="demo-move")["count"],
      "target:", target.count(index="demo-move")["count"])
print(target.get(index="demo-move", id="b")["_source"])
```

```text
moved: 3
source: 3 target: 3
{'name': 'cup'}
```

For a large index this moves only the history; new writes during the move are handled by dual writing.

</details>
