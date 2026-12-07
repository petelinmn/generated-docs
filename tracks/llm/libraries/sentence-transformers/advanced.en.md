---
title: "sentence-transformers: advanced"
lang: en
track: llm
kind: library
doc: advanced
slug: sentence-transformers
part: 1
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# sentence-transformers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Limits that show up on real data.

## Long texts

```python
from common import model

print(model.max_seq_length, model.get_embedding_dimension())
head = "Refund policy. " * 120                      # fills the whole window
a, b = model.encode([head + "Refunds are free.", head + "The office has a dog."])
print(round(float(model.similarity(a, b)), 6))
```

```text
256 384
1.0
```

Two different texts gave the same vector: their difference lies beyond `max_seq_length` (in tokens) and was dropped. Split long documents into chunks.

## Another language

```python
from common import model

en, ru, other = model.encode(["The cat is sleeping.", "Кошка спит.", "Налоговая отчётность за год."])
print(round(float(model.similarity(en, ru)), 3), round(float(model.similarity(ru, other)), 3))
```

```text
-0.014 0.56
```

The model was trained on English: the translations do not look alike to it at all, while two unrelated Russian sentences look close. For other languages pick a multilingual model and test on your data.

## A threshold and "nothing found"

```python
from common import model, util

docs = ["How to reset your password", "Refunds take five working days"]
index = model.encode(docs, convert_to_tensor=True)
hit = util.semantic_search(model.encode("best pizza recipe", convert_to_tensor=True), index, top_k=1)[0][0]
print(docs[hit["corpus_id"]], round(hit["score"], 3))
```

```text
How to reset your password 0.114
```

Search always returns the nearest item even when it is off topic. A threshold is tuned on your own examples: it depends on the model.

## Evaluating quality

```python
from common import model, util

docs = ["How to reset your password", "Refunds take five working days",
        "We ship to the European Union", "Changing the email of your account"]
cases = [("I forgot my login secret", 0), ("money back timing", 1), ("do you deliver to France", 2),
         ("update my contact address", 3)]
index = model.encode(docs, convert_to_tensor=True)
for k in (1, 2):
    hits = 0
    for query, expected in cases:
        found = util.semantic_search(model.encode(query, convert_to_tensor=True), index, top_k=k)[0]
        hits += expected in [h["corpus_id"] for h in found]
    print(f"recall@{k}: {hits}/{len(cases)}")
```

```text
recall@1: 4/4
recall@2: 4/4
```

Such a set of "query, expected document" pairs lets you compare models and chunking by a number rather than an impression. Four cases are only an illustration.

## Related materials

- [Expert theory](expert.en.md)
- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [Qdrant](../qdrant/overview.en.md)
- [pgvector](../pgvector/overview.en.md)

## Sources

- [Sentence Transformers: computing embeddings](https://sbert.net/examples/sentence_transformer/applications/computing-embeddings/README.html)
- [Semantic search](https://sbert.net/examples/sentence_transformer/applications/semantic-search/README.html)
- [Cross-encoders](https://sbert.net/docs/cross_encoder/usage/usage.html)
- [SentenceTransformer API](https://sbert.net/docs/package_reference/sentence_transformer/model.html)
- [all-MiniLM-L6-v2 model card](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2)
