---
title: "sentence-transformers"
lang: ru
track: llm
kind: library
doc: overview
slug: sentence-transformers
part: 1
levels: [1, 2, 3, 4]
tags: [embeddings, sentence-transformers, semantic-search, reranking]
versions: "sentence-transformers 6.3.0, torch 2.15.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# sentence-transformers

🌐 **Русский** · [English](overview.en.md)

> Библиотека Python для эмбеддингов на своей машине: тексты превращаются в векторы, близкие по смыслу — рядом.

## Коротко

sentence-transformers загружает модели с Hugging Face и даёт простой интерфейс: `encode` — получить векторы, `similarity` и `semantic_search` — найти похожее, `CrossEncoder` — переранжировать. Всё считается локально, без платы за запрос. Примеры выполнены на CPU с небольшой англоязычной моделью `all-MiniLM-L6-v2` (384 измерения); у другой модели числа будут другими.

## Ключевые идеи

- Вектор фиксированной длины для текста любой длины.
- Сравнимы только векторы одной модели.
- Лишний текст за пределом окна отбрасывается молча.
- Модель для английского плохо работает с русским.
- Оценка сходства — не вероятность и не истина.

## Минимальный пример

```python
from sentence_transformers import SentenceTransformer

model = SentenceTransformer("sentence-transformers/all-MiniLM-L6-v2")
vectors = model.encode(["first text", "second text"])
```

## Когда использовать и когда нет

| Ситуация | Подходит? |
|---|---|
| Данные нельзя отправлять наружу | да |
| Много текстов, дорогие API-вызовы | да |
| Нет CPU/GPU и опыта эксплуатации | эмбеддинги по API |
| Поиск по точным кодам и артикулам | полнотекстовый поиск |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | эмбеддинги и сходство, первый поиск |
| [2. Продвинутая теория](advanced.ru.md) | батчи, длинные тексты, оценка поиска, выбор модели |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm sentence-transformers level 5` |
| 6. Тесты | пока не создан — `/learn llm sentence-transformers level 6` |

## Связанные материалы

- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [Qdrant](../qdrant/overview.ru.md)
- [pgvector](../pgvector/overview.ru.md)
