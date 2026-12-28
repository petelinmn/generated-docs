---
title: "Agent frameworks"
lang: en
track: llm
kind: library
doc: overview
slug: agent-frameworks
part: 2
levels: [1, 2, 3, 4]
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-28
---

# Agent frameworks

🌐 [Русский](overview.ru.md) · **English**

> An overview: what an agent framework adds to a plain loop and when it is justified.

## In short

The core of an agent is ten lines: ask the model, run the tool, return the result, repeat. A framework adds what surrounds it: persisted state, pauses for approval, transition graphs, tracing, retries, several agents. Here those mechanisms are shown in plain Python with a stub model; the frameworks themselves were not run, and their descriptions are a pointer rather than a reference.

## Key ideas

- Start with your own loop.
- A fixed path is more reliable than a deciding agent.
- A long-running agent needs state that survives a restart.
- Dangerous actions go through approval.
- Without tracing an agent cannot be debugged.

## Minimal example

```python
for _ in range(max_steps):
    reply = model(messages)
    if reply.done:
        break
    messages.append(run_tool(reply.call))
```

## When to use and when not

| Situation | Choice |
|---|---|
| A few tools, one request | your own loop or the SDK's tool runner |
| Known steps | ordinary code or a graph |
| Long processes with pauses | a framework with checkpoints or a workflow engine |
| A coding and file agent | the provider's Agent SDK |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | your own loop and what a framework adds |
| [2. Advanced theory](advanced.en.md) | state, pause and resume, several agents, selection criteria |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm agent-frameworks level 5` |
| 6. Tests | not created yet — `/learn llm agent-frameworks level 6` |

## Related materials

- [08 · Agents](../../modules/08-agents/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
- [An agent with tools](../../recipes/agent-with-tools/overview.en.md)
- [Claude Agent SDK](../../../claude/libraries/agent-sdk/overview.en.md)
- [Harness engineering](../../modules/12a-harness-engineering/overview.en.md)
