---
title: "MCP SDK: продвинутая теория"
lang: ru
track: llm
kind: library
doc: advanced
slug: mcp-sdk
part: 2
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# MCP SDK: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Инструменты MCP в формате модели

```python
import asyncio
from mcp import Client
from units import mcp


def as_anthropic(tool):
    return {"name": tool.name, "description": tool.description, "input_schema": tool.input_schema}


def as_openai(tool):
    return {"type": "function", "name": tool.name, "description": tool.description, "parameters": tool.input_schema}


async def main():
    async with Client(mcp) as client:
        tool = (await client.list_tools()).tools[0]
        print(sorted(as_anthropic(tool)))
        print(sorted(as_openai(tool)))
        print(tool.description.splitlines()[0])


asyncio.run(main())
```

```text
['description', 'input_schema', 'name']
['description', 'name', 'parameters', 'type']
Convert a value between units.
```

Имена полей различаются, а JSON-схема одна и та же. Некоторые API ограничивают поддерживаемые ключи схемы — проверяйте на своих инструментах.

## Агентный цикл

```python
import asyncio
from mcp import Client
from units import mcp


def model(messages):
    """Stands for an LLM: asks for the tool once, then answers with its result."""
    last = messages[-1]
    if last["role"] == "user":
        return {"tool": "convert", "args": {"value": 5, "source": "kg", "target": "lb"}}
    if last["content"] == "not allowed":
        return {"text": "I am not allowed to use that tool."}
    return {"text": f"5 kg is {last['content']} lb"}


async def run(question, allowed, max_steps=4):
    async with Client(mcp) as client:
        messages = [{"role": "user", "content": question}]
        for _ in range(max_steps):
            reply = model(messages)
            if "text" in reply:
                return reply["text"]
            if reply["tool"] not in allowed:      # the host decides what may run
                content = "not allowed"
            else:
                result = await client.call_tool(reply["tool"], reply["args"])
                content = result.content[0].text
            messages.append({"role": "tool", "content": content})
        raise RuntimeError("step limit")


print(asyncio.run(run("5 kg in pounds?", {"convert"})))
print(asyncio.run(run("5 kg in pounds?", set())))
```

```text
5 kg is 11.023 lb
I am not allowed to use that tool.
```

Модель только **просит** вызов. Выполняет его ваше приложение: проверяет список разрешённых, ограничивает число шагов, спрашивает пользователя перед изменениями.

## Stdio-транспорт

```python
import asyncio
import sys
from mcp import Client, StdioServerParameters
from mcp.client.stdio import stdio_client


async def main():
    params = StdioServerParameters(command=sys.executable, args=["units.py"])
    async with Client(stdio_client(params)) as client:
        print([t.name for t in (await client.list_tools()).tools])
        print((await client.call_tool("convert", {"value": 1, "source": "km", "target": "mi"})).content[0].text)


asyncio.run(main())
```

```text
['convert']
0.621
```

Клиент запустил сервер дочерним процессом. В этом режиме stdout занят протоколом: пишите логи только в stderr.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
