---
title: "Your own MCP server: advanced"
lang: en
track: llm
kind: recipe
doc: advanced
slug: mcp-server
part: 2
tags: [mcp, mcp-server, tool-use, sqlite, testing]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Your own MCP server: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Edge cases and rights.

## Untrusted arguments

```python
import asyncio
import os

os.environ["NOTES_DB"] = ":memory:"
from mcp import Client
from notes import mcp


async def main():
    async with Client(mcp) as client:
        for title, body in (("100% done", "all"), ("100 percent", "all"), ("", "x")):
            r = await client.call_tool("add_note", {"title": title, "body": body})
            if r.is_error:
                print(r.content[0].text)
        r = await client.call_tool("search_notes", {"query": "100%"})
        print(r.structured_content)
        r = await client.call_tool("search_notes", {"query": "' OR 1=1 --"})
        print(r.structured_content)
        r = await client.call_tool("search_notes", {"query": "", "limit": 1000000})
        print(len(r.structured_content["result"]))


asyncio.run(main())
```

```text
Error executing tool add_note: title must not be empty and body at most 5000 characters
{'result': [{'id': 1, 'title': '100% done'}]}
{'result': []}
2
```

The `%` in a query is escaped and matched literally; the SQL injection attempt is just a string; the huge `limit` is capped by the server.

## Read-only mode

```python
import asyncio
import os

os.environ.update(NOTES_DB=":memory:", NOTES_READ_ONLY="1")
from mcp import Client
from notes import mcp


async def main():
    async with Client(mcp) as client:
        r = await client.call_tool("add_note", {"title": "t", "body": "b"})
        print(r.is_error, r.content[0].text)


asyncio.run(main())
```

```text
True Error executing tool add_note: the server is read-only
```

## A real process

```python
import asyncio
import os
import sys

from mcp import Client, StdioServerParameters
from mcp.client.stdio import stdio_client


async def call(tool, args):
    params = StdioServerParameters(command=sys.executable, args=["notes.py"], env={**os.environ, "NOTES_DB": "n.db"})
    async with Client(stdio_client(params)) as client:      # starts the server process
        return (await client.call_tool(tool, args)).structured_content


print(asyncio.run(call("add_note", {"title": "Persisted", "body": "survives restarts"})))
print(asyncio.run(call("search_notes", {"query": "restart"})))
```

```text
{'result': 1}
{'result': [{'id': 1, 'title': 'Persisted'}]}
```

Every `call` started a new server process, and the data persisted in the file.

## Related materials

- [Expert theory](expert.en.md)
- [09 · Model Context Protocol](../../modules/09-mcp/overview.en.md)
- [MCP SDK](../../libraries/mcp-sdk/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [MCP with Claude](../../../claude/modules/08-mcp/overview.en.md)

## Sources

- [Build an MCP server](https://modelcontextprotocol.io/docs/develop/build-server)
- [MCP Python SDK](https://github.com/modelcontextprotocol/python-sdk)
- [MCP Inspector](https://modelcontextprotocol.io/docs/tools/inspector)
- [Connect Claude Code to tools via MCP](https://code.claude.com/docs/en/mcp)
- [SQLite LIKE](https://www.sqlite.org/lang_expr.html#like)
