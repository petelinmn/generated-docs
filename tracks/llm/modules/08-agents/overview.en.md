---
title: "Agents"
lang: en
track: llm
kind: module
doc: overview
slug: 08-agents
part: 2
levels: [1, 2, 3, 4]
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-28
---

# Agents

🌐 [Русский](overview.ru.md) · **English**

> An agent is a loop in which the model itself picks the next step, calls tools and looks at the result until the goal is reached or a limit triggers.

## In short

An **agent** is a system where the model controls the course of execution: it plans, picks actions ([tool use](../05-tool-use/overview.en.md)), observes the result and decides what next. Unlike a fixed chain of steps, the path is decided by the model. This is flexible but less predictable and more expensive, so an agent is needed only where the number of steps is unknown in advance.

## Key ideas

- **The loop:** decide → act → observe → repeat.
- **A limit on steps, time and money** is mandatory.
- **Planning:** an explicit plan or step-by-step decisions.
- **Memory:** the working context plus short summaries of the old.
- **Simple beats complex:** a fixed chain is more reliable than an agent.
- **Safeguards:** rights, confirmations, logs.
- **Multi-agent** adds complexity: needed when roles really differ.

## Minimal example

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

The stub planner picks steps by the accumulated observations; the loop ends with the `finish` action. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| The steps are known in advance | a fixed chain |
| The number and order of steps depend on results | an agent |
| Critical irreversible actions | a human in the loop |

- ❌ Do not start with an agent if one model call is enough.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the loop, planning, memory |
| [2. Advanced theory](advanced.en.md) | patterns, limits, evaluation |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 08-agents level 5` |
| 6. Tests | not created yet — `/learn llm 08-agents level 6` |

## Related materials

- Before: [05 · Tool use](../05-tool-use/overview.en.md), [07 · RAG](../07-rag/overview.en.md)
- In the Claude track: [Agents](../../../claude/modules/12-agents/overview.en.md)
- Security: [16 · LLM security](../16-security/overview.en.md)
- [Agent frameworks](../../libraries/agent-frameworks/overview.en.md)
- [Recipe: an agent with tools](../../recipes/agent-with-tools/overview.en.md)
- Next: [08a · Agentic RAG](../08a-agentic-rag/overview.en.md), [12a · Harness engineering](../12a-harness-engineering/overview.en.md)
- [08 · Agents (.NET AI)](../../../dotnet-ai/modules/08-agents/overview.en.md)
- [09 · Workflows of several agents (.NET AI)](../../../dotnet-ai/modules/09-workflows/overview.en.md)
