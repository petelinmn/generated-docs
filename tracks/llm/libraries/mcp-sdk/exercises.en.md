---
title: "Exercises: MCP SDK"
lang: en
track: llm
kind: library
doc: exercises
slug: mcp-sdk
part: 2
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Exercises: MCP SDK

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Filter the tools

**Task:** keep only allowed tools before giving them to the model.

**Expected result:** `['read']`.

<details><summary>Hint</summary>

filter by name.

</details>

<details><summary>Solution</summary>

```python
tools = [{"name": "read"}, {"name": "delete"}]
print([t["name"] for t in tools if t["name"] in {"read"}])
```

```text
['read']
```

</details>

## 2. Name prefixes

**Task:** merge tools from two servers without name collisions.

**Expected result:** two distinct `search` names.

<details><summary>Hint</summary>

add the server name.

</details>

<details><summary>Solution</summary>

```python
servers = {"docs": ["search"], "mail": ["search"]}
print([f"{server}__{tool}" for server, tools in servers.items() for tool in tools])
```

```text
['docs__search', 'mail__search']
```

</details>

## 3. Truncate a result

**Task:** cap a tool result's length and tell the model.

**Expected result:** a string with a note.

<details><summary>Hint</summary>

a slice and a suffix.

</details>

<details><summary>Solution</summary>

```python
def cap(text, limit=20):
    return text if len(text) <= limit else f"{text[:limit]}... [truncated {len(text) - limit} chars]"

print(cap("x" * 30))
```

```text
xxxxxxxxxxxxxxxxxxxx... [truncated 10 chars]
```

</details>
