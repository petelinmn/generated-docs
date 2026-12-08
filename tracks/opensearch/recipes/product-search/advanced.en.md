---
title: "Product catalogue search: advanced"
lang: en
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

# Product catalogue search: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). To production: the users' language, facets and reindexing.

## Synonyms and word forms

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

Stemming reduces `Notebooks` to a stem, synonyms widen the query. A synonym list in index settings changes only by closing the index or creating a new version; for live updates there are `updateable` file-based filters and the analyzer refresh API.

> ⚠️ Check: updateable file synonyms and analyzer refresh were not run.

## Typos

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

`fuzziness: AUTO` allows 0, 1 or 2 edits depending on word length. `operator: and` requires every word and keeps the results from ballooning. The second query finds nothing even with fuzziness: the stemmer cut the misspelling first, and the distance to the indexed word became too large. For typo tolerance add a sub-field without stemming and search it as well.

## Search-as-you-type

```python
r = client.search(index="products", body={"query": {"match": {"name.prefix": {"query": "lap st", "operator": "and"}}}})
print([h["_source"]["name"] for h in r["hits"]["hits"]])
```

```text
['Laptop stand']
```

`edge_ngram` is applied only at index time; the search analyzer is ordinary, otherwise the query would be split into prefixes too and match almost anything.

## Facets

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

`post_filter` drops hits after aggregations: the user picked the Acme brand but still sees the counts for other brands.

## Reindexing with no downtime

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

The alias switch is atomic. Writes arriving during `_reindex` do not reach the new index: write to both for a while, or catch up by timestamp from the source of truth.

## Related materials

- [Expert theory](expert.en.md)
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
