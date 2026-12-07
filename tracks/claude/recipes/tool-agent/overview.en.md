---
title: "An agent with tools"
lang: en
track: claude
kind: recipe
doc: overview
slug: tool-agent
part: 2
levels: [1, 2, 3, 4]
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# An agent with tools

🌐 [Русский](overview.ru.md) · **English**

> Recipe: an agent that decides which functions to call while your code executes them safely.

## In short

The model runs no code: it **asks** for a tool with a `tool_use` block. Your program runs the function and returns a `tool_result`; the loop repeats until the model answers with text. A reliable agent adds: errors as `is_error`, argument validation, a step limit and confirmation of data-changing actions. The examples run the real SDK against a fake transport: the "model's" decisions are scripted.

## Key ideas

- A tool = a name, a description, a JSON input schema and your function.
- For every `tool_use` exactly one `tool_result` with the same id.
- All results of one reply go into one `user` message.
- A tool error is information for the model, not a crash.
- A step limit protects from loops and their bill.
- Permissions are checked by code, not by the model.

## Minimal example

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

## When to use and when not

| Task | Solution |
|---|---|
| A single structured answer | structured outputs |
| A few functions of your own | this loop or the tool runner |
| Files and commands as in Claude Code | the Agent SDK |
| Tools shared by many applications | an MCP server |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | tool definitions and the tool_use → tool_result loop |
| [2. Advanced theory](advanced.en.md) | errors, parallel calls, limits, confirmations |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn claude tool-agent level 5` |
| 6. Tests | not created yet — `/learn claude tool-agent level 6` |

## Related materials

- [07 · Tool use](../../modules/07-tool-use/overview.en.md)
- [12 · Agents and subagents](../../modules/12-agents/overview.en.md)
- [16 · Security and compliance](../../modules/16-security/overview.en.md)
- [Chat with Claude](../chat-with-history/overview.en.md)
