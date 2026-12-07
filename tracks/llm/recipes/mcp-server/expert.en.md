---
title: "Your own MCP server: expert"
lang: en
track: llm
kind: recipe
doc: expert
slug: mcp-server
part: 2
tags: [mcp, mcp-server, tool-use, sqlite, testing]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Your own MCP server: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## What the model sees

```python
import asyncio
import json
import os

os.environ["NOTES_DB"] = ":memory:"
from mcp import Client
from notes import mcp


async def main():
    async with Client(mcp) as client:
        tool = next(t for t in (await client.list_tools()).tools if t.name == "search_notes")
        print(tool.description)
        print(json.dumps(tool.input_schema["properties"]["limit"]))
        print(tool.input_schema["required"])
        print([t.uri_template for t in (await client.list_resource_templates()).resource_templates])


asyncio.run(main())
```

```text
Find notes whose title or body contains the query. Returns ids and titles.
{"default": 5, "title": "Limit", "type": "integer"}
['query']
['note://{note_id}']
```

The description and schema are all the model has to decide what to call. State what the tool returns and when to use it.

## Designing the surface

| Decision | Recommendation |
|---|---|
| Number of tools | few and task-shaped, not one per table |
| Results | brief, with ids for further reading |
| Large lists | a limit and a cursor |
| Changes | separate tools so the client can ask permission |
| Errors | `ToolError` with a helpful hint |
| Secrets | from the environment, never as arguments |

## Delivery and operations

- Server versioning and schema compatibility: removing a parameter breaks clients.
- Log to stderr or a file.
- For a remote server: authentication, TLS, per-user data isolation, limits.
- Check in CI with in-process client tests.
- Interactive debugging with MCP Inspector (`npx @modelcontextprotocol/inspector`).

> ⚠️ Check: the remote mode and the Inspector were not run.

## Gotchas

- Notes added from outside sources may carry instructions to the model.
- SQLite `LIKE` is case-insensitive only for ASCII.
- A SQLite connection shared across threads needs `check_same_thread=False` and care with writes.
- A relative database path creates an empty database in an unexpected place.

## Interview questions

<details><summary>1. How does the resource differ from a tool here?</summary>

The resource reads a note by URI, a tool acts or searches.

→ [basics](basics.en.md#the-server)

</details>

<details><summary>2. Why absolute paths in configuration?</summary>

The client picks the working directory.

→ [basics](basics.en.md#connecting-applications)

</details>

<details><summary>3. What protects against SQL injection?</summary>

Parameterised queries.

→ [advanced](advanced.en.md#untrusted-arguments)

</details>

<details><summary>4. Why escape `%`?</summary>

Otherwise it is a wildcard.

→ [advanced](advanced.en.md#untrusted-arguments)

</details>

<details><summary>5. Where to implement read-only?</summary>

In the server.

→ [advanced](advanced.en.md#read-only-mode)

</details>

<details><summary>6. What does the model choose a tool by?</summary>

Name, description and schema.

→ [expert](expert.en.md#what-the-model-sees)

</details>

<details><summary>7. Why separate tools for changes?</summary>

The client can ask permission.

→ [expert](expert.en.md#designing-the-surface)

</details>

<details><summary>8. What breaks clients on update?</summary>

Removing or changing parameters.

→ [expert](expert.en.md#delivery-and-operations)

</details>

<details><summary>9. Why are outside notes dangerous?</summary>

Instruction injection.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. What about Cyrillic in another case with LIKE?</summary>

It is not found: only ASCII ignores case.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
