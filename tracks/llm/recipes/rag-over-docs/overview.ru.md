---
title: "RAG по документации"
lang: ru
track: llm
kind: recipe
doc: overview
slug: rag-over-docs
part: 2
levels: [1, 2, 3, 4]
tags: [rag, retrieval, chunking, embeddings, citations]
versions: "sentence-transformers 6.3.0, all-MiniLM-L6-v2"
status: draft
updated: 2026-12-28
---

# RAG по документации

🌐 **Русский** · [English](overview.en.md)

> Рецепт: отвечать на вопросы по своей документации в markdown и показывать, откуда взят ответ.

## Коротко

RAG — это поиск нужных фрагментов и генерация ответа по ним. Для документации в markdown естественная единица — раздел: он осмыслен и имеет якорь для ссылки. Поиск здесь настоящий (модель `all-MiniLM-L6-v2` на CPU) на трёх маленьких учебных документах; языковая модель заменена функцией. Модель эмбеддингов англоязычная — для русской базы нужна многоязычная.

## Ключевые идеи

- Режьте по структуре документа.
- Источник фрагмента — часть данных.
- Нет релевантного — не звоните модели.
- Проверяйте, что процитированные источники существуют.
- Переиндексируйте только изменённое.
- Качество поиска измеряют отдельно от качества ответа.

## Минимальный пример

```text
markdown -> sections -> embeddings -> index
question -> embedding -> top k -> prompt with sources -> answer with citations
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Большая меняющаяся документация | RAG |
| Всё помещается в контекст | передать целиком и кэшировать |
| Нужен точный поиск по именам функций | полнотекстовый или гибридный поиск |
| Нужны вычисления по данным | запросы к БД, а не RAG |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | разбиение markdown, индекс, поиск и промпт со ссылками |
| [2. Продвинутая теория](advanced.ru.md) | инкрементальное обновление, гибридный поиск, оценка, отказ от ответа |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm rag-over-docs level 5` |
| 6. Тесты | пока не создан — `/learn llm rag-over-docs level 6` |

## Связанные материалы

- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [06 · Эмбеддинги](../../modules/06-embeddings/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [RAG с Claude](../../../claude/recipes/rag-with-claude/overview.ru.md)
- [Agentic RAG](../../modules/08a-agentic-rag/overview.ru.md)
