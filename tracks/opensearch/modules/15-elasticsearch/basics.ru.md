---
title: "Elasticsearch и отличия от OpenSearch: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Elasticsearch и отличия от OpenSearch: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы OpenSearch](../01-opensearch-basics/basics.ru.md), Python, Docker · **Время:** ~1 ч

## Откуда два проекта

В 2021 году, начиная с версии 7.11, Elastic перевела Elasticsearch и Kibana с Apache 2.0 на двойную лицензию SSPL / Elastic License. В ответ AWS создала ответвление от 7.10.2 — OpenSearch под Apache 2.0. В 2024 году Elastic добавила для исходного кода третий вариант — AGPLv3; готовая сборка по-прежнему распространяется под Elastic License 2.0.

| | Elasticsearch | OpenSearch |
|---|---|---|
| Визуализация | Kibana | OpenSearch Dashboards |
| Лицензия кода | AGPLv3, SSPL или ELv2 на выбор | Apache 2.0 |
| Платные функции | есть (уровни подписки) | нет |
| Клиент Python | `elasticsearch` | `opensearch-py` |

## Запуск и клиент

Узел для опытов — отдельный контейнер. Аутентификация отключена, поэтому порт открыт только на `127.0.0.1`.

```bash
docker run -d --name elasticsearch -p 127.0.0.1:9200:9200 \
  -e discovery.type=single-node -e xpack.security.enabled=false \
  -e "ES_JAVA_OPTS=-Xms512m -Xmx512m" \
  docker.elastic.co/elasticsearch/elasticsearch:9.6.0
pip install "elasticsearch>=9.6,<10"
```

Клиент 9.x передаёт параметры запроса именованными аргументами, а не одним словарём `body`.

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")

info = es.info()
print(info["version"]["number"], "Lucene", info["version"]["lucene_version"])
print(es.license.get()["license"]["type"])
```

```text
9.6.0 Lucene 10.5.2
basic
```

Лицензия `basic` — бесплатная, она действует по умолчанию.

## Документы и поиск

Всё знакомо по [основам](../01-opensearch-basics/basics.ru.md): отображение с `text` и `keyword`, `match`, фильтры в `bool`, `refresh`.

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-products")
es.indices.create(index="demo-products", mappings={"properties": {
    "name": {"type": "text"}, "brand": {"type": "keyword"}, "price": {"type": "integer"}}})
for i, (name, brand, price) in enumerate([("wireless mouse", "acme", 20),
                                          ("wired mouse", "acme", 10),
                                          ("wireless keyboard", "globex", 45)], 1):
    es.index(index="demo-products", id=str(i), refresh=True,
             document={"name": name, "brand": brand, "price": price})

hits = es.search(index="demo-products", query={"bool": {
    "must": {"match": {"name": "wireless mouse"}},
    "filter": {"range": {"price": {"lte": 30}}},
}})["hits"]["hits"]
for hit in hits:
    print(hit["_source"]["name"], round(hit["_score"], 3))
```

```text
wireless mouse 0.94
wired mouse 0.47
```

Агрегации записываются так же, как в [модуле об агрегациях](../04-aggregations/basics.ru.md):

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-products")
es.indices.create(index="demo-products", mappings={"properties": {
    "name": {"type": "text"}, "brand": {"type": "keyword"}, "price": {"type": "integer"}}})
for i, (name, brand, price) in enumerate([("wireless mouse", "acme", 20),
                                          ("wired mouse", "acme", 10),
                                          ("wireless keyboard", "globex", 45)], 1):
    es.index(index="demo-products", id=str(i), refresh=True,
             document={"name": name, "brand": brand, "price": price})

response = es.search(index="demo-products", size=0, aggs={
    "brands": {"terms": {"field": "brand"},
               "aggs": {"avg_price": {"avg": {"field": "price"}}}}})
for bucket in response["aggregations"]["brands"]["buckets"]:
    print(bucket["key"], bucket["doc_count"], bucket["avg_price"]["value"])
```

```text
acme 2 15.0
globex 1 45.0
```

## Массовая загрузка

Вспомогательная функция `helpers.bulk` разбивает поток действий на запросы `_bulk`. Ошибки отдельных документов нужно проверять: при `raise_on_error=False` они возвращаются списком.

```python
from elasticsearch import Elasticsearch, helpers

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-bulk")
es.indices.create(index="demo-bulk", mappings={"properties": {"n": {"type": "integer"}}})
actions = [{"_index": "demo-bulk", "_id": "1", "n": 1},
           {"_index": "demo-bulk", "_id": "2", "n": "not a number"},
           {"_op_type": "create", "_index": "demo-bulk", "_id": "1", "n": 3}]
ok, errors = helpers.bulk(es, actions, raise_on_error=False, refresh=True)
print("ok:", ok)
for item in errors:
    (operation, result), = item.items()
    print(operation, result["status"], result["error"]["type"])
```

```text
ok: 1
index 400 document_parsing_exception
create 409 version_conflict_engine_exception
```

## Ошибки новичка

- Брать пример для OpenSearch (или старый для Elasticsearch с `body=` и типами документов) и ждать, что он сработает.
- Оставить `xpack.security.enabled=false` на узле, доступном по сети.
- Ставить клиент новее сервера на основную версию.
- Не смотреть на ошибки внутри ответа `_bulk`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Поисковые запросы OpenSearch](../03-search-queries/basics.ru.md)

## Источники

- [Elastic: Install Elasticsearch with Docker](https://www.elastic.co/docs/deploy-manage/deploy/self-managed/install-elasticsearch-docker-basic)
- [Elastic: Python client](https://www.elastic.co/docs/reference/elasticsearch/clients/python)
- [Elastic: licensing FAQ](https://www.elastic.co/pricing/faq/licensing)
