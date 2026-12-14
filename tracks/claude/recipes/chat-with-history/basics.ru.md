---
title: "Чат с Claude: базовая теория"
lang: ru
track: claude
kind: recipe
doc: basics
slug: chat-with-history
part: 1
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Чат с Claude: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Настоящий клиент — это `anthropic.Anthropic()` (ключ берётся из переменной окружения `ANTHROPIC_API_KEY`). Здесь сеть заменяет поддельный транспорт `FakeAPI`, который возвращает заготовленные ответы: тексты ответов выдуманы, а поведение SDK и форма запросов настоящие.

## Два хода разговора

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

Второй запрос содержит три сообщения: без этого модель не узнала бы имя.

## Стриминг

```python
from fake import FakeAPI, message, text

api = FakeAPI(message([text("Streaming arrives piece by piece.")], output_tokens=7))
client = api.client()

with client.messages.stream(model="claude-sonnet-5-5", max_tokens=1024,
                            messages=[{"role": "user", "content": "Say something"}]) as stream:
    for piece in stream.text_stream:
        print(repr(piece), end=" ")
    final = stream.get_final_message()
print()
print(final.stop_reason, final.usage.output_tokens)
```

```text
'Streaming' ' arrives' ' piece' ' by' ' piece.' 
end_turn 7
```

`text_stream` отдаёт куски текста, `get_final_message()` — собранное сообщение с `stop_reason` и `usage`; его и добавляют в историю.

## Причины остановки

| `stop_reason` | Что делать |
|---|---|
| `end_turn` | обычный ответ |
| `max_tokens` | ответ обрезан: увеличить лимит или попросить продолжить |
| `tool_use` | выполнить инструмент и вернуть `tool_result` |
| `stop_sequence` | встретилась ваша стоп-строка |
| `pause_turn` | отправить ответ обратно, чтобы продолжить |
| `refusal` | модель отказалась: не повторять тот же запрос бездумно |
| `model_context_window_exceeded` | исчерпано окно контекста |

> ⚠️ Проверить: значения `stop_reason` — по документации; здесь воспроизведены только `end_turn` и `max_tokens`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Messages API](../../modules/02-messages-api/overview.ru.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.ru.md)
- [13 · Компактизация и длинный контекст](../../modules/13-long-context/overview.ru.md)
- [Anthropic SDK](../../libraries/anthropic-sdk/overview.ru.md)

## Источники

- [Messages API](https://platform.claude.com/docs/en/api/messages)
- [Streaming messages](https://platform.claude.com/docs/en/build-with-claude/streaming)
- [Token counting](https://platform.claude.com/docs/en/build-with-claude/token-counting)
- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Handling stop reasons](https://platform.claude.com/docs/en/build-with-claude/handling-stop-reasons)
- [Python SDK](https://github.com/anthropics/anthropic-sdk-python)
