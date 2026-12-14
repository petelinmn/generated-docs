---
title: "sentence-transformers: базовая теория"
lang: ru
track: llm
kind: library
doc: basics
slug: sentence-transformers
part: 1
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# sentence-transformers: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Установка: `uv add sentence-transformers` (подтянет PyTorch). Модель скачивается при первом использовании и кэшируется. `common.py` в примерах создаёт `model`:

## Векторы и сходство

```python
# common.py
from sentence_transformers import SentenceTransformer, util

model = SentenceTransformer("sentence-transformers/all-MiniLM-L6-v2", device="cpu")
```

```python
from common import model

vectors = model.encode(["A cat sits on the mat.", "A kitten rests on a rug.", "Quarterly revenue grew."])
print(vectors.shape, vectors.dtype)
print([round(float((v * v).sum()) ** 0.5, 3) for v in vectors])
sim = model.similarity(vectors, vectors)
print(round(float(sim[0][1]), 3), round(float(sim[0][2]), 3))
```

```text
(3, 384) float32
[1.0, 1.0, 1.0]
0.665 -0.044
```

Эта модель выдаёт векторы длины 1, поэтому косинусное сходство равно скалярному произведению.

## Семантический поиск

```python
from common import model, util

docs = ["How to reset your password", "Refunds take five working days",
        "We ship to the European Union", "Changing the email of your account"]
index = model.encode(docs, convert_to_tensor=True)
for query in ("I forgot my login secret", "when do I get my money back?"):
    hits = util.semantic_search(model.encode(query, convert_to_tensor=True), index, top_k=2)[0]
    print(query)
    for hit in hits:
        print(f"  {hit['score']:.3f}  {docs[hit['corpus_id']]}")
```

```text
I forgot my login secret
  0.575  How to reset your password
  0.319  Changing the email of your account
when do I get my money back?
  0.534  Refunds take five working days
  0.254  How to reset your password
```

Общих слов почти нет, а нужные документы найдены первыми.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [Qdrant](../qdrant/overview.ru.md)
- [pgvector](../pgvector/overview.ru.md)

## Источники

- [Sentence Transformers: computing embeddings](https://sbert.net/examples/sentence_transformer/applications/computing-embeddings/README.html)
- [Semantic search](https://sbert.net/examples/sentence_transformer/applications/semantic-search/README.html)
- [Cross-encoders](https://sbert.net/docs/cross_encoder/usage/usage.html)
- [SentenceTransformer API](https://sbert.net/docs/package_reference/sentence_transformer/model.html)
- [all-MiniLM-L6-v2 model card](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2)
