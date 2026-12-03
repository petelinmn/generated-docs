---
title: "Exercises: agents"
lang: en
track: llm
kind: module
doc: exercises
slug: 08-agents
part: 2
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-03
---

# Exercises: agents

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 A loop with a limit

**Task:** write `run(model, max_steps)` returning the number of steps or raising `RuntimeError`.

**Expected result:** `2` for a model finishing at step 2; an error for an endless one.

<details><summary>Hint</summary>

Count steps in a `for`.

</details>

<details><summary>Solution</summary>

```python
def run(model, max_steps):
    for step in range(1, max_steps + 1):
        if model(step) == "finish":
            return step
    raise RuntimeError("step limit reached")

print(run(lambda s: "finish" if s == 2 else "act", 5))   # 2
try: run(lambda s: "act", 3)
except RuntimeError as e: print(e)                       # step limit reached
```

</details>

## 2. 🟢 Trace

**Task:** extend the loop: return a list of `(step, action)`.

**Expected result:** `[(1, 'a'), (2, 'finish')]`.

<details><summary>Hint</summary>

Append a tuple to a list before the finish check.

</details>

<details><summary>Solution</summary>

```python
def run(actions):
    trace = []
    for step, a in enumerate(actions, 1):
        trace.append((step, a))
        if a == "finish":
            break
    return trace

print(run(["a", "finish", "never"]))   # [(1, 'a'), (2, 'finish')]
```

</details>

## 3. 🟡 Loop detection

**Task:** stop the agent if the same action with the same arguments repeated 3 times in a row.

**Expected result:** `True` for `[('s', 1), ('s', 1), ('s', 1)]`.

<details><summary>Hint</summary>

Compare the last three items.

</details>

<details><summary>Solution</summary>

```python
def looping(calls, n=3):
    return len(calls) >= n and len(set(calls[-n:])) == 1

print(looping([("s", 1), ("s", 1), ("s", 1)]))   # True
print(looping([("s", 1), ("s", 2), ("s", 1)]))   # False
```

</details>

## 4. 🔴 Memory summary

**Task:** implement `compact(messages, keep_last, summarize)` and make sure a short list is unchanged.

**Expected result:** 6 messages → 3; 2 messages with `keep_last=2` unchanged.

<details><summary>Hint</summary>

Return the list as is if there are no more than `keep_last` messages.

</details>

<details><summary>Solution</summary>

```python
def compact(messages, keep_last, summarize):
    if len(messages) <= keep_last:
        return messages
    old, recent = messages[:-keep_last], messages[-keep_last:]
    return [{"role": "system", "content": "Summary: " + summarize(old)}] + recent

h = [{"role": "user", "content": str(i)} for i in range(6)]
print(len(compact(h, 2, lambda o: str(len(o)))), len(compact(h[:2], 2, lambda o: "")))   # 3 2
```

</details>
