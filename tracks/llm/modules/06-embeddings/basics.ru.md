---
title: "Эмбеддинги: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 06-embeddings
part: 1
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-03
---

# Эмбеддинги: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/overview.ru.md). Векторы в примерах игрушечные, вызовов моделей нет; код запускался на Python 3.15.

## Что такое эмбеддинг

Модель эмбеддингов принимает текст и возвращает вектор фиксированной длины. Это не генеративная модель: она ничего не отвечает, а только кодирует. Размерность и качество зависят от модели.

## Косинусное сходство

Сходство — косинус угла между векторами: от −1 до 1, чем ближе к 1, тем ближе по смыслу. Длина вектора не важна:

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

Вектор `[1, 2, 3]` и его удвоение дают сходство 1.0. Для нормализованных векторов косинус равен скалярному произведению.

## Поиск

1. Заранее закодировать документы и сохранить векторы.
2. Закодировать запрос **той же моделью**.
3. Взять `k` документов с наибольшим сходством.

## Чанки

Документ режут на куски, подходящие по размеру модели и смыслу. Небольшое перекрытие сохраняет предложения на границах:

```python
def chunk(words, size, overlap):
    step = size - overlap
    return [words[i:i + size] for i in range(0, max(len(words) - overlap, 1), step)]

text = "one two three four five six seven eight nine ten".split()
for c in chunk(text, 4, 1):
    print(" ".join(c))
```

```text
one two three four
four five six seven
seven eight nine ten
```

Каждый следующий чанк начинается с последнего слова предыдущего. Размер в примере — слова; в практике считают токены ([модуль 01](../01-how-llms-work/basics.ru.md#токены)).

## Типичные ошибки новичков

- ❌ Смешивать модели → ✅ одна модель на индекс.
- ❌ Резать посреди мысли → ✅ перекрытие и границы по смыслу.
- ❌ Ждать точного совпадения → ✅ поиск возвращает похожее.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [05 · Tool use](../05-tool-use/overview.ru.md)

## Источники

- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
- [Cosine similarity — Wikipedia](https://en.wikipedia.org/wiki/Cosine_similarity)
