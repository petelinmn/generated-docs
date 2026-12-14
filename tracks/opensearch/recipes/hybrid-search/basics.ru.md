---
title: "Гибридный поиск: базовая теория"
lang: ru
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

# Гибридный поиск: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Индекс с векторами и сравнение двух способов поиска. Установка: `pip install opensearch-py sentence-transformers`.

## Общие функции

Следующие фрагменты используют эти функции вместе с `client` и `helpers`.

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

## Индексация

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

Размерность поля равна размерности модели. Векторы нормализованы, поэтому скалярное произведение работает как косинусная близость.

## Текст против векторов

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

Сравните выдачи: на коде ошибки текст точен и ничего лишнего не возвращает, а векторный поиск всегда вернёт ближайших, даже если они не по теме. На перефразированном вопросе общих слов с нужной статьёй может не быть — тогда выручают векторы.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [09 · Векторный поиск](../../modules/09-vector-search/overview.ru.md)
- [06 · Настройка релевантности](../../modules/06-relevance-tuning/overview.ru.md)
- [Поиск по каталогу товаров](../../recipes/product-search/overview.ru.md)
- [LLM: эмбеддинги](../../../llm/libraries/sentence-transformers/overview.ru.md)
- [LLM: RAG по документации](../../../llm/recipes/rag-over-docs/overview.ru.md)

## Источники

- [Hybrid search](https://docs.opensearch.org/latest/vector-search/ai-search/hybrid-search/index/)
- [Score ranker processor](https://docs.opensearch.org/latest/search-plugins/search-pipelines/score-ranker-processor/)
- [Normalization processor](https://docs.opensearch.org/latest/search-plugins/search-pipelines/normalization-processor/)
- [all-MiniLM-L6-v2 model card](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2)
