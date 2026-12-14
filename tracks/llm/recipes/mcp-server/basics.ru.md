---
title: "Свой MCP-сервер: базовая теория"
lang: ru
track: llm
kind: recipe
doc: basics
slug: mcp-server
part: 2
tags: [mcp, mcp-server, tool-use, sqlite, testing]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Свой MCP-сервер: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Один файл, SQLite из стандартной библиотеки и пакет `mcp`.

## Сервер

```python
# notes.py
import os
import sqlite3

from mcp.server import MCPServer
from mcp.server.mcpserver.exceptions import ToolError

mcp = MCPServer("notes", instructions="Personal notes: search, read and add.", log_level="WARNING")
db = sqlite3.connect(os.environ.get("NOTES_DB", "notes.db"), check_same_thread=False)
db.execute("CREATE TABLE IF NOT EXISTS notes(id INTEGER PRIMARY KEY, title TEXT NOT NULL, body TEXT NOT NULL)")
READ_ONLY = os.environ.get("NOTES_READ_ONLY") == "1"


@mcp.tool()
def add_note(title: str, body: str) -> int:
    """Save a new note and return its id."""
    if READ_ONLY:
        raise ToolError("the server is read-only")
    if not title.strip() or len(body) > 5000:
        raise ToolError("title must not be empty and body at most 5000 characters")
    with db:
        return db.execute("INSERT INTO notes(title, body) VALUES (?, ?)", (title, body)).lastrowid


@mcp.tool()
def search_notes(query: str, limit: int = 5) -> list[dict]:
    """Find notes whose title or body contains the query. Returns ids and titles."""
    like = "%" + query.replace("\\", "\\\\").replace("%", "\\%").replace("_", "\\_") + "%"
    rows = db.execute("SELECT id, title FROM notes WHERE title LIKE ? ESCAPE '\\' OR body LIKE ? ESCAPE '\\' "
                      "ORDER BY id LIMIT ?", (like, like, max(1, min(limit, 20))))
    return [{"id": i, "title": t} for i, t in rows]


@mcp.resource("note://{note_id}")
def read_note(note_id: int) -> str:
    row = db.execute("SELECT title, body FROM notes WHERE id = ?", (note_id,)).fetchone()
    if row is None:
        raise ValueError(f"no note {note_id}")
    return f"{row[0]}\n\n{row[1]}"


@mcp.prompt()
def summarise_notes(topic: str) -> str:
    return f"Search my notes about {topic} and summarise them."


if __name__ == "__main__":
    mcp.run()
```

## Проверка из клиента

```python
import asyncio
import os

os.environ["NOTES_DB"] = ":memory:"
from mcp import Client
from notes import mcp


async def main():
    async with Client(mcp) as client:
        print([t.name for t in (await client.list_tools()).tools])
        added = await client.call_tool("add_note", {"title": "Release", "body": "Tag with v and push."})
        print(added.structured_content)
        found = await client.call_tool("search_notes", {"query": "push"})
        print(found.structured_content)
        print((await client.read_resource("note://1")).contents[0].text.splitlines())
        print((await client.get_prompt("summarise_notes", {"topic": "release"})).messages[0].content.text)


asyncio.run(main())
```

```text
['add_note', 'search_notes']
{'result': 1}
{'result': [{'id': 1, 'title': 'Release'}]}
['Release', '', 'Tag with v and push.']
Search my notes about release and summarise them.
```

## Подключение к приложениям

```bash
claude mcp add --env NOTES_DB=/path/to/notes.db notes -- uv run --with mcp python /path/to/notes.py
claude mcp list
```
Многие клиенты принимают JSON-конфигурацию:

```json
{
  "mcpServers": {
    "notes": {
      "command": "uv",
      "args": ["run", "--with", "mcp", "python", "/path/to/notes.py"],
      "env": {"NOTES_DB": "/path/to/notes.db"}
    }
  }
}
```
Указывайте абсолютные пути: рабочий каталог сервера выбирает клиент.

> ⚠️ Проверить: подключение к приложениям здесь не запускалось.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [09 · Model Context Protocol](../../modules/09-mcp/overview.ru.md)
- [MCP SDK](../../libraries/mcp-sdk/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
- [MCP в Claude](../../../claude/modules/08-mcp/overview.ru.md)

## Источники

- [Build an MCP server](https://modelcontextprotocol.io/docs/develop/build-server)
- [MCP Python SDK](https://github.com/modelcontextprotocol/python-sdk)
- [MCP Inspector](https://modelcontextprotocol.io/docs/tools/inspector)
- [Connect Claude Code to tools via MCP](https://code.claude.com/docs/en/mcp)
- [SQLite LIKE](https://www.sqlite.org/lang_expr.html#like)
