---
title: "Упражнения: Поиск по каталогу товаров"
lang: ru
track: opensearch
kind: recipe
doc: exercises
slug: product-search
part: 2
tags: [opensearch, product-search, faceted-search, autocomplete, relevance]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Упражнения: Поиск по каталогу товаров

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Фильтр по бренду

**Задача:** найдите товары бренда Initech дешевле 22.

**Ожидаемый результат:** `['Laptop sleeve']`.

<details><summary>Подсказка</summary>

два условия в `filter`.

</details>

<details><summary>Решение</summary>

```python
r = client.search(index="products", body={"query": {"bool": {"filter": [
    {"term": {"brand": "Initech"}}, {"range": {"price": {"lt": 22}}}]}}})
print([h["_source"]["name"] for h in r["hits"]["hits"]])
```

```text
['Laptop sleeve']
```

</details>

## 2. Средняя цена по категории

**Задача:** выведите среднюю цену в каждой категории.

**Ожидаемый результат:** три категории.

<details><summary>Подсказка</summary>

`terms` с вложенной `avg`.

</details>

<details><summary>Решение</summary>

```python
r = client.search(index="products", body={"size": 0, "aggs": {"c": {
    "terms": {"field": "category", "order": {"_key": "asc"}},
    "aggs": {"p": {"avg": {"field": "price"}}}}}})
for b in r["aggregations"]["c"]["buckets"]:
    print(b["key"], round(b["p"]["value"], 2))
```

```text
accessories 27.67
computers 1199.0
tv 599.0
```

</details>

## 3. Распроданные в конце

**Задача:** отсортируйте аксессуары так, чтобы имеющиеся в наличии шли первыми, затем по цене.

**Ожидаемый результат:** мышь последняя.

<details><summary>Подсказка</summary>

сортировка по двум полям.

</details>

<details><summary>Решение</summary>

```python
r = client.search(index="products", body={"query": {"term": {"category": "accessories"}},
                                          "sort": [{"in_stock": "desc"}, {"price": "asc"}]})
print([h["_source"]["name"] for h in r["hits"]["hits"]])
```

```text
['Laptop sleeve', 'Laptop stand', 'Wireless mouse']
```

</details>
