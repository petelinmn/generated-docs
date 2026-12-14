---
title: "MCP SDK: базовая теория"
lang: ru
track: llm
kind: library
doc: basics
slug: mcp-sdk
part: 2
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# MCP SDK: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Установка: `uv add mcp`. SDK есть и для других языков: TypeScript, C#, Java, Go, Kotlin и не только.

## Сервер

```python
# units.py
from mcp.server import MCPServer
from mcp.server.mcpserver.exceptions import ToolError

mcp = MCPServer("units", instructions="Unit conversion.", log_level="WARNING")
RATES = {("km", "mi"): 0.621371, ("kg", "lb"): 2.204623}


@mcp.tool()
def convert(value: float, source: str, target: str) -> float:
    """Convert a value between units.

    Args:
        value: Number to convert.
        source: Source unit, for example km.
        target: Target unit, for example mi.
    """
    if (source, target) not in RATES:
        raise ToolError(f"unsupported conversion {source}->{target}")
    return round(value * RATES[(source, target)], 3)


@mcp.resource("units://list")
def units() -> str:
    return ", ".join(f"{a}->{b}" for a, b in RATES)


if __name__ == "__main__":
    mcp.run()
```

Аннотации типов становятся JSON-схемой, docstring — описанием, по которому модель решает, когда вызывать инструмент.

## Клиент

```python
import asyncio
from mcp import Client
from units import mcp


async def main():
    async with Client(mcp) as client:      # in-process: no subprocess, no network
        tool = (await client.list_tools()).tools[0]
        print(tool.name, tool.input_schema["required"])
        result = await client.call_tool("convert", {"value": 10, "source": "km", "target": "mi"})
        print(result.is_error, result.content[0].text, result.structured_content)
        print((await client.read_resource("units://list")).contents[0].text)


asyncio.run(main())
```

```text
convert ['value', 'source', 'target']
False 6.214 {'result': 6.214}
km->mi, kg->lb
```

## Ошибки

```python
import asyncio
from mcp import Client
from units import mcp


async def main():
    async with Client(mcp) as client:
        for args in ({"value": 1, "source": "km", "target": "ft"}, {"value": "many", "source": "km", "target": "mi"}):
            result = await client.call_tool("convert", args)
            print(result.is_error, result.content[0].text.splitlines()[0])


asyncio.run(main())
```

```text
True Error executing tool convert: unsupported conversion km->ft
True Error executing tool convert: 1 validation error for convertArguments
```

Оба случая — результат с `is_error=True`, а не исключение на клиенте: модель может прочитать текст и исправить вызов.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [09 · Model Context Protocol](../../modules/09-mcp/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)
- [Свой MCP-сервер](../../recipes/mcp-server/overview.ru.md)
- [MCP SDK для Claude](../../../claude/libraries/mcp-sdk/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)

## Источники

- [MCP specification](https://modelcontextprotocol.io/specification)
- [MCP Python SDK](https://github.com/modelcontextprotocol/python-sdk)
- [Build an MCP server](https://modelcontextprotocol.io/docs/develop/build-server)
- [Security best practices](https://modelcontextprotocol.io/docs/tutorials/security/security_best_practices)
