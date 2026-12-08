---
title: "Hybrid search: basics"
lang: en
track: opensearch
kind: recipe
doc: basics
slug: hybrid-search
part: 3
tags: [opensearch, hybrid-search, vector-search, embeddings, rrf]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0; sentence-transformers 6.3.0; all-MiniLM-L6-v2"
status: draft
updated: 2026-12-08
---

# Hybrid search: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

An index with vectors and a comparison of the two search methods. Install: `pip install opensearch-py sentence-transformers`.

## Shared functions

The following snippets use these functions together with `client` and `helpers`.

```python
from sentence_transformers import SentenceTransformer

model = SentenceTransformer("all-MiniLM-L6-v2")


def embed(text):
    return model.encode(text, normalize_embeddings=True).tolist()


def text_query(q):
    return {"multi_match": {"query": q, "fields": ["title^2", "body"]}}


def vector_query(q):
    return {"knn": {"embedding": {"vector": embed(q), "k": 5}}}


def top(query, **params):
    r = client.search(index="help", body={"query": query, "size": 3, "_source": ["title"]}, params=params)
    return [h["_id"] for h in r["hits"]["hits"]]


def hybrid(q):
    return {"hybrid": {"queries": [text_query(q), vector_query(q)]}}
```

## Indexing

```python
client.indices.create(index="help", body={
    "settings": {"index.knn": True, "number_of_shards": 1, "number_of_replicas": 0},
    "mappings": {"properties": {
        "title": {"type": "text"}, "body": {"type": "text"}, "product": {"type": "keyword"},
        "embedding": {"type": "knn_vector", "dimension": 384,
                      "method": {"name": "hnsw", "engine": "faiss", "space_type": "innerproduct"}}}}})

articles = [
    ("reset", "Reset your password", "Open the sign-in page and choose Forgot password.", "web"),
    ("lock", "Account locked", "After five failed sign-in attempts the account is locked for an hour.", "web"),
    ("e1042", "Error E1042 during sync", "E1042 means the device clock is wrong. Enable automatic time.", "mobile"),
    ("refund", "Refunds", "We return the money to the same card within ten days.", "web"),
    ("invoice", "Download an invoice", "Invoices are listed under Billing as PDF files.", "web"),
    ("offline", "Working without internet", "Files marked as available offline stay on the phone.", "mobile"),
    ("delete", "Delete your account", "Deleting the account removes all files permanently.", "web"),
]
actions = [{"_index": "help", "_id": i, "title": t, "body": b, "product": p, "embedding": embed(t + ". " + b)}
           for i, t, b, p in articles]
print(helpers.bulk(client, actions, refresh=True)[0], "articles,", len(actions[0]["embedding"]), "dimensions")
```

```text
7 articles, 384 dimensions
```

The field dimension equals the model's. The vectors are normalised, so the inner product behaves as cosine similarity.

## Text versus vectors

```python
for q in ("E1042", "I cannot remember my login secret", "get my money back"):
    print(q)
    print("   text  ", top(text_query(q)))
    print("   vector", top(vector_query(q)))
```

```text
E1042
   text   ['e1042']
   vector ['e1042', 'refund', 'offline']
I cannot remember my login secret
   text   []
   vector ['reset', 'lock', 'delete']
get my money back
   text   ['refund']
   vector ['refund', 'lock', 'reset']
```

Compare the results: on an error code text search is precise and returns nothing extra, while vector search always returns the nearest neighbours, relevant or not. A paraphrased question may share no words with the right article — that is where vectors help.

## Related materials

- [Advanced theory](advanced.en.md)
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
