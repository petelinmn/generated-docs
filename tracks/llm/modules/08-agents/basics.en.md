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
updated: 2026-12-24
---

# Agents: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 05](../05-tool-use/overview.en.md). The model in the examples is a scripted stub; the code was run on Python 3.15.

## What this module is about

The question "how much does order A-101 cost with delivery?" needs several steps: find the order, find the rate for the country, add up. In [RAG](../07-rag/basics.en.md) the steps are set by code in advance. An agent is a program in which a model itself chooses the next step from what it has already learned. The module shows the agent loop, protection from looping, a trace of steps and memory that is compressed when the context grows. The running example is calculating the cost of an order with delivery. It builds on [module 05](../05-tool-use/basics.en.md) (tool calls and a step limit), [module 07](../07-rag/basics.en.md) (search as one of the steps) and [module 01](../01-how-llms-work/basics.en.md) (the context window is limited).

By the end of the module the reader can:

- tell an agent from a chain of steps set in advance;
- write an agent loop that stops by a limit and by a repeated call;
- keep a trace of steps and read it when debugging;
- compress history into a summary and name the price of it;
- decide whether a task needs an agent.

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

## An analogy: a courier with a navigator

A chain is a route written in advance: "go to the warehouse, then to the customer". An agent is a courier with a navigator: at each crossing it looks at what has changed (a traffic jam, a closed warehouse) and chooses the next turn. Flexibility is paid for with unpredictability: the courier may circle around the area. So it has a limit — at most N turns and a ban on driving the same circle twice — and a logbook from which the trip is analyzed afterwards.

```mermaid
flowchart TD
    G[goal] --> P[model chooses an action]
    P -->|tool call| X{limit or repeat?}
    X -->|no| T[run the tool]
    T --> O[observation to history]
    O --> P
    X -->|yes| S[stop]
    P -->|finish| A[answer]
```

## A scenario: order cost with delivery

Two tools: `get_order` returns the composition of an order and the country, `shipping_rate` — the country rate. The function `planner` stands in place of a model: it looks at the accumulated observations and returns the next action or `finish`. `run_agent` runs the loop, keeps a trace and stops in two cases: the step limit is exhausted or the same call is repeated. The script `agent.py` uses only the standard library (Python 3.13):

```python
import json

ORDERS = {"A-101": {"items": [("book", 2, 12.5), ("pen", 4, 1.5)], "country": "DE"}}
SHIPPING = {"DE": 4.9, "FR": 6.9}

def get_order(order_id):
    return ORDERS[order_id]

def shipping_rate(country):
    return SHIPPING[country]

TOOLS = {"get_order": get_order, "shipping_rate": shipping_rate}

def planner(goal, observations):
    """Stands in for a model: the next action depends on what was observed."""
    names = [o["tool"] for o in observations]
    if "get_order" not in names:
        return {"tool": "get_order", "args": {"order_id": "A-101"}}
    order = next(o["result"] for o in observations if o["tool"] == "get_order")
    if "shipping_rate" not in names:
        return {"tool": "shipping_rate", "args": {"country": order["country"]}}
    goods = sum(q * p for _, q, p in order["items"])
    rate = next(o["result"] for o in observations if o["tool"] == "shipping_rate")
    return {"finish": f"total = {goods + rate:.2f} (goods {goods:.2f} + shipping {rate})"}

def run_agent(goal, planner, max_steps=6):
    observations, trace = [], []
    for step in range(1, max_steps + 1):
        action = planner(goal, observations)
        if "finish" in action:
            trace.append((step, "finish", action["finish"]))
            return action["finish"], trace
        key = json.dumps(action, sort_keys=True)
        if any(t[3] == key for t in trace if len(t) > 3):
            trace.append((step, "stop", "same call repeated", key))
            return None, trace
        try:
            result = TOOLS[action["tool"]](**action["args"])
        except Exception as e:
            result = {"error": f"{type(e).__name__}: {e}"}
        observations.append({"tool": action["tool"], "result": result})
        trace.append((step, action["tool"], result, key))
    trace.append((max_steps, "stop", "step limit"))
    return None, trace

def show(trace):
    for t in trace:
        print("  ", t[:3])

print("1. a normal run")
answer, trace = run_agent("total for A-101", planner)
show(trace)
print("  answer:", answer)

print("2. a stuck planner repeats the same call")
def stuck(goal, obs):
    return {"tool": "shipping_rate", "args": {"country": "XX"}}
answer, trace = run_agent("x", stuck)
show(trace)

print("3. a planner that never finishes")
counter = iter(range(100))
def endless(goal, obs):
    return {"tool": "shipping_rate", "args": {"country": "DE" if next(counter) % 2 else "FR"}}
answer, trace = run_agent("x", endless, max_steps=4)
show(trace)

def compact(messages, keep_last, summarize):
    if len(messages) <= keep_last:
        return messages
    old, recent = messages[:-keep_last], messages[-keep_last:]
    return [{"role": "system", "content": "Summary: " + summarize(old)}] + recent

print("4. memory")
history = [{"role": "user", "content": f"msg {i}"} for i in range(1, 7)]
short = compact(history, 2, lambda old: f"{len(old)} earlier messages")
for m in short:
    print("  ", m["role"], "|", m["content"])
```

```text
1. a normal run
   (1, 'get_order', {'items': [('book', 2, 12.5), ('pen', 4, 1.5)], 'country': 'DE'})
   (2, 'shipping_rate', 4.9)
   (3, 'finish', 'total = 35.90 (goods 31.00 + shipping 4.9)')
  answer: total = 35.90 (goods 31.00 + shipping 4.9)
2. a stuck planner repeats the same call
   (1, 'shipping_rate', {'error': "KeyError: 'XX'"})
   (2, 'stop', 'same call repeated')
3. a planner that never finishes
   (1, 'shipping_rate', 6.9)
   (2, 'shipping_rate', 4.9)
   (3, 'stop', 'same call repeated')
4. memory
   system | Summary: 4 earlier messages
   user | msg 5
   user | msg 6
```

### Walkthrough

- Scenario 1: three steps. The planner first requested the order, then the rate for the country `DE` taken from the result of the first step and only then finished: `31.00 + 4.9 = 35.90`. The second step could not have been written in advance — the country became known only from an observation. That is the difference from a chain.
- Scenario 2: a "stuck" planner asks for a rate for the country `XX`. The tool returned an error as data (`KeyError`) and the planner repeated the same call. The second time `run_agent` stopped: "same call repeated". Without such a check a model not understanding the error would repeat the call up to the step limit — each time at a cost.
- Scenario 3: a planner alternates `FR` and `DE` and does not intend to finish. The stop worked on the third step because the call for `FR` repeated. The step limit is a backup fuse for the case when the calls are new every time (its work is shown by the first try in "Try it yourself").
- Scenario 4: memory. Six messages became three — a summary and the last two. A summary does not replace facts: what did not get into it a model will no longer see. So important data (identifiers, numbers) are kept in `recent` or in a separate storage and not only in a retelling.
- The trace `trace` is the main debugging tool: it shows which steps a model chose, what the tools returned and at which step everything went wrong. It is written to a log with the run identifier.

## When to use what

| Approach | Suits | Does not suit |
|---|---|---|
| an agent | the path to an answer is unknown in advance | the steps are known in advance |
| a chain of steps in code | predictability, cheaper, easier to test | adapting to results is needed |
| one model call with a tool ([module 05](../05-tool-use/basics.en.md)) | one or two steps | long tasks |
| RAG ([module 07](../07-rag/basics.en.md)) | an answer from documents | actions and calculations are needed |
| manual handling | rare risky operations | mass requests |

Comparison: an agent is a `while` loop with a non-deterministic choice of branch. Everything you know about limiting loops (limits, timeouts, idempotency) applies; and the simplest way is to write a chain first and move to an agent only when the branching cannot be described in code.

## Try it yourself

1. Run `run_agent("x", planner, max_steps=2)`. What is returned and what is in the trace?
2. Change the order country to `"FR"` and repeat scenario 1. What is the total?
3. Call `compact(history, 6, ...)` for six messages. What is returned?

<details>
<summary>Answers</summary>

1. `None` and the last trace record `(2, 'stop', 'step limit')`: two steps went to tools and none were left for the final. A limit is chosen with a margin.
2. `total = 37.90 (goods 31.00 + shipping 6.9)`: the planner took the country from an observation and the code did not need to change.
3. The original list unchanged: `len(messages) <= keep_last`, there is nothing to compress.

</details>

## Summary

- An agent is a loop in which a model chooses the next step from observations; a chain is steps set by code.
- The loop is always limited: a step limit, a ban on a repeated call, a timeout.
- Tool errors are returned as data; a trace of steps is needed for debugging.
- Memory is compressed into a summary but what was lost in it a model will not see.
- An agent is needed when the path is not known in advance; otherwise a chain is simpler.

**Next:** every tool still has to be connected to an agent by hand, separately for each application. A single protocol for connecting tools and data is in the module [MCP](../09-mcp/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [07 · RAG](../07-rag/overview.en.md)

## Sources

- [Building effective agents — Anthropic](https://www.anthropic.com/engineering/building-effective-agents)
- [ReAct: Synergizing Reasoning and Acting in Language Models (Yao et al., 2022)](https://arxiv.org/abs/2210.03629)
