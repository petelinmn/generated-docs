---
title: "Exercises: tool use"
lang: en
track: llm
kind: module
doc: exercises
slug: 05-tool-use
part: 1
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-03
---

# Exercises: tool use

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 Tool registry

**Task:** write `run_tool(call)` returning a result or an error for an unknown tool.

**Expected result:** `{'ok': True, 'content': '4'}` and `{'ok': False, ...}`.

<details><summary>Hint</summary>

Keep the functions in a dict.

</details>

<details><summary>Solution</summary>

```python
TOOLS = {"double": lambda x: x * 2}

def run_tool(call):
    fn = TOOLS.get(call["name"])
    if fn is None:
        return {"ok": False, "content": f"unknown tool: {call['name']}"}
    return {"ok": True, "content": str(fn(**call["args"]))}

print(run_tool({"name": "double", "args": {"x": 2}}))   # {'ok': True, 'content': '4'}
print(run_tool({"name": "nope", "args": {}}))           # {'ok': False, 'content': 'unknown tool: nope'}
```

</details>

## 2. 🟢 Catching exceptions

**Task:** extend `run_tool` so a tool exception is returned as an error.

**Expected result:** `{'ok': False, 'content': 'ZeroDivisionError: division by zero'}`.

<details><summary>Hint</summary>

Wrap the call in `try`.

</details>

<details><summary>Solution</summary>

```python
TOOLS = {"inv": lambda x: 1 / x}

def run_tool(call):
    try:
        return {"ok": True, "content": str(TOOLS[call["name"]](**call["args"]))}
    except Exception as e:
        return {"ok": False, "content": f"{type(e).__name__}: {e}"}

print(run_tool({"name": "inv", "args": {"x": 0}}))   # {'ok': False, 'content': 'ZeroDivisionError: division by zero'}
```

</details>

## 3. 🟡 Argument check

**Task:** write a check: `x` must be a number from 0 to 100.

**Expected result:** empty for 50; an error for 500 and for a string.

<details><summary>Hint</summary>

Exclude `bool` and check the range.

</details>

<details><summary>Solution</summary>

```python
def check_args(args):
    x = args.get("x")
    if isinstance(x, bool) or not isinstance(x, (int, float)):
        return ["x: expected number"]
    return [] if 0 <= x <= 100 else ["x: out of range 0..100"]

print(check_args({"x": 50}), check_args({"x": 500}), check_args({"x": "5"}))
# [] ['x: out of range 0..100'] ['x: expected number']
```

</details>

## 4. 🔴 Confirming dangerous actions

**Task:** add a set of dangerous tools and a confirmation callback to `run_tool`.

**Expected result:** a human's refusal returns an error and the tool is not called.

<details><summary>Hint</summary>

Pass `confirm` as a parameter.

</details>

<details><summary>Solution</summary>

```python
DANGEROUS = {"delete"}
CALLS = []
TOOLS = {"delete": lambda path: CALLS.append(path) or "deleted"}

def run_tool(call, confirm):
    if call["name"] in DANGEROUS and not confirm(call):
        return {"ok": False, "content": "denied by user"}
    return {"ok": True, "content": TOOLS[call["name"]](**call["args"])}

print(run_tool({"name": "delete", "args": {"path": "a"}}, lambda c: False), CALLS)
print(run_tool({"name": "delete", "args": {"path": "a"}}, lambda c: True), CALLS)
# {'ok': False, 'content': 'denied by user'} []
# {'ok': True, 'content': 'deleted'} ['a']
```

</details>
