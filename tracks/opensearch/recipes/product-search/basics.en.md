---
title: "Product catalogue search: basics"
lang: en
track: opensearch
kind: recipe
doc: basics
slug: product-search
part: 2
tags: [opensearch, product-search, faceted-search, autocomplete, relevance]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Product catalogue search: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A minimal working solution. The `client` and `helpers` come from [opensearch-py](../../libraries/opensearch-py/overview.en.md).

## The index

```python
client.indices.create(index="products-v1", body={
    "settings": {"number_of_shards": 1, "number_of_replicas": 0, "analysis": {
        "filter": {
            "shop_synonyms": {"type": "synonym_graph", "synonyms": ["laptop, notebook", "tv, television"]},
            "autocomplete_edges": {"type": "edge_ngram", "min_gram": 2, "max_gram": 15},
            "english_stem": {"type": "stemmer", "language": "english"}},
        "analyzer": {
            "product_index": {"tokenizer": "standard", "filter": ["lowercase", "english_stem"]},
            "product_search": {"tokenizer": "standard", "filter": ["lowercase", "shop_synonyms", "english_stem"]},
            "autocomplete": {"tokenizer": "standard", "filter": ["lowercase", "autocomplete_edges"]}}}},
    "mappings": {"dynamic": "strict", "properties": {
        "name": {"type": "text", "analyzer": "product_index", "search_analyzer": "product_search",
                 "fields": {"prefix": {"type": "text", "analyzer": "autocomplete", "search_analyzer": "standard"}}},
        "description": {"type": "text", "analyzer": "product_index", "search_analyzer": "product_search"},
        "brand": {"type": "keyword"},
        "category": {"type": "keyword"},
        "price": {"type": "scaled_float", "scaling_factor": 100},
        "in_stock": {"type": "boolean"},
        "popularity": {"type": "integer"}}}})
client.indices.put_alias(index="products-v1", name="products")
print("created")
```

```text
created
```

`dynamic: strict` rejects unexpected fields. From here on the application uses only the `products` alias.

## Loading

```python
rows = [
    ("1", "Laptop Pro 14", "Fast laptop for developers", "Acme", "computers", 1499.0, True, 120),
    ("2", "Notebook Air 13", "Light and quiet", "Globex", "computers", 899.0, True, 300),
    ("3", "Laptop stand", "Aluminium stand for any laptop", "Acme", "accessories", 39.0, True, 800),
    ("4", "Wireless mouse", "Quiet mouse", "Initech", "accessories", 25.0, False, 500),
    ("5", "Television 55", "4K screen", "Globex", "tv", 599.0, True, 90),
    ("6", "Laptop sleeve", "Soft sleeve", "Initech", "accessories", 19.0, True, 60),
]
keys = ["name", "description", "brand", "category", "price", "in_stock", "popularity"]
actions = [{"_index": "products", "_id": r[0], **dict(zip(keys, r[1:]))} for r in rows]
print(helpers.bulk(client, actions, refresh=True)[0])
```

```text
6
```

The document id equals the product id: reloading updates instead of duplicating.

## Text search

```python
def show(body):
    for h in client.search(index="products", body=body)["hits"]["hits"]:
        s = h["_source"]
        print(f"{h['_score'] or 0:5.2f} {s['name']:16} {s['price']:>7} {s['category']}")


show({"query": {"multi_match": {"query": "laptop", "fields": ["name^3", "description"]}}})
```

```text
 1.00 Laptop stand        39.0 accessories
 1.00 Laptop sleeve       19.0 accessories
 0.85 Laptop Pro 14     1499.0 computers
 0.85 Notebook Air 13    899.0 computers
```

`name^3` makes a name match three times heavier. `Notebook Air 13` is found by `laptop` thanks to the synonyms. Note that accessories rank above the laptops themselves — this is measured and addressed in the [expert part](expert.en.md).

## Filters

```python
show({"query": {"bool": {
        "must": {"multi_match": {"query": "laptop", "fields": ["name^3", "description"]}},
        "filter": [{"term": {"in_stock": True}}, {"range": {"price": {"lte": 100}}}]}}})
```

```text
 1.00 Laptop stand        39.0 accessories
 1.00 Laptop sleeve       19.0 accessories
```

Clauses in `filter` do not change the score and are cacheable.

## Highlighting

```python
r = client.search(index="products", body={"query": {"match": {"description": "laptop"}},
                                          "highlight": {"fields": {"description": {}}}})
for h in r["hits"]["hits"]:
    print(h["highlight"]["description"][0])
```

```text
Fast <em>laptop</em> for developers
Aluminium stand for any <em>laptop</em>
```

Highlighting inserts `<em>` tags into the original text. Escape the description before rendering it as HTML: `"encoder": "html"` does it on the server.

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Mappings and analysis](../../modules/02-mappings-and-analysis/overview.en.md)
- [03 · Search queries](../../modules/03-search-queries/overview.en.md)
- [06 · Relevance tuning](../../modules/06-relevance-tuning/overview.en.md)
- [Hybrid search](../hybrid-search/overview.en.md)
- [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)

## Sources

- [Multi-match query](https://docs.opensearch.org/latest/query-dsl/full-text/multi-match/)
- [Post filter](https://docs.opensearch.org/latest/search-plugins/searching-data/post-filter/)
- [Synonym graph token filter](https://docs.opensearch.org/latest/analyzers/token-filters/synonym-graph/)
- [Ranking evaluation](https://docs.opensearch.org/latest/api-reference/search-apis/rank-eval/)
