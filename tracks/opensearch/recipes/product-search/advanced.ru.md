---
title: "Поиск по каталогу товаров: продвинутая теория"
lang: ru
track: opensearch
kind: recipe
doc: advanced
slug: product-search
part: 2
tags: [opensearch, product-search, faceted-search, autocomplete, relevance]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Поиск по каталогу товаров: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Синонимы и формы слов

```python
tokens = lambda text, analyzer: [t["token"] for t in client.indices.analyze(
    index="products", body={"analyzer": analyzer, "text": text})["tokens"]]
print(tokens("Notebooks", "product_index"))
print(tokens("tv", "product_search"))
```

```text
['notebook']
['televis', 'tv']
```

Стемминг сводит `Notebooks` к основе, синонимы расширяют запрос. Список синонимов в настройках индекса меняется только через закрытие индекса или новую версию; для живого обновления есть `updateable` фильтры из файла и API перезагрузки анализаторов.

> ⚠️ Проверить: 

## Опечатки

```python
for text in ("wirelss mouse", "wireles mouse"):
    query = {"multi_match": {"query": text, "fields": ["name^3", "description"]}}
    print(text, "-> plain, any word:", client.count(index="products", body={"query": query})["count"])
    query["multi_match"].update({"fuzziness": "AUTO", "operator": "and"})
    print("fuzzy, all words:", client.count(index="products", body={"query": query})["count"])
print([t["token"] for t in client.indices.analyze(
    index="products", body={"analyzer": "product_search", "text": "wireles"})["tokens"]])
```

```text
wirelss mouse -> plain, any word: 1
fuzzy, all words: 1
wireles mouse -> plain, any word: 1
fuzzy, all words: 0
['wirel']
```

`fuzziness: AUTO` допускает 0, 1 или 2 правки в зависимости от длины слова. `operator: and` требует все слова и не даёт выдаче разрастись. Второй запрос не находит ничего даже с нечёткостью: стеммер сначала обрезал опечатку, и расстояние до слова в индексе стало слишком большим. Для устойчивости к опечаткам добавьте подполе без стемминга и ищите и по нему.

## Подсказки при наборе

```python
r = client.search(index="products", body={"query": {"match": {"name.prefix": {"query": "lap st", "operator": "and"}}}})
print([h["_source"]["name"] for h in r["hits"]["hits"]])
```

```text
['Laptop stand']
```

`edge_ngram` применяется только при индексации; поисковый анализатор обычный, иначе запрос тоже разбился бы на префиксы и совпадал бы почти со всем.

## Фасеты

```python
body = {
    "query": {"bool": {"must": {"multi_match": {"query": "laptop", "fields": ["name^3", "description"]}}}},
    "post_filter": {"term": {"brand": "Acme"}},
    "aggs": {"brands": {"terms": {"field": "brand"}},
             "prices": {"range": {"field": "price", "ranges": [{"to": 100}, {"from": 100, "to": 1000}, {"from": 1000}]}}},
}
r = client.search(index="products", body=body)
print("hits:", [h["_source"]["name"] for h in r["hits"]["hits"]])
print("brands:", [(b["key"], b["doc_count"]) for b in r["aggregations"]["brands"]["buckets"]])
print("prices:", [(b["key"], b["doc_count"]) for b in r["aggregations"]["prices"]["buckets"]])
```

```text
hits: ['Laptop stand', 'Laptop Pro 14']
brands: [('Acme', 2), ('Globex', 1), ('Initech', 1)]
prices: [('*-100.0', 2), ('100.0-1000.0', 1), ('1000.0-*', 1)]
```

`post_filter` отсеивает хиты после агрегаций: пользователь выбрал бренд Acme, но всё ещё видит количество у других брендов.

## Переиндексация без простоя

```python
v1 = client.indices.get(index="products-v1")["products-v1"]
analysis = v1["settings"]["index"]["analysis"]
client.indices.create(index="products-v2", body={
    "settings": {"number_of_replicas": 0, "analysis": analysis}, "mappings": v1["mappings"]})
print(client.reindex(body={"source": {"index": "products-v1"}, "dest": {"index": "products-v2"}},
                     params={"refresh": "true"})["created"])
client.indices.update_aliases(body={"actions": [
    {"remove": {"index": "products-v1", "alias": "products"}},
    {"add": {"index": "products-v2", "alias": "products"}}]})
print(list(client.indices.get_alias(name="products")))
```

```text
6
['products-v2']
```

Переключение алиаса атомарно. Записи, пришедшие во время `_reindex`, в новый индекс не попадут: пишите временно в оба или догоните по метке времени из источника истины.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Отображения и анализ](../../modules/02-mappings-and-analysis/overview.ru.md)
- [03 · Поисковые запросы](../../modules/03-search-queries/overview.ru.md)
- [06 · Настройка релевантности](../../modules/06-relevance-tuning/overview.ru.md)
- [Гибридный поиск](../hybrid-search/overview.ru.md)
- [PostgreSQL: индексы](../../../postgresql/modules/05-indexes/overview.ru.md)

## Источники

- [Multi-match query](https://docs.opensearch.org/latest/query-dsl/full-text/multi-match/)
- [Post filter](https://docs.opensearch.org/latest/search-plugins/searching-data/post-filter/)
- [Synonym graph token filter](https://docs.opensearch.org/latest/analyzers/token-filters/synonym-graph/)
- [Ranking evaluation](https://docs.opensearch.org/latest/api-reference/search-apis/rank-eval/)
