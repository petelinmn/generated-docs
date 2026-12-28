---
title: "An agent with tools"
lang: en
track: llm
kind: recipe
doc: overview
slug: agent-with-tools
part: 2
levels: [1, 2, 3, 4]
tags: [agents, tool-use, sandbox, path-traversal, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-28
---

# An agent with tools

🌐 [Русский](overview.ru.md) · **English**

> Recipe: an agent that searches files, reads them, calculates and writes — without exceeding its rights.

## In short

An agent is a model choosing tools in a loop. Reliability and safety come not from the prompt but from the code of the tools and loop: argument checks, a path sandbox, approval of changes, a step limit, a log. Scripts and functions stand for the model here, so the whole loop is tested without an API.

## Key ideas

- Never `eval` a string from a model.
- Check paths after resolving them.
- Changes require approval.
- An error goes back to the model rather than crashing the loop.
- A tool result is untrusted text.

## Minimal example

```python
for _ in range(max_steps):
    reply = model(messages)
    if "answer" in reply:
        break
    messages.append(call(reply["tool"], reply["args"], approve, log))
```

## When to use and when not

| Situation | Solution |
|---|---|
| The path is not known in advance | an agent |
| The steps never change | ordinary code |
| Irreversible actions | an agent only with approval |
| Running arbitrary code | an isolated sandbox |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a calculator, search and files without holes |
| [2. Advanced theory](advanced.en.md) | a loop with limits, approvals, a log, tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm agent-with-tools level 5` |
| 6. Tests | not created yet — `/learn llm agent-with-tools level 6` |

## Related materials

- [08 · Agents](../../modules/08-agents/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [Agent frameworks](../../libraries/agent-frameworks/overview.en.md)
- [A tool agent with Claude](../../../claude/recipes/tool-agent/overview.en.md)
- [Harness engineering](../../modules/12a-harness-engineering/overview.en.md)
