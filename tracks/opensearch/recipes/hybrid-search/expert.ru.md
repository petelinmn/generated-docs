---
title: "Гибридный поиск: экспертная теория"
lang: ru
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

# Гибридный поиск: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Pipeline по умолчанию

```python
client.indices.put_settings(index="help", body={"index.search.default_pipeline": "rrf"})
r = client.search(index="help", body={"query": hybrid("E1042"), "size": 2})
print([(h["_id"], round(h["_score"], 4)) for h in r["hits"]["hits"]])
```

```text
[('e1042', 0.0328), ('refund', 0.0161)]
```

Без pipeline нормализация не выполняется, поэтому назначьте его индексу, чтобы приложение не могло забыть параметр. Оценки RRF малы и пригодны только для порядка: не сравнивайте их с порогом.

## Длинные документы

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

Всё после предела длины модель молча отбрасывает: добавленное предложение не изменило вектор. Документы режут на фрагменты, у каждого свой вектор, а найденные фрагменты группируют по документу (`collapse` или nested-векторы).

## Смена модели

- Векторы разных моделей несовместимы, даже при равной размерности.
- Новая модель — новый индекс: пересчитайте векторы и переключите алиас.
- Храните имя и версию модели рядом с индексом (например, в `_meta` отображения).
- Эмбеддинг можно считать внутри кластера (ML Commons, neural search) — меньше кода в приложении, но модель потребляет ресурсы узлов.

> ⚠️ Проверить: 

## Реранжирование, ресурсы и альтернативы

- Второй этап — cross-encoder, оценивающий пары «запрос — документ» для первых 20–100 кандидатов: точнее, но медленнее.
- HNSW-графы живут в памяти узла вне кучи JVM; объём растёт с числом и размерностью векторов. Сжатие и дисковый режим уменьшают его ценой точности.
- `k` каждого подзапроса и размер страницы ограничивают, что увидит слияние; глубокие страницы гибридного поиска требуют `pagination_depth`.
- Модель all-MiniLM-L6-v2 обучена на английском; для русского и смешанных корпусов берите многоязычную.
- Альтернативы: pgvector вместе с полнотекстовым поиском PostgreSQL, специализированные векторные базы.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Почему размерность поля фиксирована?</summary>

Она задана моделью.

→ [основы](basics.ru.md#индексация)

</details>

<details><summary>2. Где векторный поиск хуже текстового?</summary>

На точных кодах и артикулах.

→ [основы](basics.ru.md#текст-против-векторов)

</details>

<details><summary>3. Почему не сложить оценки BM25 и k-NN?</summary>

Разные шкалы.

→ [продвинутая](advanced.ru.md#два-способа-слияния)

</details>

<details><summary>4. Что учитывает RRF?</summary>

Только позиции.

→ [продвинутая](advanced.ru.md#два-способа-слияния)

</details>

<details><summary>5. Чем плох `post_filter` для векторов?</summary>

Фильтрует после отбора соседей.

→ [продвинутая](advanced.ru.md#фильтры)

</details>

<details><summary>6. Что такое MRR?</summary>

Средняя обратная позиция верного ответа.

→ [продвинутая](advanced.ru.md#измерение-качества)

</details>

<details><summary>7. Что происходит с длинным текстом?</summary>

Обрезается молча.

→ [эксперт](expert.ru.md#длинные-документы)

</details>

<details><summary>8. Можно ли смешать векторы двух моделей?</summary>

Нет.

→ [эксперт](expert.ru.md#смена-модели)

</details>

<details><summary>9. Что делает cross-encoder?</summary>

Переоценивает пары запрос-документ.

→ [эксперт](expert.ru.md#реранжирование-ресурсы-и-альтернативы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
