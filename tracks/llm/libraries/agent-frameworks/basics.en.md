---
title: "Agent frameworks: basics"
lang: en
track: llm
kind: library
doc: basics
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Agent frameworks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Before choosing a framework, write the loop yourself once.

## The whole loop

```python
# loop.py
def run(model, tools, task, max_steps=5):
    messages = [{"role": "user", "content": task}]
    for _ in range(max_steps):
        reply = model(messages)
        if "answer" in reply:
            return reply["answer"], messages
        result = tools[reply["tool"]](**reply["args"])
        messages.append({"role": "tool", "name": reply["tool"], "content": result})
    raise RuntimeError("step limit")
```

```python
# stub.py
def model(messages):
    """Stands for an LLM: looks up the price, then multiplies it, then answers."""
    done = [m for m in messages if m["role"] == "tool"]
    if not done:
        return {"tool": "price", "args": {"item": "pen"}}
    if len(done) == 1:
        return {"tool": "multiply", "args": {"a": done[0]["content"], "b": 3}}
    return {"answer": f"3 pens cost {done[1]['content']}"}


TOOLS = {"price": lambda item: {"pen": 2}[item], "multiply": lambda a, b: a * b}
```

```python
from loop import run
from stub import TOOLS, model

answer, messages = run(model, TOOLS, "How much are 3 pens?")
print(answer)
print([m.get("name", m["role"]) for m in messages])
```

```text
3 pens cost 6
['user', 'price', 'multiply']
```

## What a framework adds

| Feature | Why |
|---|---|
| Tool schemas from types | fewer hand-written schemas |
| State checkpoints | resuming after a failure or pause |
| Human-in-the-loop | approving actions |
| A graph or workflow | predictable transitions |
| Tracing | seeing every step and its cost |
| Several agents | separating roles and context |

## The main frameworks

| Framework | Focus |
|---|---|
| LangGraph | stateful graphs with pauses |
| Pydantic AI | typed agents in Python |
| OpenAI Agents SDK | a light loop with handoffs between agents |
| Claude Agent SDK | the loop and tools of Claude Code |
| Microsoft Agent Framework | .NET and Python, successor of AutoGen and Semantic Kernel |
| LlamaIndex | agents around retrieval over your data |

> ⚠️ Check: the frameworks were not installed or run; their features and names change quickly — check the documentation before choosing.

## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Agents](../../modules/08-agents/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
- [An agent with tools](../../recipes/agent-with-tools/overview.en.md)
- [Claude Agent SDK](../../../claude/libraries/agent-sdk/overview.en.md)

## Sources

- [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents)
- [LangGraph](https://docs.langchain.com/oss/python/langgraph/overview)
- [Pydantic AI](https://ai.pydantic.dev/)
- [OpenAI Agents SDK](https://openai.github.io/openai-agents-python/)
- [Claude Agent SDK](https://platform.claude.com/docs/en/agent-sdk/overview)
- [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/overview/agent-framework-overview)
