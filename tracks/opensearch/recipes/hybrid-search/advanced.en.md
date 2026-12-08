---
title: "Hybrid search: advanced"
lang: en
track: opensearch
kind: recipe
doc: advanced
slug: hybrid-search
part: 3
tags: [opensearch, hybrid-search, vector-search, embeddings, rrf]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0; sentence-transformers 6.3.0; all-MiniLM-L6-v2"
status: draft
updated: 2026-12-08
---

# Hybrid search: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Fusion, filters and measuring quality.

## Two ways to fuse

```python
def pipeline(name, processor):
    client.transport.perform_request("PUT", "/_search/pipeline/" + name,
                                     body={"phase_results_processors": [processor]})


pipeline("weighted", {"normalization-processor": {
    "normalization": {"technique": "min_max"},
    "combination": {"technique": "arithmetic_mean", "parameters": {"weights": [0.3, 0.7]}}}})
pipeline("rrf", {"score-ranker-processor": {"combination": {"technique": "rrf"}}})

for q in ("E1042", "I cannot remember my login secret", "get my money back"):
    print(q)
    for name in ("weighted", "rrf"):
        print("   ", f"{name:9}", top(hybrid(q), search_pipeline=name))
```

```text
E1042
    weighted  ['e1042', 'refund', 'offline']
    rrf       ['e1042', 'refund', 'offline']
I cannot remember my login secret
    weighted  ['reset', 'lock', 'delete']
    rrf       ['reset', 'lock', 'delete']
get my money back
    weighted  ['refund', 'lock', 'reset']
    rrf       ['refund', 'lock', 'reset']
```

`weighted` scales each subquery's scores to 0…1 and takes a weighted mean (weights in subquery order). `rrf` looks at positions only: robust to outliers, but it cannot tell "slightly better" from "much better".

## Filters

```python
q = "files without a connection"
body = hybrid(q)
body["hybrid"]["filter"] = {"term": {"product": "mobile"}}
print(top(body, search_pipeline="rrf"))
```

```text
['offline', 'e1042']
```

A filter must apply to both subqueries. A common `filter` inside `hybrid` does that; filtering with `post_filter` would apply after the `k` neighbours were chosen and could leave nothing.

## Measuring quality

```python
judged = {"E1042": "e1042", "I cannot remember my login secret": "reset", "get my money back": "refund",
          "where are my bills": "invoice", "too many wrong passwords": "lock", "remove my profile": "delete"}


def evaluate(search):
    reciprocal, first = 0.0, 0
    for q, wanted in judged.items():
        ids = search(q)
        if wanted in ids:
            reciprocal += 1 / (ids.index(wanted) + 1)
            first += ids[0] == wanted
    return f"MRR@3={reciprocal / len(judged):.2f} first={first}/{len(judged)}"


print("text    ", evaluate(lambda q: top(text_query(q))))
print("vector  ", evaluate(lambda q: top(vector_query(q))))
print("weighted", evaluate(lambda q: top(hybrid(q), search_pipeline="weighted")))
print("rrf     ", evaluate(lambda q: top(hybrid(q), search_pipeline="rrf")))
```

```text
text     MRR@3=0.50 first=3/6
vector   MRR@3=0.92 first=5/6
weighted MRR@3=0.92 first=5/6
rrf      MRR@3=0.89 first=5/6
```

MRR is the mean reciprocal position of the wanted document: 1.0 means it is always first. Here hybrid did not beat plain vector search: it is not "better by default", its advantage has to be shown on your data. Six queries are an illustration; a decision needs dozens or hundreds of real ones, and on another corpus the winner may differ.

## Related materials

- [Expert theory](expert.en.md)
- [09 · Vector search](../../modules/09-vector-search/overview.en.md)
- [06 · Relevance tuning](../../modules/06-relevance-tuning/overview.en.md)
- [Product catalogue search](../../recipes/product-search/overview.en.md)
- [LLM: embeddings](../../../llm/libraries/sentence-transformers/overview.en.md)
- [LLM: RAG over documentation](../../../llm/recipes/rag-over-docs/overview.en.md)

## Sources

- [Hybrid search](https://docs.opensearch.org/latest/vector-search/ai-search/hybrid-search/index/)
- [Score ranker processor](https://docs.opensearch.org/latest/search-plugins/search-pipelines/score-ranker-processor/)
- [Normalization processor](https://docs.opensearch.org/latest/search-plugins/search-pipelines/normalization-processor/)
- [all-MiniLM-L6-v2 model card](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2)
