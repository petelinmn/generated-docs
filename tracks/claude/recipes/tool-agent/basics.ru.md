---
title: "Агент с инструментами: базовая теория"
lang: ru
track: claude
kind: recipe
doc: basics
slug: tool-agent
part: 2
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Агент с инструментами: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Настоящий клиент — это `anthropic.Anthropic()`; здесь `FakeAPI` возвращает ответы по сценарию, а цикл, запросы и обработка настоящие.

## Агент целиком

```python
import json


TOOLS = [
    {"name": "get_stock", "description": "Return how many units of a product are in stock.",
     "input_schema": {"type": "object", "properties": {"sku": {"type": "string"}}, "required": ["sku"]}},
    {"name": "create_order", "description": "Order units of a product. Changes data.",
     "input_schema": {"type": "object", "properties": {"sku": {"type": "string"}, "qty": {"type": "integer"}},
                      "required": ["sku", "qty"]}},
]
STOCK = {"A1": 3, "B2": 0}
DANGEROUS = {"create_order"}


def get_stock(sku):
    if sku not in STOCK:
        raise ValueError(f"unknown sku {sku!r}")
    return {"sku": sku, "in_stock": STOCK[sku]}


def create_order(sku, qty):
    if not 0 < qty <= 10:
        raise ValueError("qty must be between 1 and 10")
    return {"ordered": qty, "sku": sku}


FUNCTIONS = {"get_stock": get_stock, "create_order": create_order}


def run_tool(block, approve):
    result = {"type": "tool_result", "tool_use_id": block.id}
    try:
        if block.name in DANGEROUS and not approve(block.name, block.input):
            raise PermissionError("the user rejected this action")
        result["content"] = json.dumps(FUNCTIONS[block.name](**block.input))
    except Exception as e:  # the model gets the error and can react
        result["content"] = f"{type(e).__name__}: {e}"
        result["is_error"] = True
    return result


def run_agent(client, question, approve=lambda name, args: False, max_steps=5):
    messages = [{"role": "user", "content": question}]
    for _ in range(max_steps):
        reply = client.messages.create(model="claude-sonnet-5-5", max_tokens=1024, tools=TOOLS, messages=messages)
        messages.append({"role": "assistant", "content": reply.content})
        if reply.stop_reason != "tool_use":
            return "".join(b.text for b in reply.content if b.type == "text"), messages
        results = [run_tool(b, approve) for b in reply.content if b.type == "tool_use"]
        messages.append({"role": "user", "content": results})
    raise RuntimeError("step limit reached")
```

## Один шаг с инструментом

```python
from agent import run_agent
from fake import FakeAPI, message, text, tool_use

api = FakeAPI(
    message([text("Let me check."), tool_use("t1", "get_stock", {"sku": "A1"})], stop_reason="tool_use"),
    message([text("There are 3 units of A1.")]))
answer, messages = run_agent(api.client(), "How many A1 do we have?")
print(answer)
for m in messages:
    kinds = [b["type"] if isinstance(b, dict) else b.type for b in m["content"]] if isinstance(m["content"], list) else "text"
    print(m["role"], kinds)
print(api.requests[1]["messages"][-1]["content"])
```

```text
There are 3 units of A1.
user text
assistant ['text', 'tool_use']
user ['tool_result']
assistant ['text']
[{'type': 'tool_result', 'tool_use_id': 't1', 'content': '{"sku": "A1", "in_stock": 3}'}]
```

История растёт: вопрос, ответ с `tool_use`, сообщение пользователя с `tool_result`, итоговый ответ.

## Как описать инструмент

- Имя — глагол и объект: `get_stock`, `create_order`.
- Описание: что делает, когда вызывать, что возвращает, какие есть побочные эффекты.
- Схема: типы, обязательные поля, `enum` для вариантов, описания полей.
- Возвращайте только нужное: результат занимает контекст.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Tool use](../../modules/07-tool-use/overview.ru.md)
- [12 · Агенты и subagents](../../modules/12-agents/overview.ru.md)
- [16 · Security и compliance](../../modules/16-security/overview.ru.md)
- [Чат с Claude](../chat-with-history/overview.ru.md)

## Источники

- [Tool use overview](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview)
- [Define tools](https://platform.claude.com/docs/en/agents-and-tools/tool-use/define-tools)
- [Handle tool calls](https://platform.claude.com/docs/en/agents-and-tools/tool-use/handle-tool-calls)
- [Python SDK helpers](https://github.com/anthropics/anthropic-sdk-python/blob/main/helpers.md)
