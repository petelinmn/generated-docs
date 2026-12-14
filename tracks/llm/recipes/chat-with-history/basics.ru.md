---
title: "Чат-бот с историей: базовая теория"
lang: ru
track: llm
kind: recipe
doc: basics
slug: chat-with-history
part: 1
tags: [chat, conversation-history, context-window, streaming, sqlite]
versions: "Python 3.12+, SmolLM2 tokenizer"
status: draft
updated: 2026-12-07
---

# Чат-бот с историей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Заглушка отвечает только по тому, что видит в сообщениях, — так видна роль истории.

## История

```python
# stub.py
def model(messages):
    """Stands for any chat API: answers from what it can see in the messages."""
    text = " ".join(m["content"] for m in messages)
    last = messages[-1]["content"]
    if "my name" in last.lower() and last.endswith("?"):
        return "Your name is Ann." if "Ann" in text else "I don't know your name."
    return "Noted."
```

```python
from stub import model

SYSTEM = {"role": "system", "content": "You are a concise assistant."}


def ask(history, question):
    history.append({"role": "user", "content": question})
    answer = model([SYSTEM, *history])
    history.append({"role": "assistant", "content": answer})
    return answer


history = []
print(ask(history, "My name is Ann."))
print(ask(history, "What is my name?"))
print(ask([], "What is my name?"))
```

```text
Noted.
Your name is Ann.
I don't know your name.
```

С пустой историей имя неизвестно: никакой памяти «внутри модели» между запросами нет.

## Стриминг

```python
def stream(answer):
    for word in answer.split(" "):          # stands for chunks arriving from the API
        yield word + " "


def ask(history, question):
    history.append({"role": "user", "content": question})
    parts = []
    try:
        for chunk in stream("Streaming keeps the user informed."):
            parts.append(chunk)
            print(repr(chunk), end=" ")
    except Exception:
        history.pop()                        # an unfinished turn must not stay
        raise
    history.append({"role": "assistant", "content": "".join(parts).strip()})


history = []
ask(history, "Why stream?")
print()
print(history[-1]["content"])
```

```text
'Streaming ' 'keeps ' 'the ' 'user ' 'informed. ' 
Streaming keeps the user informed.
```

Показывайте куски сразу, а в историю кладите только законченный ответ.

## Роли

| Роль | Что содержит |
|---|---|
| `system` | правила поведения, задаёт приложение |
| `user` | ввод человека |
| `assistant` | ответы модели |
| `tool` | результаты инструментов |

Текст пользователя не должен попадать в `system`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Работа с API](../../modules/03-llm-apis/overview.ru.md)
- [12 · Контекст-инжиниринг](../../modules/12-context-engineering/overview.ru.md)
- [SDK провайдеров](../../libraries/provider-sdks/overview.ru.md)
- [Чат с Claude](../../../claude/recipes/chat-with-history/overview.ru.md)

## Источники

- [OpenAI conversation state](https://platform.openai.com/docs/guides/conversation-state)
- [Anthropic Messages API](https://platform.claude.com/docs/en/api/messages)
- [Chat templates](https://huggingface.co/docs/transformers/chat_templating)
- [Python sqlite3](https://docs.python.org/3/library/sqlite3.html)
