---
title: "MCP SDK"
lang: en
track: llm
kind: library
doc: overview
slug: mcp-sdk
part: 2
levels: [1, 2, 3, 4]
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# MCP SDK

🌐 [Русский](overview.ru.md) · **English**

> The official Model Context Protocol SDKs: write a tool server once and connect it to different applications and models.

## In short

The MCP SDK handles the protocol: declaring tools, resources and prompts, schemas from type annotations, the stdio and Streamable HTTP transports and the client side. This is Python SDK 2.3.0; every example was run, with a stub function instead of a model. The protocol itself is in [module 09](../../modules/09-mcp/overview.en.md), a detailed SDK walk-through for Claude is in the Claude track.

## Key ideas

- One server, many clients.
- A tool's schema comes from the signature, its description from the docstring.
- A tool failure comes back as a result with `is_error`.
- MCP tools translate into any model's format.
- Permissions and confirmations are the host application's job.

## Minimal example

```python
from mcp.server import MCPServer

mcp = MCPServer("demo")

@mcp.tool()
def add(a: int, b: int) -> int:
    """Add two numbers."""
    return a + b

mcp.run()
```

## When to use and when not

| Situation | MCP needed? |
|---|---|
| Tools for other people's clients (IDEs, assistants) | yes |
| Tools shared by several applications | yes |
| Two functions inside one service | no, plain tool use |
| A public API for programs | a regular HTTP API |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a server and a client with the Python SDK |
| [2. Advanced theory](advanced.en.md) | MCP tools in any model's loop, errors, tests, transports |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm mcp-sdk level 5` |
| 6. Tests | not created yet — `/learn llm mcp-sdk level 6` |

## Related materials

- [09 · Model Context Protocol](../../modules/09-mcp/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
- [Your own MCP server](../../recipes/mcp-server/overview.en.md)
- [MCP SDK for Claude](../../../claude/libraries/mcp-sdk/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
