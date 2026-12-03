---
title: "Промпт-инжиниринг: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 02-prompt-engineering
part: 1
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-03
---

# Промпт-инжиниринг: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/overview.ru.md). Фрагменты запускались на Python 3.15 без сети; вместо модели используется заглушка.

## Из чего состоит промпт

| Часть | Зачем |
|---|---|
| Роль | задаёт точку зрения и тон |
| Задача | что именно сделать |
| Контекст | данные и ограничения, которых нет у модели |
| Примеры | показывают желаемый вход и выход |
| Формат | как оформить ответ |
| Правило на неопределённость | что делать, если ответа нет |

Шаблон из overview собирает эти части; пропущенное поле вызывает ошибку сразу, а не отправляет неполный промпт.

## Ясные инструкции

- Говорите, **что** делать, а не только чего не делать.
- Указывайте аудиторию, длину и формат.
- Одна задача на промпт; сложное — цепочкой шагов.
- Давайте критерии: «ответ в одно слово из списка: bug, question, request».

## Примеры (few-shot)

Несколько пар «вход — выход» передают формат и границы категорий. Пары кладут в историю сообщений:

```python
EXAMPLES = [
    ("The app crashes on login", "bug"),
    ("How do I change my password?", "question"),
    ("Please add dark mode", "request"),
]

def build_messages(instruction, examples, query):
    messages = [{"role": "system", "content": instruction}]
    for text, label in examples:
        messages.append({"role": "user", "content": text})
        messages.append({"role": "assistant", "content": label})
    messages.append({"role": "user", "content": query})
    return messages

msgs = build_messages("Classify the ticket: bug, question or request. One word.", EXAMPLES, "Export fails with error 500")
for m in msgs:
    print(f'{m["role"]:9} {m["content"]}')
print("messages:", len(msgs))
```

```text
system    Classify the ticket: bug, question or request. One word.
user      The app crashes on login
assistant bug
user      How do I change my password?
assistant question
user      Please add dark mode
assistant request
user      Export fails with error 500
messages: 8
```

Примеры должны быть разнообразными и охватывать пограничные случаи; одинаковые примеры «приучают» модель к одному ответу.

## Системное сообщение и пользовательское

Системное сообщение задаёт постоянные правила и роль, пользовательское — конкретный запрос. Как именно система передаётся, зависит от API ([модуль 03](../03-llm-apis/overview.ru.md)).

## Типичные ошибки новичков

- ❌ Расплывчатое «сделай хорошо» → ✅ критерии и формат.
- ❌ Всё в одном абзаце → ✅ разделы и теги.
- ❌ Проверка на одном примере → ✅ набор случаев.
- ❌ Просьба вспомнить факты → ✅ дать их в контексте.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [01 · Как работают LLM](../01-how-llms-work/overview.ru.md)

## Источники

- [Prompt engineering overview — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/overview)
- [Language Models are Few-Shot Learners (Brown et al., 2020)](https://arxiv.org/abs/2005.14165)
