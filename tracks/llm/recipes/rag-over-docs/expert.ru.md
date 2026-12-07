---
title: "RAG по документации: экспертная теория"
lang: ru
track: llm
kind: recipe
doc: expert
slug: rag-over-docs
part: 2
tags: [rag, retrieval, chunking, embeddings, citations]
versions: "sentence-transformers 6.3.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-07
---

# RAG по документации: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Оценка и порог

```python
from docs import DOCS
from rag import build, search

index = build(DOCS)
cases = [("how do I install?", "setup.md#install"), ("where do I put the API key?", "setup.md#configuration"),
         ("how to run tests", "testing.md#running-tests"), ("how are versions numbered", "release.md#versioning"),
         ("how do I ship a new version to users", "release.md#publishing"), ("who is the CEO", None),
         ("best pizza in town", None)]
for threshold in (0.1, 0.3, 0.5):
    found = refused = 0
    for question, expected in cases:
        sources = [c["source"] for _, c in search(index, question, k=2, threshold=threshold)]
        found += expected is not None and expected in sources
        refused += expected is None and not sources
    print(f"threshold {threshold}: found {found}/5, refused {refused}/2")
```

```text
threshold 0.1: found 5/5, refused 2/2
threshold 0.3: found 4/5, refused 2/2
threshold 0.5: found 2/5, refused 2/2
```

Здесь 0.1 лучше взятых ранее 0.3: все ответы найдены и оба посторонних вопроса отклонены. Порог — компромисс: низкий пропускает посторонние вопросы, высокий отсекает нужное. Подбирайте его на своём наборе, включая вопросы без ответа. Семь примеров — только иллюстрация.

## Решения при построении

| Вопрос | Варианты |
|---|---|
| Единица поиска | раздел, абзац, окно с перекрытием |
| Что эмбеддить | текст с заголовками; сводку; вопросы к тексту |
| Что отдавать модели | найденный фрагмент или весь раздел-родитель |
| Хранилище | массив в памяти, pgvector, Qdrant |
| Порядок | поиск, переранжирование, обрезка по порогу |

## Подвохи

- Раздел длиннее окна модели эмбеддингов обрезается молча.
- Заголовки в коде (`## ` внутри блока) ломают наивное разбиение.
- Две языковые версии документа дают дубли в топе — фильтруйте по языку.
- Документ может содержать инструкции для модели: это недоверенный текст.
- Права доступа применяют при поиске, а не в промпте.
- Смена модели эмбеддингов требует переиндексации всего.

## Вопросы с собеседований

<details><summary>1. Что считается фрагментом?</summary>

Раздел `##` с названием документа.

→ [основы](basics.ru.md#документы-и-индекс)

</details>

<details><summary>2. Зачем порог?</summary>

Не отвечать по посторонним фрагментам.

→ [основы](basics.ru.md#поиск)

</details>

<details><summary>3. Зачем `id` у источника?</summary>

Чтобы цитировать и проверять.

→ [основы](basics.ru.md#промпт-с-источниками)

</details>

<details><summary>4. Что проверяет код в ответе?</summary>

Что процитированные источники были переданы.

→ [продвинутая](advanced.ru.md#проверка-ссылок-и-отказ)

</details>

<details><summary>5. Как понять, что переиндексировать?</summary>

Сравнить хэши фрагментов.

→ [продвинутая](advanced.ru.md#инкрементальное-обновление)

</details>

<details><summary>6. Когда помогает поиск по словам?</summary>

Для точных терминов и имён.

→ [продвинутая](advanced.ru.md#гибридный-поиск)

</details>

<details><summary>7. Компромисс порога?</summary>

Пропуски против посторонних ответов.

→ [эксперт](expert.ru.md#оценка-и-порог)

</details>

<details><summary>8. Чем опасны две языковые версии?</summary>

Дублируются в топе и вытесняют другое.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>9. Где применять права?</summary>

На этапе поиска.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Что делать после смены модели эмбеддингов?</summary>

Переиндексировать всё.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [06 · Эмбеддинги](../../modules/06-embeddings/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [RAG с Claude](../../../claude/recipes/rag-with-claude/overview.ru.md)

## Источники

- [Semantic search](https://sbert.net/examples/sentence_transformer/applications/semantic-search/README.html)
- [Contextual Retrieval](https://www.anthropic.com/news/contextual-retrieval)
- [Retrieval-Augmented Generation paper](https://arxiv.org/abs/2005.11401)
