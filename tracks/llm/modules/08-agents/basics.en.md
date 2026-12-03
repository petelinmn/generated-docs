---
title: "Agents: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 08-agents
part: 2
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-03
---

# Agents: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 05](../05-tool-use/overview.en.md). The model in the examples is a scripted stub; the code was run on Python 3.15.

## The agent loop

1. The model receives the goal and the accumulated observations.
2. It picks an action: call a tool or finish.
3. The code executes the action and adds the result to the observations.
4. Repeat until finished or the limit.

```python
def scripted_planner(goal, observations):
    # stand-in for a model: plan is fixed, next step depends on observations so far
    plan = ["search", "calculate", "finish"]
    return plan[len(observations)] if len(observations) < len(plan) else "finish"

ACTIONS = {
    "search": lambda: "price=40, qty=3",
    "calculate": lambda: str(40 * 3),
    "finish": lambda: "done",
}

def run_agent(goal, max_steps=5):
    observations, trace = [], []
    for step in range(1, max_steps + 1):
        action = scripted_planner(goal, observations)
        result = ACTIONS[action]()
        trace.append((step, action, result))
        if action == "finish":
            return observations, trace
        observations.append(result)
    raise RuntimeError("step limit reached")

obs, trace = run_agent("total cost")
for t in trace:
    print(t)
print("observations:", obs)
```

```text
(1, 'search', 'price=40, qty=3')
(2, 'calculate', '120')
(3, 'finish', 'done')
observations: ['price=40, qty=3', '120']
```

The trace (`trace`) shows every step: it is kept in logs and is the main debugging tool.

## Planning

Two approaches: first make a plan and execute it (revising on failure), or decide step by step looking at the result. A plan is easier to check, step-by-step is more flexible.

## Memory

Working memory is the context ([module 01](../01-how-llms-work/basics.en.md#the-context-window)). When it grows, old turns are replaced by a summary:

```python
def compact(messages, keep_last, summarize):
    # long-term memory by summarizing old turns; recent turns stay verbatim
    if len(messages) <= keep_last:
        return messages
    old, recent = messages[:-keep_last], messages[-keep_last:]
    return [{"role": "system", "content": "Summary: " + summarize(old)}] + recent

history = [{"role": "user", "content": f"msg {i}"} for i in range(1, 7)]
short = compact(history, 2, lambda old: f"{len(old)} earlier messages")
for m in short:
    print(m["role"], "|", m["content"])
print(len(history), "->", len(short))
```

```text
system | Summary: 4 earlier messages
user | msg 5
user | msg 6
6 -> 3
```

Six messages became three: a summary and the last two. What the summary lost is lost for the model.

## Common beginner mistakes

- ❌ An agent where a chain would do → ✅ the simple solution.
- ❌ No step limit → ✅ a limit.
- ❌ No trace → ✅ log the steps.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [07 · RAG](../07-rag/overview.en.md)

## Sources

- [Building effective agents — Anthropic](https://www.anthropic.com/engineering/building-effective-agents)
- [ReAct: Synergizing Reasoning and Acting in Language Models (Yao et al., 2022)](https://arxiv.org/abs/2210.03629)
