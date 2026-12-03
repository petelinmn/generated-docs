---
title: "Контекст-инжиниринг: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Контекст-инжиниринг: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/basics.ru.md#окно-контекста). Код запускался на Python 3.15; числа токенов в примерах заданы вручную.

## Что входит в окно

| Часть | Особенность |
|---|---|
| Системные инструкции | стабильные, высокий приоритет |
| Определения инструментов | стабильные, занимают токены каждый запрос |
| Документы и результаты поиска | объёмные, меняются |
| История | растёт с каждым ходом |
| Примеры | полезны, но дороги |
| Резерв под ответ | обязателен |

## Бюджет и приоритеты

```python
def allocate(window, reserve_answer, parts):
    # parts: list of (name, tokens, priority); lower priority number is kept first
    budget = window - reserve_answer
    kept, dropped = [], []
    for name, tokens, _ in sorted(parts, key=lambda p: p[2]):
        if tokens <= budget:
            kept.append(name)
            budget -= tokens
        else:
            dropped.append(name)
    return kept, dropped, budget

parts = [("system", 200, 0), ("question", 50, 0), ("docs", 900, 1), ("history", 600, 2), ("examples", 300, 3)]
print(allocate(2000, 500, parts))
print(allocate(1000, 500, parts))
```

```text
(['system', 'question', 'docs', 'examples'], ['history'], 50)
(['system', 'question'], ['docs', 'history', 'examples'], 250)
```

Части отсортированы по приоритету: система и вопрос — всегда; затем документы, история, примеры. В первом запуске история (600) не влезла, но менее приоритетные примеры (300) поместились в остаток. Решите, допустимо ли такое: иногда лучше обрезать, а не пропускать целиком.

## История

История — главный источник роста. Варианты: хранить последние N ходов, сжимать старые в сводку ([модуль 08](../08-agents/basics.ru.md#память)), выносить факты во внешнее хранилище и подтягивать поиском ([модуль 07](../07-rag/overview.ru.md)).

## Типичные ошибки новичков

- ❌ Не оставить резерв под ответ → ✅ вычесть из окна.
- ❌ Считать слова, а не токены → ✅ использовать счётчик токенов провайдера.
- ❌ Копить историю без предела → ✅ политика обрезки.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [11 · Локальные модели](../11-local-models/overview.ru.md)

## Источники

- [Prompt caching — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)
