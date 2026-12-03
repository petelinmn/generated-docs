---
title: "Контекст-инжиниринг: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Контекст-инжиниринг: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## Кэширование промпта

Провайдеры могут кэшировать **префикс** запроса: повторный запрос с тем же началом обрабатывается дешевле и быстрее. Выгода есть, только если начало совпадает дословно, поэтому стабильные части ставят первыми, меняющиеся — последними:

```python
def common_prefix_len(a, b):
    n = 0
    for x, y in zip(a, b):
        if x != y:
            break
        n += 1
    return n

STATIC = ["system rules", "tool definitions", "reference doc"]

def build(dynamic, order):
    return STATIC + dynamic if order == "static-first" else dynamic + STATIC

r1, r2 = ["question one"], ["question two"]
print("static first:", common_prefix_len(build(r1, "static-first"), build(r2, "static-first")))
print("dynamic first:", common_prefix_len(build(r1, "dynamic-first"), build(r2, "dynamic-first")))
```

```text
static first: 3
dynamic first: 0
```

При порядке «статичное первым» общий префикс 3 элемента, при «меняющееся первым» — 0: кэш не сработал бы. Условия, цены и сроки жизни кэша зависят от провайдера ([кэширование у Claude](../../../claude/modules/05-prompt-caching/overview.ru.md)).

## Сжатие и дедупликация

Повторы в истории — шум. Простая дедупликация убирает дубли по нормализованному тексту:

```python
def dedupe_messages(messages):
    seen, out = set(), []
    for m in messages:
        key = (m["role"], m["content"].strip().lower())
        if key not in seen:
            seen.add(key)
            out.append(m)
    return out

msgs = [{"role": "user", "content": "Hi"}, {"role": "user", "content": " hi "},
        {"role": "assistant", "content": "Hello"}, {"role": "user", "content": "Hi"}]
print(len(msgs), "->", len(dedupe_messages(msgs)))
```

```text
4 -> 2
```

Из четырёх сообщений осталось два; сообщения разных ролей с одним текстом не считаются дублями. Сжатие через сводку теряет детали ([модуль 08](../08-agents/expert.ru.md#подвохи)): храните важные факты отдельно.

## Положение в контексте

Важное ставьте в начало или конец ([Lost in the Middle](../01-how-llms-work/advanced.ru.md#контекст-длина-и-внимание)); длинные документы — перед вопросом, инструкции — стабильно.

## Измерение

Логируйте число входных и выходных токенов на запрос, долю попаданий кэша, долю окна, занятую каждой частью. Это показывает, что съедает бюджет.

## Лучшие практики

- Стабильное в начало, меняющееся в конец.
- Резерв под ответ.
- Политика обрезки истории.
- Только релевантные документы.

## Частые ошибки

- ❌ Динамическая метка времени в начале промпта → ✅ в конец или убрать.
- ❌ Сводки без проверки потерь → ✅ хранить ключевые факты.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Prompt caching — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)
