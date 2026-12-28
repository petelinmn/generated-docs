---
title: "Контекст-инжиниринг"
lang: ru
track: llm
kind: module
doc: overview
slug: 12-context-engineering
part: 2
levels: [1, 2, 3, 4]
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-28
---

# Контекст-инжиниринг

🌐 **Русский** · [English](overview.en.md)

> Контекст-инжиниринг — это решение, что именно, в каком порядке и в каком объёме попадёт в окно модели на каждом шаге.

## Коротко

Модель видит только содержимое окна контекста ([модуль 01](../01-how-llms-work/overview.ru.md)). **Контекст-инжиниринг** — управление этим содержимым: бюджет токенов между инструкциями, документами, историей и примерами; сжатие длинных диалогов; порядок частей, дающий выигрыш от **кэширования промпта**; удаление дублей и шума. Лучший контекст — не самый большой, а самый релевантный.

## Ключевые идеи

- **Бюджет:** окно делится между частями, часть резервируется под ответ.
- **Приоритеты:** при нехватке места жертвуют наименее важным.
- **Сжатие:** старая история заменяется сводкой.
- **Кэширование:** стабильное начало запроса стоит дешевле при повторе.
- **Порядок:** статичное в начале, меняющееся в конце.
- **Релевантность:** лишнее не нейтрально, оно разбавляет внимание.
- **Измерение:** токены и стоимость логируются.

## Минимальный пример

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

При окне 2000 и резерве 500 под ответ не влезла история; при окне 1000 остались только система и вопрос. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Длинные диалоги и документы | бюджет и сжатие |
| Одинаковое начало у многих запросов | кэширование промпта |
| Короткий разовый запрос | не усложнять |

- ❌ Не кладите в окно «всё на всякий случай».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | бюджет, приоритеты, история |
| [2. Продвинутая теория](advanced.ru.md) | кэширование, сжатие, дедупликация |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 12-context-engineering level 5` |
| 6. Тесты | пока не созданы — `/learn llm 12-context-engineering level 6` |

## Связанные материалы

- Раньше: [01 · Как работают LLM](../01-how-llms-work/overview.ru.md), [07 · RAG](../07-rag/overview.ru.md), [08 · Агенты](../08-agents/overview.ru.md)
- В треке Claude: [Кэширование промптов](../../../claude/modules/05-prompt-caching/overview.ru.md), [Длинный контекст](../../../claude/modules/13-long-context/overview.ru.md)
- [Рецепт: чат-бот с историей](../../recipes/chat-with-history/overview.ru.md)
- Дальше: [12a · Harness engineering](../12a-harness-engineering/overview.ru.md), [08a · Agentic RAG](../08a-agentic-rag/overview.ru.md)
