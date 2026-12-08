---
title: "Упражнения: elasticsearch и отличия от OpenSearch"
lang: ru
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

# Упражнения: elasticsearch и отличия от OpenSearch

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Отчёт на ES|QL

**Задача:** Создай индекс заказов с полями `city` (keyword) и `total` (integer), загрузи шесть заказов из решения и получи ES|QL-запросом города с суммой заказов больше 100: город, число заказов, сумма — по убыванию суммы.

**Ожидаемый результат:**

```text
Bern 2 205
Oslo 2 130
```

<details><summary>Подсказка</summary>

После `STATS … BY` можно снова писать `WHERE` — так заменяется `HAVING`.

</details>

<details><summary>Решение</summary>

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

Тот же отчёт на Query DSL — агрегация `terms` с вложенной `sum` и `bucket_selector`.

</details>

## 2. 🟡 RRF своими руками

**Задача:** RRF на basic недоступен. Выполни два поиска по полю `text` («wireless» и «mouse pad») и объедини ранги: оценка документа — сумма `1 / (60 + ранг)`. Выведи идентификаторы по убыванию оценки.

**Ожидаемый результат:**

```text
3 wireless mouse 0.0323
1 wireless keyboard 0.0164
2 mouse pad 0.0164
```

<details><summary>Подсказка</summary>

Ранг начинается с 1. Документ, которого нет в одном из списков, получает вклад только из другого.

</details>

<details><summary>Решение</summary>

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

RRF использует только ранги, поэтому годится для объединения BM25 и векторного поиска: масштабы их оценок не важны.

</details>

## 3. 🔴 Перенос из OpenSearch

**Задача:** Запусти OpenSearch на порту 9202. Перенеси из него индекс с тремя документами в Elasticsearch, сохранив идентификаторы, и сверь количество. Используй оба клиента.

**Ожидаемый результат:**

```text
moved: 3
source: 3 target: 3
{'name': 'cup'}
```

<details><summary>Подсказка</summary>

У обоих клиентов есть `helpers`: `scan` читает все документы, `bulk` пишет. Отображение создай явно.

</details>

<details><summary>Решение</summary>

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

Для большого индекса так переносят только историю; новые записи во время переноса идут двойной записью.

</details>
