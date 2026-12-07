---
title: "Hybrid search"
lang: en
track: opensearch
kind: recipe
doc: overview
slug: hybrid-search
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, hybrid-search, vector-search, embeddings, rrf]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0; sentence-transformers 6.3.0; all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# Hybrid search

🌐 [Русский](overview.ru.md) · **English**

> Search that combines word matching (BM25) with meaning matching (embeddings), to find both error codes and questions in the user's own words.

## In short

The application computes embeddings for documents and queries, OpenSearch stores the vectors in `knn_vector`, and a `hybrid` query with a search pipeline fuses the text and vector results — by normalising scores or by rank with RRF. The examples ran on OpenSearch 3.10.1 with the local all-MiniLM-L6-v2 model and seven English help articles.

## Key ideas

- Text is strong on exact strings, vectors on paraphrases.
- BM25 and k-NN scores are not comparable without fusion.
- Documents and queries must use the same model.
- Weights and method are chosen on judged queries.
- Changing the model means recomputing every vector.

## Minimal example

```python
body = {"query": {"hybrid": {"queries": [
    {"match": {"body": question}},
    {"knn": {"embedding": {"vector": embed(question), "k": 5}}}]}}}
client.search(index="help", body=body, params={"search_pipeline": "rrf"})
```

## When to use and when not

| Situation | Solution |
|---|---|
| Users search part numbers and exact names | full text is enough |
| Questions in their own words, synonyms cannot be listed | hybrid |
| No quality judgements | collect them first |
| An answer is needed, not a list of documents | that is [RAG](../../../llm/recipes/rag-over-docs/overview.en.md) over this search |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | embeddings, the index and BM25 versus k-NN |
| [2. Advanced theory](advanced.en.md) | fusing results, weights, filters and measuring quality |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch hybrid-search level 5` |
| 6. Tests | not created yet — `/learn opensearch hybrid-search level 6` |

## Related materials

- [09 · Vector search](../../modules/09-vector-search/overview.en.md)
- [06 · Relevance tuning](../../modules/06-relevance-tuning/overview.en.md)
- [Product catalogue search](../../recipes/product-search/overview.en.md)
- [LLM: embeddings](../../../llm/libraries/sentence-transformers/overview.en.md)
- [LLM: RAG over documentation](../../../llm/recipes/rag-over-docs/overview.en.md)
