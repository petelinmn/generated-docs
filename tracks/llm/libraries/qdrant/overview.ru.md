---
title: "Qdrant"
lang: ru
track: llm
kind: library
doc: overview
slug: qdrant
part: 2
levels: [1, 2, 3, 4]
tags: [qdrant, vector-database, semantic-search, embeddings, hnsw]
versions: "qdrant-client 1.20.0 (local mode)"
status: draft
updated: 2026-12-07
---

# Qdrant

🌐 **Русский** · [English](overview.en.md)

> Векторная база данных: хранит эмбеддинги с произвольными данными и ищет ближайшие с учётом фильтров.

## Коротко

Единица хранения в Qdrant — точка: идентификатор, вектор (или несколько) и payload (JSON). Точки лежат в коллекции с заданными размерностью и метрикой. Поиск приближённый (индекс HNSW) и умеет фильтровать по payload. Примеры выполнены в локальном режиме клиента `:memory:` с игрушечными трёхмерными векторами: он удобен для тестов, но это не сервер, и производительность и индексы в нём другие.

## Ключевые идеи

- Размерность и метрика задаются при создании коллекции.
- `upsert` заменяет точку целиком.
- Фильтр — часть поиска, а не обработка после.
- Для фильтруемых полей создают payload-индексы.
- Права доступа — обязательным фильтром на сервере приложения.

## Минимальный пример

```python
from qdrant_client import QdrantClient

client = QdrantClient(url="http://localhost:6333")
hits = client.query_points("docs", query=embedding, limit=5).points
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Данные уже в PostgreSQL, объём умеренный | pgvector |
| Много векторов, сложные фильтры, отдельное масштабирование | Qdrant |
| Тысячи векторов в одном процессе | массив numpy |
| Нужен прежде всего полнотекстовый поиск | OpenSearch |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | коллекции, точки, первый поиск |
| [2. Продвинутая теория](advanced.ru.md) | фильтры, обновления, гибридный поиск, настройка и эксплуатация |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm qdrant level 5` |
| 6. Тесты | пока не создан — `/learn llm qdrant level 6` |

## Связанные материалы

- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [pgvector](../../libraries/pgvector/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)
