---
title: "MCP: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 09-mcp
part: 2
tags: [llm,mcp,json-rpc,tools,resources,client-server]
versions: "Python 3.12+ (checked on 3.15); message shapes only, no SDK run"
status: draft
updated: 2026-12-03
---

# MCP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 05](../05-tool-use/overview.en.md). The examples show message shapes; SDKs and real servers were not run. The code was run on Python 3.15. Check exact specification versions and methods against the [official documentation](https://modelcontextprotocol.io/specification).

## Roles

| Role | What it does |
|---|---|
| Host | the application where the model runs |
| Client | a part of the host, holds a connection to one server |
| Server | provides tools, resources and prompts |

## Server capabilities

| Capability | What it is | Who controls |
|---|---|---|
| Tools | actions the model calls | the model |
| Resources | data for the context (files, records) | the application |
| Prompts | ready message templates | the user |

## Messages

A request contains `jsonrpc`, `id`, `method` and `params`; a response has the same `id` and either `result` or `error`:

```python
import json

TOOLS = [{"name": "add", "description": "Add two numbers",
          "inputSchema": {"type": "object",
                          "properties": {"a": {"type": "number"}, "b": {"type": "number"}},
                          "required": ["a", "b"]}}]

def handle(req):
    method, rid = req.get("method"), req.get("id")
    if method == "tools/list":
        return {"jsonrpc": "2.0", "id": rid, "result": {"tools": TOOLS}}
    if method == "tools/call":
        p = req["params"]
        if p["name"] != "add":
            return {"jsonrpc": "2.0", "id": rid, "error": {"code": -32602, "message": "unknown tool"}}
        try:
            total = p["arguments"]["a"] + p["arguments"]["b"]
            result = {"content": [{"type": "text", "text": str(total)}], "isError": False}
        except KeyError as e:
            # tool-level failures are results with isError, not protocol errors
            result = {"content": [{"type": "text", "text": f"missing argument {e}"}], "isError": True}
        return {"jsonrpc": "2.0", "id": rid, "result": result}
    return {"jsonrpc": "2.0", "id": rid, "error": {"code": -32601, "message": "method not found"}}

for req in [
    {"jsonrpc": "2.0", "id": 1, "method": "tools/list"},
    {"jsonrpc": "2.0", "id": 2, "method": "tools/call", "params": {"name": "add", "arguments": {"a": 2, "b": 3}}},
    {"jsonrpc": "2.0", "id": 3, "method": "tools/call", "params": {"name": "add", "arguments": {"a": 2}}},
    {"jsonrpc": "2.0", "id": 4, "method": "tools/call", "params": {"name": "nope", "arguments": {}}},
    {"jsonrpc": "2.0", "id": 5, "method": "ping2"},
]:
    print(json.dumps(handle(req)))
```

```text
{"jsonrpc": "2.0", "id": 1, "result": {"tools": [{"name": "add", "description": "Add two numbers", "inputSchema": {"type": "object", "properties": {"a": {"type": "number"}, "b": {"type": "number"}}, "required": ["a", "b"]}}]}}
{"jsonrpc": "2.0", "id": 2, "result": {"content": [{"type": "text", "text": "5"}], "isError": false}}
{"jsonrpc": "2.0", "id": 3, "result": {"content": [{"type": "text", "text": "missing argument 'b'"}], "isError": true}}
{"jsonrpc": "2.0", "id": 4, "error": {"code": -32602, "message": "unknown tool"}}
{"jsonrpc": "2.0", "id": 5, "error": {"code": -32601, "message": "method not found"}}
```

- `tools/list` returns descriptions with `inputSchema` (JSON Schema).
- `tools/call` returns `content` (a list of blocks) and `isError`.
- A tool execution error is a result with `isError: true`; a protocol error (an unknown method, wrong parameters) is the `error` field.

## The client side

The client requests the tool list and converts it into the model API's format; a model call is turned back into `tools/call`:

```python
import json

def make_request(rid, method, params=None):
    msg = {"jsonrpc": "2.0", "id": rid, "method": method}
    if params is not None:
        msg["params"] = params
    return msg

def tool_to_llm_format(mcp_tool):
    # an MCP client adapts server tool definitions to the model API's tool format
    return {"name": mcp_tool["name"], "description": mcp_tool["description"],
            "parameters": mcp_tool["inputSchema"]}

print(json.dumps(make_request(7, "tools/call", {"name": "add", "arguments": {"a": 1, "b": 2}})))
print(tool_to_llm_format({"name": "add", "description": "Add two numbers",
                          "inputSchema": {"type": "object"}}))
```

```text
{"jsonrpc": "2.0", "id": 7, "method": "tools/call", "params": {"name": "add", "arguments": {"a": 1, "b": 2}}}
{'name': 'add', 'description': 'Add two numbers', 'parameters': {'type': 'object'}}
```

## Common beginner mistakes

- ❌ Confusing a protocol error with a tool error → ✅ different channels.
- ❌ Connecting a third-party server unchecked → ✅ check trust.
- ❌ Treating MCP as a replacement for tool use → ✅ it is a way to supply tools.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [08 · Agents](../08-agents/overview.en.md)

## Sources

- [Model Context Protocol — specification](https://modelcontextprotocol.io/specification)
- [JSON-RPC 2.0 Specification](https://www.jsonrpc.org/specification)
