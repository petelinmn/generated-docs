---
title: "pgvector"
lang: ru
track: llm
kind: library
doc: overview
slug: pgvector
part: 2
levels: [1, 2, 3, 4]
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# pgvector

🌐 **Русский** · [English](overview.en.md)

> Расширение PostgreSQL для векторного поиска: эмбеддинги лежат рядом с остальными данными и ищутся обычным SQL.

## Коротко

pgvector добавляет тип `vector`, операторы расстояния и индексы HNSW и IVFFlat. Вы получаете транзакции, соединения, права и резервные копии PostgreSQL без отдельной системы. Без индекса поиск точный и линейный, с индексом — быстрый и приближённый. Примеры выполнены в контейнере `pgvector/pgvector:pg17`.

## Ключевые идеи

- `ORDER BY расстояние LIMIT k` — это поиск ближайших.
- Операторы возвращают расстояние: меньше — ближе.
- Класс операторов индекса должен соответствовать оператору запроса.
- Фильтр вместе с приближённым индексом может вернуть меньше строк.
- Размерность фиксирована типом колонки.

## Минимальный пример

```sql
CREATE EXTENSION vector;
CREATE TABLE docs (id bigserial PRIMARY KEY, body text, embedding vector(384));
SELECT id, body FROM docs ORDER BY embedding <=> $1 LIMIT 5;
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| PostgreSQL уже есть, векторов до миллионов | pgvector |
| Нужны транзакции вместе с данными | pgvector |
| Очень большой объём и отдельное масштабирование | векторная БД |
| Несколько тысяч векторов | pgvector без индекса или numpy |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | расширение, тип vector, поиск ближайших |
| [2. Продвинутая теория](advanced.ru.md) | индексы HNSW и IVFFlat, фильтры, гибридный поиск, эксплуатация |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm pgvector level 5` |
| 6. Тесты | пока не создан — `/learn llm pgvector level 6` |

## Связанные материалы

- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [PostgreSQL: индексы](../../../postgresql/modules/05-indexes/overview.ru.md)
