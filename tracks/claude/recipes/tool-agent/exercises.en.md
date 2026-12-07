---
title: "Exercises: An agent with tools"
lang: en
track: claude
kind: recipe
doc: exercises
slug: tool-agent
part: 2
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Exercises: An agent with tools

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A third tool

**Task:** add a `price(sku)` function and run it through `FUNCTIONS`.

**Expected result:** result `{"price": 10}`.

<details><summary>Hint</summary>

register the function in the dictionary.

</details>

<details><summary>Solution</summary>

```python
import json

FUNCTIONS = {"price": lambda sku: {"price": {"A1": 10}[sku]}}
call = {"name": "price", "input": {"sku": "A1"}}
print(json.dumps(FUNCTIONS[call["name"]](**call["input"])))
```

```text
{"price": 10}
```

</details>

## 2. An unknown tool

**Task:** show what `run_tool` returns for a non-existent name.

**Expected result:** `is_error: True`.

<details><summary>Hint</summary>

the general `except` catches it.

</details>

<details><summary>Solution</summary>

```python
FUNCTIONS = {}

def run(name, args):
    try:
        return {"content": FUNCTIONS[name](**args)}
    except Exception as e:
        return {"content": f"{type(e).__name__}: {e}", "is_error": True}

print(run("drop_db", {}))
```

```text
{'content': "KeyError: 'drop_db'", 'is_error': True}
```

</details>

## 3. An idempotency key

**Task:** make a repeated call with the same id harmless.

**Expected result:** the order is created once.

<details><summary>Hint</summary>

a dictionary of results by `tool_use_id`.

</details>

<details><summary>Solution</summary>

```python
done, orders = {}, []

def create_order(call_id, sku):
    if call_id not in done:
        orders.append(sku)
        done[call_id] = {"order": len(orders)}
    return done[call_id]

print(create_order("t1", "A1"), create_order("t1", "A1"), len(orders))
```

```text
{'order': 1} {'order': 1} 1
```

</details>
