---
title: "Работа с API LLM: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-03
---

# Работа с API LLM: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/overview.ru.md) и [модуль 02](../02-prompt-engineering/overview.ru.md). Код запускался на Python 3.15 без сети.

## Форма запроса

| Поле | Смысл |
|---|---|
| `model` | идентификатор модели |
| `messages` | история: роли `user` и `assistant` |
| системное сообщение | постоянные правила (у разных провайдеров по-разному) |
| `max_tokens` | предел длины ответа |
| `temperature` и др. | параметры выборки ([модуль 01](../01-how-llms-work/basics.ru.md#выборка-и-температура)) |

Сравнение двух стилей (идентификатор модели здесь условный):

```python
import json

def anthropic_style(model, system, user, max_tokens):
    # system is a top-level field; max_tokens is required
    return {"model": model, "max_tokens": max_tokens, "system": system,
            "messages": [{"role": "user", "content": user}]}

def openai_style(model, system, user):
    # system is just the first message
    return {"model": model,
            "messages": [{"role": "system", "content": system},
                         {"role": "user", "content": user}]}

a = anthropic_style("<model>", "Be brief.", "Hi", 256)
o = openai_style("<model>", "Be brief.", "Hi")
print(json.dumps(a))
print(json.dumps(o))
print("same messages count:", len(a["messages"]), len(o["messages"]))
```

```text
{"model": "<model>", "max_tokens": 256, "system": "Be brief.", "messages": [{"role": "user", "content": "Hi"}]}
{"model": "<model>", "messages": [{"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}]}
same messages count: 1 2
```

В стиле Anthropic Messages API системная инструкция — отдельное поле верхнего уровня, а `max_tokens` обязателен; в стиле OpenAI Chat Completions система — первое сообщение. Точные поля сверяйте с документацией ([Claude](../../../claude/modules/02-messages-api/overview.ru.md)).

## Без состояния

Сервер не помнит предыдущих запросов: вы отправляете всю историю заново, ответ ассистента добавляете в неё сами. Поэтому длинный диалог дорожает ([экономика токенов](../01-how-llms-work/advanced.ru.md#экономика-токенов)).

## Ключи и безопасность

- Ключ — секрет: переменная окружения или менеджер секретов, не код и не репозиторий.
- Не отправляйте ключ в браузер: вызывайте API с сервера.
- Ограничивайте права и бюджет ключа.

## SDK или сырой HTTP

SDK провайдера берёт на себя аутентификацию, повторы, типы и потоковый вывод. Сырой HTTP нужен для понимания и редких случаев.

## Типичные ошибки новичков

- ❌ Ключ в коде → ✅ переменная окружения.
- ❌ Ждать, что сервер помнит диалог → ✅ слать историю.
- ❌ Не задать лимит ответа → ✅ задать `max_tokens` осознанно.
- ❌ Вызывать настоящий API в тестах → ✅ заглушка.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Промпт-инжиниринг](../02-prompt-engineering/overview.ru.md)

## Источники

- [Messages API — Anthropic](https://docs.anthropic.com/en/api/messages)
- [Chat Completions — OpenAI API reference](https://platform.openai.com/docs/api-reference/chat)
