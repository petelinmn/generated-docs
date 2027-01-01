---
title: "Model Context Protocol"
lang: ru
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

🌐 **Русский** · [English](overview.en.md)

> MCP — открытый протокол, по которому приложение с моделью подключает инструменты и данные через стандартные серверы, а не через самописные интеграции.

## Коротко

**Model Context Protocol** (MCP) стандартизирует связь между клиентом (приложением с моделью) и серверами, которые предоставляют **инструменты** (tools), **ресурсы** (resources) и **шаблоны запросов** (prompts). Сообщения идут по JSON-RPC 2.0. Один сервер можно подключить к разным клиентам, не переписывая интеграцию.

## Ключевые идеи

- **Клиент и сервер:** клиент в приложении, сервер у источника данных или действия.
- **Три вида возможностей:** инструменты, ресурсы, шаблоны запросов.
- **JSON-RPC 2.0:** запросы с `id`, ответы с `result` или `error`.
- **Транспорты:** локальный (stdio) и сетевой (HTTP).
- **Инструменты MCP** превращаются в инструменты модели ([модуль 05](../05-tool-use/overview.ru.md)).
- **Ошибки инструмента** — результат с признаком ошибки, а не ошибка протокола.
- **Безопасность** — главный вопрос: сервер получает доступ к данным и действиям.

## Минимальный пример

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

Обработчик отвечает на `tools/list` и `tools/call`. Ошибка внутри инструмента (нет аргумента `b`) вернулась как результат с `isError: true`, а неизвестный инструмент и неизвестный метод — как ошибки JSON-RPC. Это упрощённая иллюстрация формы сообщений, не полноценный сервер. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Один источник нужен разным приложениям | MCP-сервер |
| Интеграция только для одного приложения | обычный инструмент в коде |
| Чужой сервер из интернета | проверить доверие и права |

- ❌ Не подключайте непроверенные серверы к данным и действиям с высокими правами.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | клиент, сервер, виды возможностей, сообщения |
| [2. Продвинутая теория](advanced.ru.md) | жизненный цикл, транспорты, безопасность |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 09-mcp level 5` |
| 6. Тесты | пока не созданы — `/learn llm 09-mcp level 6` |

## Связанные материалы

- Раньше: [05 · Tool use](../05-tool-use/overview.ru.md), [08 · Агенты](../08-agents/overview.ru.md)
- В треке Claude: [MCP](../../../claude/modules/08-mcp/overview.ru.md)
- Безопасность: [16 · Безопасность LLM](../16-security/overview.ru.md)
- [MCP SDK](../../libraries/mcp-sdk/overview.ru.md)
- [Рецепт: свой MCP-сервер](../../recipes/mcp-server/overview.ru.md)
- [07 · MCP-серверы и клиенты (.NET AI)](../../../dotnet-ai/modules/07-mcp/overview.ru.md)
