---
title: "Гибридный поиск"
lang: ru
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

# Гибридный поиск

🌐 **Русский** · [English](overview.en.md)

> Поиск, объединяющий совпадение слов (BM25) и совпадение смысла (эмбеддинги), чтобы находить и коды ошибок, и вопросы своими словами.

## Коротко

Приложение считает эмбеддинг для документов и запроса, OpenSearch хранит векторы в `knn_vector`, а запрос `hybrid` с search pipeline сливает текстовую и векторную выдачу — нормализацией оценок или RRF по позициям. Примеры выполнены на OpenSearch 3.10.1 с локальной моделью all-MiniLM-L6-v2 и семью статьями справки на английском.

## Ключевые идеи

- Текст силён на точных строках, векторы — на перефразировках.
- Оценки BM25 и k-NN несравнимы без слияния.
- Модель для документов и запросов должна быть одна.
- Веса и метод выбирают по оценённым запросам.
- Смена модели требует пересчёта всех векторов.

## Минимальный пример

```python
body = {"query": {"hybrid": {"queries": [
    {"match": {"body": question}},
    {"knn": {"embedding": {"vector": embed(question), "k": 5}}}]}}}
client.search(index="help", body=body, params={"search_pipeline": "rrf"})
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Пользователи ищут артикулы и точные названия | достаточно полнотекстового |
| Вопросы своими словами, синонимов не перечислить | гибридный |
| Нет оценок качества | сначала соберите их |
| Нужен ответ, а не список документов | это [RAG](../../../llm/recipes/rag-over-docs/overview.ru.md) поверх такого поиска |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | эмбеддинги, индекс и сравнение BM25 с k-NN |
| [2. Продвинутая теория](advanced.ru.md) | слияние результатов, веса, фильтры и измерение качества |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn opensearch hybrid-search level 5` |
| 6. Тесты | пока не создан — `/learn opensearch hybrid-search level 6` |

## Связанные материалы

- [09 · Векторный поиск](../../modules/09-vector-search/overview.ru.md)
- [06 · Настройка релевантности](../../modules/06-relevance-tuning/overview.ru.md)
- [Поиск по каталогу товаров](../../recipes/product-search/overview.ru.md)
- [LLM: эмбеддинги](../../../llm/libraries/sentence-transformers/overview.ru.md)
- [LLM: RAG по документации](../../../llm/recipes/rag-over-docs/overview.ru.md)
