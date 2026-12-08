---
title: "Hybrid search: expert"
lang: en
track: opensearch
kind: recipe
doc: expert
slug: hybrid-search
part: 3
tags: [opensearch, hybrid-search, vector-search, embeddings, rrf]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0; sentence-transformers 6.3.0; all-MiniLM-L6-v2"
status: draft
updated: 2026-12-08
---

# Hybrid search: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Operations, long documents and the next step.

## A default pipeline

```python
client.indices.put_settings(index="help", body={"index.search.default_pipeline": "rrf"})
r = client.search(index="help", body={"query": hybrid("E1042"), "size": 2})
print([(h["_id"], round(h["_score"], 4)) for h in r["hits"]["hits"]])
```

```text
[('e1042', 0.0328), ('refund', 0.0161)]
```

Without a pipeline no normalisation happens, so assign one to the index so the application cannot forget the parameter. RRF scores are small and only good for ordering: do not compare them with a threshold.

## Long documents

```python
print(model.max_seq_length, "tokens at most")
long_text = "weather " * 400
a = embed(long_text)
b = embed(long_text + " Reset your password from the sign-in page.")
print(max(abs(x - y) for x, y in zip(a, b)) < 1e-6)
```

```text
256 tokens at most
True
```

Everything past the length limit is silently dropped: the added sentence did not change the vector. Split documents into chunks, one vector each, and group the found chunks by document (`collapse` or nested vectors).

## Changing the model

- Vectors from different models are incompatible, even with equal dimensions.
- A new model means a new index: recompute the vectors and switch the alias.
- Keep the model name and version with the index (for example in the mapping `_meta`).
- Embeddings can be computed inside the cluster (ML Commons, neural search) — less application code, but the model consumes node resources.

> ⚠️ Check: in-cluster models were not run in this recipe.

## Reranking, resources and alternatives

- A second stage is a cross-encoder scoring query–document pairs for the first 20–100 candidates: more precise, slower.
- HNSW graphs live in node memory outside the JVM heap and grow with the number and dimension of vectors. Compression and on-disk mode shrink them at some cost in recall.
- Each subquery's `k` and the page size bound what the fusion sees; deep hybrid pages need `pagination_depth`.
- all-MiniLM-L6-v2 was trained on English; for Russian and mixed corpora use a multilingual model.
- Alternatives: pgvector together with PostgreSQL full-text search, dedicated vector databases.

> ⚠️ Check: reranking, compression and deep paging were not run.

## Interview questions

<details><summary>1. Why is the field dimension fixed?</summary>

The model sets it.

→ [basics](basics.en.md#indexing)

</details>

<details><summary>2. Where is vector search worse than text?</summary>

On exact codes and part numbers.

→ [basics](basics.en.md#text-versus-vectors)

</details>

<details><summary>3. Why not add BM25 and k-NN scores?</summary>

Different scales.

→ [advanced](advanced.en.md#two-ways-to-fuse)

</details>

<details><summary>4. What does RRF use?</summary>

Positions only.

→ [advanced](advanced.en.md#two-ways-to-fuse)

</details>

<details><summary>5. Why is `post_filter` bad for vectors?</summary>

It filters after neighbours are picked.

→ [advanced](advanced.en.md#filters)

</details>

<details><summary>6. What is MRR?</summary>

The mean reciprocal rank of the right answer.

→ [advanced](advanced.en.md#measuring-quality)

</details>

<details><summary>7. What happens to long text?</summary>

It is silently truncated.

→ [expert](expert.en.md#long-documents)

</details>

<details><summary>8. Can vectors of two models be mixed?</summary>

No.

→ [expert](expert.en.md#changing-the-model)

</details>

<details><summary>9. What does a cross-encoder do?</summary>

Rescores query-document pairs.

→ [expert](expert.en.md#reranking-resources-and-alternatives)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
