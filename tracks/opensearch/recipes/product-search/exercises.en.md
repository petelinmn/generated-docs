---
title: "Exercises: Product catalogue search"
lang: en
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

# Exercises: Product catalogue search

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A brand filter

**Task:** find Initech products under 22.

**Expected result:** `['Laptop sleeve']`.

<details><summary>Hint</summary>

two clauses in `filter`.

</details>

<details><summary>Solution</summary>

```python
r = client.search(index="products", body={"query": {"bool": {"filter": [
    {"term": {"brand": "Initech"}}, {"range": {"price": {"lt": 22}}}]}}})
print([h["_source"]["name"] for h in r["hits"]["hits"]])
```

```text
['Laptop sleeve']
```

</details>

## 2. Average price per category

**Task:** print the average price in each category.

**Expected result:** three categories.

<details><summary>Hint</summary>

`terms` with a nested `avg`.

</details>

<details><summary>Solution</summary>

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

## 3. Sold-out last

**Task:** sort accessories with in-stock first, then by price.

**Expected result:** the mouse is last.

<details><summary>Hint</summary>

a two-key sort.

</details>

<details><summary>Solution</summary>

```python
r = client.search(index="products", body={"query": {"term": {"category": "accessories"}},
                                          "sort": [{"in_stock": "desc"}, {"price": "asc"}]})
print([h["_source"]["name"] for h in r["hits"]["hits"]])
```

```text
['Laptop sleeve', 'Laptop stand', 'Wireless mouse']
```

</details>
