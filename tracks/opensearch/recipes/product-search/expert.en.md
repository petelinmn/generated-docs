---
title: "Product catalogue search: expert"
lang: en
track: opensearch
kind: recipe
doc: expert
slug: product-search
part: 2
tags: [opensearch, product-search, faceted-search, autocomplete, relevance]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Product catalogue search: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Ranking, measuring quality and edge cases.

## Business signals

```python
show({"query": {"function_score": {
    "query": {"multi_match": {"query": "laptop", "fields": ["name^3", "description"]}},
    "field_value_factor": {"field": "popularity", "modifier": "log1p"},
    "boost_mode": "multiply"}}})
```

```text
 2.91 Laptop stand        39.0 accessories
 2.10 Notebook Air 13    899.0 computers
 1.79 Laptop sleeve       19.0 accessories
 1.76 Laptop Pro 14     1499.0 computers
```

Popularity reordered the results: the popular Notebook Air overtook the sleeve and the stand pulled further ahead. A multiplier easily outweighs text relevance: cap it (`max_boost`) and check on real queries.

## Measuring quality

```python
def evaluate(fields):
    body = {"requests": [{"id": "q1",
                          "request": {"query": {"multi_match": {"query": "laptop", "fields": fields}}},
                          "ratings": [{"_index": "products-v2", "_id": "1", "rating": 1},
                                      {"_index": "products-v2", "_id": "2", "rating": 1}]}],
            "metric": {"precision": {"k": 2, "relevant_rating_threshold": 1}}}
    return client.rank_eval(index="products", body=body)["metric_score"]


print(evaluate(["name^3", "description"]))
print(evaluate(["description"]))
```

```text
0.0
0.5
```

The `ratings` are your judgement of what should be on top (here the two computers). Precision of the first two places is 0 with `name^3` and 0.5 when searching the description only: the seemingly obvious setting lifted the accessories. A `should` bonus for the `computers` category would help here. Run the query set before every change to analysis or boosts.

## Grouping and empty results

```python
show({"query": {"match_all": {}}, "collapse": {"field": "category"}, "sort": [{"price": "asc"}]})
```

```text
 0.00 Laptop sleeve       19.0 accessories
 0.00 Television 55      599.0 tv
 0.00 Notebook Air 13    899.0 computers
```

`collapse` keeps one result per field value — handy for variants of one product (`product_group_id`). The total hit count ignores the grouping.

```python
def search(text):
    for label, extra in (("strict", {"operator": "and"}), ("relaxed", {"fuzziness": "AUTO"})):
        hits = client.search(index="products", body={"query": {"multi_match": {
            "query": text, "fields": ["name^3", "description"], **extra}}})["hits"]["hits"]
        if hits:
            return label, [h["_source"]["name"] for h in hits]
    return "none", []


print(search("laptop stand"))
print(search("quiet keybord"))
print(search("zzz"))
```

```text
('strict', ['Laptop stand'])
('relaxed', ['Wireless mouse', 'Notebook Air 13'])
('none', [])
```

Two-step search: strict first, then relaxed. Tell the user the results are approximate.

## Operations and alternatives

- The database is the source of truth; the index must always be rebuildable. Deliver changes through an outbox or a queue, not a dual write in a request handler.
- A catalogue of millions of products usually fits in a few shards; more shards do not mean faster.
- Do not pass user input to `query_string`; use `multi_match`.
- Do not expose OpenSearch to the browser: your server builds the queries.
- Limit deep paging; use a PIT for exports.
- Alternatives for suggestions: the `search_as_you_type` type, the completion suggester. For learned ranking there is the Learning to Rank plugin.

## Interview questions

<details><summary>1. Why an alias from the start?</summary>

To swap indices without changing the app.

→ [basics](basics.en.md#the-index)

</details>

<details><summary>2. Why is price in `filter`?</summary>

It must not affect the score.

→ [basics](basics.en.md#filters)

</details>

<details><summary>3. What to mind when rendering highlights?</summary>

HTML escaping.

→ [basics](basics.en.md#highlighting)

</details>

<details><summary>4. Where to apply synonyms?</summary>

In the search analyzer.

→ [advanced](advanced.en.md#synonyms-and-word-forms)

</details>

<details><summary>5. Why different analyzers on `name.prefix`?</summary>

The query must not be split into prefixes.

→ [advanced](advanced.en.md#search-as-you-type)

</details>

<details><summary>6. How does `post_filter` differ from `filter`?</summary>

It applies after aggregations.

→ [advanced](advanced.en.md#facets)

</details>

<details><summary>7. What can `_reindex` miss?</summary>

Writes arriving during the copy.

→ [advanced](advanced.en.md#reindexing-with-no-downtime)

</details>

<details><summary>8. Why is a popularity boost risky?</summary>

It outweighs relevance.

→ [expert](expert.en.md#business-signals)

</details>

<details><summary>9. What does `_rank_eval` need?</summary>

Queries and document ratings.

→ [expert](expert.en.md#measuring-quality)

</details>

<details><summary>10. How to keep the index in step with the database?</summary>

An outbox or change stream.

→ [expert](expert.en.md#operations-and-alternatives)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
