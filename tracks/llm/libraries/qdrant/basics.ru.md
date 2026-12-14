---
title: "Qdrant: базовая теория"
lang: ru
track: llm
kind: library
doc: basics
slug: qdrant
part: 2
tags: [qdrant, vector-database, semantic-search, embeddings, hnsw]
versions: "qdrant-client 1.20.0 (local mode)"
status: draft
updated: 2026-12-07
---

# Qdrant: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Сервер запускается в Docker, клиент ставится через `uv add qdrant-client`:

```bash
docker run -p 127.0.0.1:6333:6333 -v qdrant_data:/qdrant/storage qdrant/qdrant
```

> ⚠️ Проверить: сервер не запускался; все примеры выполнены в локальном режиме клиента.

## Коллекция и точки

```python
# common.py
from qdrant_client import QdrantClient, models

client = QdrantClient(":memory:")      # local mode for learning and tests
client.create_collection("docs", vectors_config=models.VectorParams(size=3, distance=models.Distance.COSINE))
client.upsert("docs", points=[
    models.PointStruct(id=1, vector=[0.9, 0.1, 0.0], payload={"text": "reset password", "lang": "en", "team": "a"}),
    models.PointStruct(id=2, vector=[0.8, 0.2, 0.1], payload={"text": "Passwort zurücksetzen", "lang": "de", "team": "a"}),
    models.PointStruct(id=3, vector=[0.0, 0.9, 0.4], payload={"text": "refund timing", "lang": "en", "team": "b"}),
    models.PointStruct(id=4, vector=[0.1, 0.0, 0.9], payload={"text": "shipping to the EU", "lang": "en", "team": "b"}),
])
```

## Поиск

```python
from common import client

result = client.query_points("docs", query=[1.0, 0.0, 0.0], limit=3)
for point in result.points:
    print(point.id, round(point.score, 3), point.payload["text"])
```

```text
1 0.994 reset password
2 0.963 Passwort zurücksetzen
4 0.11 shipping to the EU
```

Для косинусной метрики большее значение означает большую близость.

## Фильтры

```python
from common import client, models

only_en_b = models.Filter(must=[
    models.FieldCondition(key="lang", match=models.MatchValue(value="en")),
    models.FieldCondition(key="team", match=models.MatchValue(value="b")),
])
result = client.query_points("docs", query=[1.0, 0.0, 0.0], query_filter=only_en_b, limit=3)
print([(p.id, round(p.score, 3)) for p in result.points])
print(client.count("docs", count_filter=only_en_b).count)
```

```text
[(4, 0.11), (3, 0.0)]
2
```

Фильтр сузил кандидатов до подходящих, а не отбросил лишнее из уже найденного топа.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [pgvector](../../libraries/pgvector/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)

## Источники

- [Collections](https://qdrant.tech/documentation/concepts/collections/)
- [Points](https://qdrant.tech/documentation/concepts/points/)
- [Filtering](https://qdrant.tech/documentation/concepts/filtering/)
- [Hybrid queries](https://qdrant.tech/documentation/concepts/hybrid-queries/)
- [Indexing](https://qdrant.tech/documentation/concepts/indexing/)
- [Python client](https://github.com/qdrant/qdrant-client)
