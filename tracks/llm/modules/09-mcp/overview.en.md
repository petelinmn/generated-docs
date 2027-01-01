---
title: "Model Context Protocol"
lang: en
track: llm
kind: module
doc: overview
slug: 09-mcp
part: 2
levels: [1, 2, 3, 4]
tags: [llm,mcp,json-rpc,tools,resources,client-server]
versions: "Python 3.12+ (checked on 3.15); message shapes only, no SDK run"
status: draft
updated: 2026-12-07
---

# Model Context Protocol

🌐 [Русский](overview.ru.md) · **English**

> MCP is an open protocol by which an application with a model connects tools and data through standard servers instead of hand-written integrations.

## In short

The **Model Context Protocol** (MCP) standardizes the link between a client (an application with a model) and servers that provide **tools**, **resources** and **prompts**. Messages go over JSON-RPC 2.0. One server can be connected to different clients without rewriting the integration.

## Key ideas

- **Client and server:** the client lives in the application, the server at the data source or action.
- **Three kinds of capabilities:** tools, resources, prompts.
- **JSON-RPC 2.0:** requests with an `id`, responses with `result` or `error`.
- **Transports:** local (stdio) and network (HTTP).
- **MCP tools** become the model's tools ([module 05](../05-tool-use/overview.en.md)).
- **A tool error** is a result flagged as an error, not a protocol error.
- **Security** is the main question: a server gets access to data and actions.

## Minimal example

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

The handler answers `tools/list` and `tools/call`. An error inside the tool (the argument `b` is missing) came back as a result with `isError: true`, while an unknown tool and an unknown method came back as JSON-RPC errors. This is a simplified illustration of the message shapes, not a full server. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| One source is needed by different applications | an MCP server |
| An integration for one application only | an ordinary tool in code |
| A third-party server from the internet | check trust and rights |

- ❌ Do not connect unverified servers to data and actions with high rights.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | client, server, kinds of capabilities, messages |
| [2. Advanced theory](advanced.en.md) | lifecycle, transports, security |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 09-mcp level 5` |
| 6. Tests | not created yet — `/learn llm 09-mcp level 6` |

## Related materials

- Before: [05 · Tool use](../05-tool-use/overview.en.md), [08 · Agents](../08-agents/overview.en.md)
- In the Claude track: [MCP](../../../claude/modules/08-mcp/overview.en.md)
- Security: [16 · LLM security](../16-security/overview.en.md)
- [MCP SDK](../../libraries/mcp-sdk/overview.en.md)
- [Recipe: your own MCP server](../../recipes/mcp-server/overview.en.md)
- [07 · MCP servers and clients (.NET AI)](../../../dotnet-ai/modules/07-mcp/overview.en.md)
