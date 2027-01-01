---
title: "Работа с API LLM"
lang: ru
track: llm
kind: module
doc: overview
slug: 03-llm-apis
part: 1
levels: [1, 2, 3, 4]
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-07
---

# Работа с API LLM

🌐 **Русский** · [English](overview.en.md)

> LLM по API — это обычный HTTP-запрос с историей сообщений; надёжность дают потоковый вывод, повторы с задержкой и учёт токенов.

## Коротко

Провайдеры дают HTTP API: вы отправляете модель, сообщения и параметры, получаете ответ целиком или потоком. Форматы у провайдеров похожи, но различаются деталями (где лежит системное сообщение, обязателен ли `max_tokens`). Сетевые вызовы ненадёжны, поэтому нужны повторы с экспоненциальной задержкой, таймауты и учёт стоимости.

## Ключевые идеи

- **Запрос без состояния:** вся история отправляется каждый раз.
- **Системное сообщение** передаётся по-разному у разных провайдеров.
- **Потоковый вывод** (SSE) показывает ответ по мере генерации.
- **Лимиты и ошибки 429/5xx** обрабатывают повтором с задержкой и джиттером.
- **Стоимость = входные и выходные токены × цена**, и история удорожает диалог.
- **Ключи API — секреты:** только через переменные окружения.
- **Тесты не ходят в сеть:** клиент подменяют заглушкой.

## Минимальный пример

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

Эти запросы — только данные, сеть не вызывается. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Вызов модели из своего кода | API провайдера или SDK |
| Нужен только чат для себя | готовый чат-клиент |
| Нужна независимость от провайдера | тонкий собственный слой над API |

- ❌ Не храните ключ в коде и репозитории.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | форма запроса, роли, параметры, ключи |
| [2. Продвинутая теория](advanced.ru.md) | потоковый вывод, повторы, стоимость |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 03-llm-apis level 5` |
| 6. Тесты | пока не созданы — `/learn llm 03-llm-apis level 6` |

## Связанные материалы

- [Мультимодальность](../06a-multimodality/overview.ru.md)
- Раньше: [01 · Как работают LLM](../01-how-llms-work/overview.ru.md), [02 · Промпт-инжиниринг](../02-prompt-engineering/overview.ru.md)
- В треке Claude: [Messages API](../../../claude/modules/02-messages-api/overview.ru.md)
- В Python: [Управление потоком и функции](../../../python/modules/03-control-flow-and-functions/overview.ru.md)
- [SDK провайдеров](../../libraries/provider-sdks/overview.ru.md)
- [Рецепт: чат-бот с историей](../../recipes/chat-with-history/overview.ru.md)
- [01 · Первый чат (.NET AI)](../../../dotnet-ai/modules/01-first-chat/overview.ru.md)
