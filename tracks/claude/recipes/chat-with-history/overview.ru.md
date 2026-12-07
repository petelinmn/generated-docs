---
title: "Чат с Claude"
lang: ru
track: claude
kind: recipe
doc: overview
slug: chat-with-history
part: 1
levels: [1, 2, 3, 4]
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Чат с Claude

🌐 **Русский** · [English](overview.en.md)

> Рецепт: чат, который помнит разговор, показывает ответ по мере генерации и не переполняет контекст.

## Коротко

Messages API **не хранит состояние**: чтобы Claude «помнил», вы присылаете всю историю с каждым запросом. Чат — это список сообщений на вашей стороне плюс `system` с инструкциями. Для отзывчивости используют стриминг, для длинных разговоров — подсчёт токенов и обрезку или суммаризацию, для экономии — prompt caching. Примеры выполнены настоящим SDK против поддельного транспорта, без ключа и сети.

## Ключевые идеи

- История — ваша: добавляйте и реплику пользователя, и ответ.
- `system` — отдельный параметр, не сообщение с ролью.
- Ответ — список блоков; текст — в блоках `type == "text"`.
- Проверяйте `stop_reason`.
- Контекст конечен и платится каждый раз.
- После ошибки история должна остаться согласованной.

## Минимальный пример

```python
from fake import FakeAPI, message, text

api = FakeAPI(message([text("Hi Ann!")]), message([text("Your name is Ann.")]))
client = api.client()
history = []

def ask(question):
    history.append({"role": "user", "content": question})
    reply = client.messages.create(model="claude-sonnet-5-5", max_tokens=1024,
                                   system="You are a concise assistant.", messages=history)
    history.append({"role": "assistant", "content": reply.content})
    return "".join(b.text for b in reply.content if b.type == "text")

print(ask("My name is Ann."))
print(ask("What is my name?"))
for request in api.requests:
    print([m["role"] for m in request["messages"]])
```

```text
Hi Ann!
Your name is Ann.
['user']
['user', 'assistant', 'user']
```

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| Свой чат в приложении | этот цикл |
| Один вопрос — один ответ | без истории |
| Агент с инструментами и долгой работой | tool use или Agent SDK |
| Сессии с хранением на стороне Anthropic | Managed Agents |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | история сообщений, system prompt, стриминг |
| [2. Продвинутая теория](advanced.ru.md) | обрезка и подсчёт контекста, кэширование, ошибки, хранение сессий |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn claude chat-with-history level 5` |
| 6. Тесты | пока не создан — `/learn claude chat-with-history level 6` |

## Связанные материалы

- [02 · Messages API](../../modules/02-messages-api/overview.ru.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.ru.md)
- [13 · Компактизация и длинный контекст](../../modules/13-long-context/overview.ru.md)
- [Anthropic SDK](../../libraries/anthropic-sdk/overview.ru.md)
