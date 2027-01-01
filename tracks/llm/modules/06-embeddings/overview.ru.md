---
title: "Эмбеддинги и векторный поиск"
lang: ru
track: llm
kind: module
doc: overview
slug: 06-embeddings
part: 1
levels: [1, 2, 3, 4]
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-07
---

# Эмбеддинги и векторный поиск

🌐 **Русский** · [English](overview.en.md)

> Эмбеддинг превращает текст в вектор так, что близкие по смыслу тексты оказываются рядом; поиск по смыслу — это поиск ближайших векторов.

## Коротко

**Эмбеддинг** (embedding) — вектор чисел, который специальная модель строит для текста. Похожие по смыслу тексты дают близкие векторы; близость меряют, например, **косинусным сходством**. Поиск по смыслу: превратить запрос в вектор и найти ближайшие векторы документов. Длинные тексты перед этим режут на **чанки**.

## Ключевые идеи

- **Вектор — отпечаток смысла**, а не слов.
- **Косинусное сходство** сравнивает направление, а не длину.
- **Запрос и документы** кодируются одной моделью.
- **Чанки** с перекрытием сохраняют контекст на границах.
- **Эмбеддинги разных моделей несовместимы.**
- **Векторный индекс** ускоряет поиск на больших объёмах (приближённо).
- **Поиск возвращает кандидатов**, а не ответ: дальше их читает модель или человек.

## Минимальный пример

```python
import math

DOCS = {
    "cats": [0.9, 0.1, 0.0],
    "kittens": [0.85, 0.2, 0.05],
    "cars": [0.1, 0.9, 0.2],
    "engines": [0.05, 0.8, 0.4],
}

def cosine(a, b):
    dot = sum(x * y for x, y in zip(a, b))
    return dot / (math.hypot(*a) * math.hypot(*b))

def search(query_vec, k=2):
    ranked = sorted(DOCS, key=lambda d: -cosine(query_vec, DOCS[d]))
    return [(d, round(cosine(query_vec, DOCS[d]), 3)) for d in ranked[:k]]

print(search([0.88, 0.15, 0.02]))
print(search([0.1, 0.85, 0.3]))
print("scaled vector same score:", round(cosine([1, 2, 3], [2, 4, 6]), 3))
```

```text
[('cats', 0.998), ('kittens', 0.997)]
[('cars', 0.993), ('engines', 0.991)]
scaled vector same score: 1.0
```

Векторы здесь придуманные, трёхмерные: настоящие имеют сотни и тысячи измерений. Запрос про кошек нашёл `cats` и `kittens`, про машины — `cars` и `engines`. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Поиск по смыслу, синонимы, перефразировки | эмбеддинги |
| Точные идентификаторы, коды, имена | поиск по ключевым словам |
| Мало документов | можно положить всё в контекст ([модуль 01](../01-how-llms-work/overview.ru.md)) |

- ❌ Не смешивайте векторы разных моделей в одном индексе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вектор, сходство, поиск |
| [2. Продвинутая теория](advanced.ru.md) | чанки, индексы, гибридный поиск, оценка |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 06-embeddings level 5` |
| 6. Тесты | пока не созданы — `/learn llm 06-embeddings level 6` |

## Связанные материалы

- Раньше: [01 · Как работают LLM](../01-how-llms-work/overview.ru.md), [05 · Tool use](../05-tool-use/overview.ru.md)
- В треке Claude: [Документы и цитаты](../../../claude/modules/06-documents-and-citations/overview.ru.md)
- [Ollama](../../libraries/ollama/overview.ru.md)
- [sentence-transformers](../../libraries/sentence-transformers/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [pgvector](../../libraries/pgvector/overview.ru.md)
- [Рецепт: RAG по документации](../../recipes/rag-over-docs/overview.ru.md)
- [05 · Эмбеддинги и векторный поиск (.NET AI)](../../../dotnet-ai/modules/05-embeddings-and-vector-search/overview.ru.md)
