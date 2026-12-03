---
title: "Exercises: MCP"
lang: en
track: llm
kind: module
doc: exercises
slug: 09-mcp
part: 2
tags: [llm,mcp,json-rpc,tools,resources,client-server]
versions: "Python 3.12+ (checked on 3.15); message shapes only, no SDK run"
status: draft
updated: 2026-12-03
---

# Exercises: MCP

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 A JSON-RPC request

**Task:** write `make_request(id, method, params=None)` that omits `params` when it is `None`.

**Expected result:** `ping` has no `params` key.

<details><summary>Hint</summary>

Add the key only when needed.

</details>

<details><summary>Solution</summary>

```python
def make_request(rid, method, params=None):
    msg = {"jsonrpc": "2.0", "id": rid, "method": method}
    if params is not None:
        msg["params"] = params
    return msg

print(make_request(1, "ping"))                  # {'jsonrpc': '2.0', 'id': 1, 'method': 'ping'}
print("params" in make_request(2, "x", {"a": 1}))   # True
```

</details>

## 2. 🟢 An error response

**Task:** write `error(id, code, message)`.

**Expected result:** `{'jsonrpc': '2.0', 'id': 3, 'error': {'code': -32601, 'message': 'x'}}`.

<details><summary>Hint</summary>

Return a dict with an `error` key.

</details>

<details><summary>Solution</summary>

```python
def error(rid, code, message):
    return {"jsonrpc": "2.0", "id": rid, "error": {"code": code, "message": message}}

print(error(3, -32601, "x"))
```

</details>

## 3. 🟡 A tool adapter

**Task:** write `to_llm(tool)` renaming `inputSchema` to `parameters`.

**Expected result:** keys `name`, `description`, `parameters`.

<details><summary>Hint</summary>

Build a new dict.

</details>

<details><summary>Solution</summary>

```python
def to_llm(tool):
    return {"name": tool["name"], "description": tool["description"],
            "parameters": tool["inputSchema"]}

print(sorted(to_llm({"name": "a", "description": "d", "inputSchema": {}})))   # ['description', 'name', 'parameters']
```

</details>

## 4. 🔴 Name prefixes

**Task:** merge tools from several servers, adding the server prefix to the name.

**Expected result:** `['fs__read', 'db__read']`.

<details><summary>Hint</summary>

Use the `__` separator.

</details>

<details><summary>Solution</summary>

```python
def merge(servers):
    return [f"{srv}__{t}" for srv, tools in servers.items() for t in tools]

print(merge({"fs": ["read"], "db": ["read"]}))   # ['fs__read', 'db__read']
```

</details>
