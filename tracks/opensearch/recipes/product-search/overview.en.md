---
title: "Product catalogue search"
lang: en
track: opensearch
kind: recipe
doc: overview
slug: product-search
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, product-search, faceted-search, autocomplete, relevance]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Product catalogue search

🌐 [Русский](overview.ru.md) · **English**

> Searching an online catalogue: relevance by name, filters and facets, typos, synonyms and search-as-you-type.

## In short

The solution has four parts: a mapping with analyzers, a `bool` query (text in `must`, restrictions in `filter`), aggregations for facets and an alias for reindexing without downtime. All examples ran on OpenSearch 3.10.1 with a six-product catalogue.

## Key ideas

- The application talks to an alias, not to an index.
- What affects relevance goes into `must`, what excludes into `filter`.
- Apply synonyms at search time: the list is easier to change without reindexing.
- Put a facet filter into `post_filter`.
- Measure quality on a set of rated queries.

## Minimal example

```python
body = {"query": {"bool": {
    "must": {"multi_match": {"query": "laptop", "fields": ["name^3", "description"]}},
    "filter": [{"term": {"in_stock": True}}]}}}
hits = client.search(index="products", body=body)["hits"]["hits"]
```

## When to use and when not

| Situation | Solution |
|---|---|
| A few thousand products, simple filters | the database full-text search may be enough |
| Relevance, typos, facets | OpenSearch, as here |
| Search by meaning ("something to cut bread") | add hybrid search |
| Stock and prices change every second | check them in the database when displaying |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the mapping, name search, filters and highlighting |
| [2. Advanced theory](advanced.en.md) | synonyms, typos, suggestions, facets and reindexing with no downtime |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch product-search level 5` |
| 6. Tests | not created yet — `/learn opensearch product-search level 6` |

## Related materials

- [02 · Mappings and analysis](../../modules/02-mappings-and-analysis/overview.en.md)
- [03 · Search queries](../../modules/03-search-queries/overview.en.md)
- [06 · Relevance tuning](../../modules/06-relevance-tuning/overview.en.md)
- [Hybrid search](../hybrid-search/overview.en.md)
- [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)
