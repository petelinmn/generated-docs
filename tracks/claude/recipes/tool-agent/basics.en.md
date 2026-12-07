---
title: "An agent with tools: basics"
lang: en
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

# An agent with tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A real client is `anthropic.Anthropic()`; here `FakeAPI` returns scripted replies while the loop, requests and handling are real.

## The whole agent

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

## One tool step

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

The history grows: the question, a reply with `tool_use`, a user message with `tool_result`, the final answer.

## How to describe a tool

- A name is a verb and an object: `get_stock`, `create_order`.
- The description: what it does, when to call it, what it returns, its side effects.
- The schema: types, required fields, `enum` for choices, field descriptions.
- Return only what is needed: the result occupies context.

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Tool use](../../modules/07-tool-use/overview.en.md)
- [12 · Agents and subagents](../../modules/12-agents/overview.en.md)
- [16 · Security and compliance](../../modules/16-security/overview.en.md)
- [Chat with Claude](../chat-with-history/overview.en.md)

## Sources

- [Tool use overview](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview)
- [Define tools](https://platform.claude.com/docs/en/agents-and-tools/tool-use/define-tools)
- [Handle tool calls](https://platform.claude.com/docs/en/agents-and-tools/tool-use/handle-tool-calls)
- [Python SDK helpers](https://github.com/anthropics/anthropic-sdk-python/blob/main/helpers.md)
