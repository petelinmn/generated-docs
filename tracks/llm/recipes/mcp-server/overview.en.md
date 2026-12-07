---
title: "Your own MCP server"
lang: en
track: llm
kind: recipe
doc: overview
slug: mcp-server
part: 2
levels: [1, 2, 3, 4]
tags: [mcp, mcp-server, tool-use, sqlite, testing]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Your own MCP server

🌐 [Русский](overview.ru.md) · **English**

> Recipe: your own MCP notes server on SQLite — from code to connecting a client and testing.

## In short

The server declares two tools (add and search), a resource to read a note and a prompt. One file on the Python SDK; tests connect a client in-process, applications launch the server over stdio. Everything about the server and the SDK client was run; connecting particular applications is described from the documentation.

## Key ideas

- Tools are for actions and search, resources for reading.
- The model reads a tool's description.
- Arguments are validated on the server.
- SQL only with parameters.
- Read-only mode is a server setting.

## Minimal example

```bash
claude mcp add notes -- uv run python /path/to/notes.py
```

## When to use and when not

| Situation | Solution |
|---|---|
| Give assistants access to your data | an MCP server |
| Only your own application | plain tool use |
| A shared service for a team | Streamable HTTP with authorisation |
| Dangerous operations | do not expose them, or require approval |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a notes server on SQLite and connecting a client |
| [2. Advanced theory](advanced.en.md) | validation, rights, pagination, tests, delivery |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm mcp-server level 5` |
| 6. Tests | not created yet — `/learn llm mcp-server level 6` |

## Related materials

- [09 · Model Context Protocol](../../modules/09-mcp/overview.en.md)
- [MCP SDK](../../libraries/mcp-sdk/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [MCP with Claude](../../../claude/modules/08-mcp/overview.en.md)
