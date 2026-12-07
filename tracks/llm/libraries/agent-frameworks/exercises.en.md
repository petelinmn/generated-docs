---
title: "Exercises: Agent frameworks"
lang: en
track: llm
kind: library
doc: exercises
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Exercises: Agent frameworks

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A spending limit

**Task:** stop the loop when the token total exceeds 100.

**Expected result:** stops at the third step.

<details><summary>Hint</summary>

accumulate in the loop.

</details>

<details><summary>Solution</summary>

```python
spent = 0
for step, used in enumerate([40, 40, 40, 40], 1):
    spent += used
    if spent > 100:
        print("stop at step", step, "spent", spent)
        break
```

```text
stop at step 3 spent 120
```

</details>

## 2. Repeated-call guard

**Task:** abort an agent that made the same call three times.

**Expected result:** `loop detected`.

<details><summary>Hint</summary>

`Counter`.

</details>

<details><summary>Solution</summary>

```python
from collections import Counter

seen = Counter()
for call in [("search", "x"), ("read", "a"), ("search", "x"), ("search", "x")]:
    seen[call] += 1
    if seen[call] == 3:
        print("loop detected", call)
```

```text
loop detected ('search', 'x')
```

</details>

## 3. A test without a model

**Task:** check that the loop stops at the limit.

**Expected result:** `True`.

<details><summary>Hint</summary>

a model that always asks for a tool.

</details>

<details><summary>Solution</summary>

```python
def run(model, max_steps=3):
    for step in range(max_steps):
        if model(step) == "answer":
            return "done"
    return "limit"

print(run(lambda s: "tool") == "limit")
```

```text
True
```

</details>
