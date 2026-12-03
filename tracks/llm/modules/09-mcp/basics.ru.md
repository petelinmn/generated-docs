---
title: "MCP: основы"
lang: ru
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

# MCP: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 05](../05-tool-use/overview.ru.md). Примеры показывают форму сообщений; SDK и реальные серверы не запускались. Код запускался на Python 3.15. Точные версии спецификации и методы сверяйте с [официальной документацией](https://modelcontextprotocol.io/specification).

## Роли

| Роль | Что делает |
|---|---|
| Хост | приложение, в котором работает модель |
| Клиент | часть хоста, держит соединение с одним сервером |
| Сервер | отдаёт инструменты, ресурсы и шаблоны |

## Возможности сервера

| Возможность | Что это | Кто управляет |
|---|---|---|
| Инструменты | действия, которые вызывает модель | модель |
| Ресурсы | данные для контекста (файлы, записи) | приложение |
| Шаблоны запросов | готовые заготовки сообщений | пользователь |

## Сообщения

Запрос содержит `jsonrpc`, `id`, `method` и `params`; ответ — тот же `id` и `result` либо `error`:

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

- `tools/list` возвращает описания с `inputSchema` (JSON Schema).
- `tools/call` возвращает `content` (список блоков) и `isError`.
- Ошибка выполнения инструмента — результат с `isError: true`; ошибка протокола (неизвестный метод, неверные параметры) — поле `error`.

## Клиентская сторона

Клиент запрашивает список инструментов и преобразует их в формат API модели; вызов модели превращается обратно в `tools/call`:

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

## Типичные ошибки новичков

- ❌ Путать ошибку протокола и ошибку инструмента → ✅ разные каналы.
- ❌ Подключать чужой сервер без проверки → ✅ проверять доверие.
- ❌ Считать MCP заменой tool use → ✅ это способ поставлять инструменты.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [08 · Агенты](../08-agents/overview.ru.md)

## Источники

- [Model Context Protocol — specification](https://modelcontextprotocol.io/specification)
- [JSON-RPC 2.0 Specification](https://www.jsonrpc.org/specification)
