---
title: "Elasticsearch и отличия от OpenSearch"
lang: ru
track: opensearch
kind: module
doc: overview
slug: 15-elasticsearch
part: 3
levels: [1, 2, 3, 4]
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Elasticsearch и отличия от OpenSearch

🌐 **Русский** · [English](overview.en.md)

## Коротко

Elasticsearch — поисковый и аналитический движок на Lucene, от версии 7.10.2 которого произошёл OpenSearch. Модель данных, Query DSL и агрегации у них во многом общие, поэтому знания из предыдущих модулей переносятся. Но с момента разделения (2021) проекты развиваются отдельно: отличаются клиенты, API жизненного цикла, векторный поиск, язык запросов, безопасность и лицензии. Модуль показывает, что совпадает, что нет и что в Elasticsearch требует платной подписки. Все примеры и различия проверены на Elasticsearch 9.6.0 и OpenSearch 3.10.1.

## Ключевые идеи

- Документы, индексы, отображения, анализаторы, `bool`-запросы и агрегации работают одинаково.
- Клиенты не взаимозаменяемы: клиент Elasticsearch отказывается работать с OpenSearch.
- ES|QL — конвейерный язык запросов Elasticsearch; в OpenSearch есть свои PPL и SQL.
- Векторы: `dense_vector` и параметр `knn` вместо `knn_vector` и запроса `knn`.
- Жизненный цикл: ILM и data stream lifecycle вместо ISM.
- Часть функций (RRF, `semantic_text`, права на документы и поля) на лицензии basic недоступна.

## Минимальный пример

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

result = es.esql.query(query="""
    FROM demo-products
    | STATS products = COUNT(*), avg_price = AVG(price) BY brand
    | SORT brand
    | LIMIT 10
""")
print([column["name"] for column in result["columns"]])
for row in result["values"]:
    print(row)
```

```text
['products', 'avg_price', 'brand']
[2, 15.0, 'acme']
[1, 45.0, 'globex']
```

## Когда применять, а когда нет

- ✅ Elasticsearch — если нужны ES|QL, Kibana и решения Elastic или управляемый Elastic Cloud.
- ✅ OpenSearch — если важны лицензия Apache 2.0 и бесплатные функции безопасности и гибридного поиска.
- ❌ Не переносить код и настройки между ними вслепую: часть запросов вернёт ошибку, часть — другой результат.
- ❌ Не использовать ни один из них как единственное хранилище с транзакциями.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск, клиент, первые запросы, что общее |
| [2. Продвинутая теория](advanced.ru.md) | ES\|QL, data streams, жизненный цикл, векторы, безопасность |
| [3. Экспертная теория](expert.ru.md) | справочник различий, внутреннее устройство, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn opensearch 15-elasticsearch level 5` |
| 6. Тесты | ещё не создан — `/learn opensearch 15-elasticsearch level 6` |

## Связанные материалы

- Пререквизиты: [Основы OpenSearch](../01-opensearch-basics/overview.ru.md), [поисковые запросы](../03-search-queries/overview.ru.md)
- Дальше: [дорожная карта трека](../../overview.ru.md)
- [Агрегации](../04-aggregations/overview.ru.md), [векторный поиск](../09-vector-search/overview.ru.md), [жизненный цикл индексов](../08-index-lifecycle/overview.ru.md)
- [Обзор трека ClickHouse](../../../clickhouse/overview.ru.md) — аналитика по колонкам для тех же логов
