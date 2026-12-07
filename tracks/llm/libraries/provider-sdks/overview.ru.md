---
title: "SDK провайдеров"
lang: ru
track: llm
kind: library
doc: overview
slug: provider-sdks
part: 1
levels: [1, 2, 3, 4]
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# SDK провайдеров

🌐 **Русский** · [English](overview.en.md)

> Официальные клиенты API языковых моделей: что они делают за вас и чем отличаются друг от друга.

## Коротко

SDK провайдера — это типизированный HTTP-клиент: аутентификация, сериализация, повторы, тайм-ауты, стриминг и исключения. Формы запросов у провайдеров похожи по смыслу, но различаются в деталях, поэтому в приложении полезна тонкая прослойка. Примеры используют настоящие SDK Anthropic и OpenAI с поддельным транспортом: ключ и сеть не нужны, ответы моделей придуманы.

## Ключевые идеи

- Ключ — только из окружения.
- Системные инструкции: `system` у Anthropic, `instructions` в OpenAI Responses.
- SDK сам повторяет временные ошибки.
- Проверяйте, не обрезан ли ответ.
- Считайте токены из `usage`.
- Имя модели — настройка, а не константа в коде.

## Минимальный пример

```python
import anthropic

client = anthropic.Anthropic()          # reads ANTHROPIC_API_KEY
reply = client.messages.create(model="claude-sonnet-5-5", max_tokens=1024,
                               messages=[{"role": "user", "content": "Hi"}])
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Один провайдер | его официальный SDK напрямую |
| Два провайдера, простые запросы | своя прослойка |
| Много провайдеров | библиотека-агрегатор или шлюз |
| Язык без SDK | HTTP напрямую, повторы пишете сами |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, первый запрос в двух SDK |
| [2. Продвинутая теория](advanced.ru.md) | ошибки, повторы, стриминг, своя прослойка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm provider-sdks level 5` |
| 6. Тесты | пока не создан — `/learn llm provider-sdks level 6` |

## Связанные материалы

- [03 · Работа с API](../../modules/03-llm-apis/overview.ru.md)
- [15 · LLM в production](../../modules/15-production/overview.ru.md)
- [Anthropic SDK](../../../claude/libraries/anthropic-sdk/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)
