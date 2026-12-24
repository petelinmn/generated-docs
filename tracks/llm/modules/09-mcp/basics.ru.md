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
updated: 2026-12-24
---

# MCP: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 05](../05-tool-use/overview.ru.md). Примеры показывают форму сообщений; SDK и реальные серверы не запускались. Код запускался на Python 3.15. Точные версии спецификации и методы сверяйте с [официальной документацией](https://modelcontextprotocol.io/specification).

## О чём этот модуль

Инструмент для заказов, написанный под одно приложение, нельзя подключить к другому без переписывания: у каждого свой формат описания и вызова. MCP (Model Context Protocol) — открытый протокол, по которому приложение с моделью обращается к серверу с инструментами, данными и шаблонами. Модуль показывает роли хоста, клиента и сервера, три вида возможностей сервера, обмен сообщениями JSON-RPC и разницу между ошибкой протокола и ошибкой инструмента. Сквозной пример — сервер заказов с одним инструментом `get_order_status`. Опирается на [модуль 05](../05-tool-use/basics.ru.md) (описание инструмента и цикл вызова), [модуль 08](../08-agents/basics.ru.md) (агент выбирает инструменты) и [модуль 04](../04-structured-output/basics.ru.md) (JSON-схема аргументов).

К концу модуля читатель умеет:

- назвать роли хоста, клиента и сервера и три вида возможностей сервера;
- прочитать запрос и ответ JSON-RPC: `id`, `method`, `result`, `error`;
- отличить ошибку протокола от ошибки инструмента (`isError`);
- объяснить, как хост превращает описания сервера в инструменты модели;
- назвать риски подключения чужого сервера.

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

## Аналогия: розетка стандарта USB

До USB у каждого устройства был свой разъём, и каждый компьютер надо было переделывать под устройство. MCP — такой же общий разъём: сервер заказов один раз реализует протокол, и его можно подключить к любому хосту, который понимает MCP. Хост — компьютер, клиент — порт, сервер — устройство. Как и с USB, удобство имеет цену: в порт можно воткнуть и неизвестное устройство, поэтому подключать надо только проверенные серверы.

```mermaid
sequenceDiagram
    participant H as Host (client part)
    participant S as MCP server
    H->>S: initialize (protocolVersion, clientInfo)
    S-->>H: result (capabilities, serverInfo)
    H-)S: notifications/initialized
    H->>S: tools/list
    S-->>H: tools with inputSchema
    H->>S: tools/call
    S-->>H: content + isError
```

## Сценарий: сервер заказов и клиент

Скрипт собирает в одном процессе и сервер, и клиента. `handle` — сервер: принимает один запрос и возвращает ответ (для уведомления без `id` ответа нет). `Client` нумерует запросы и обменивается с сервером строками JSON через функцию `transport`; в настоящем MCP на её месте канал stdio или HTTP. `to_llm_tool` показывает, как хост превращает описание сервера в формат инструмента модели. Это модель протокола для объяснения, а не реальные SDK и серверы: названия методов и поля нужно сверять со [спецификацией](https://modelcontextprotocol.io/specification). Скрипт `mcp.py` использует только стандартную библиотеку (Python 3.13):

```python
import json

ORDERS = {"A-100": "shipped", "A-101": "new"}

TOOLS = [{"name": "get_order_status", "description": "Status of an order by id",
          "inputSchema": {"type": "object", "properties": {"order_id": {"type": "string"}},
                          "required": ["order_id"]}}]

def reply(rid, **body):
    return {"jsonrpc": "2.0", "id": rid, **body}

def handle(req):
    """A tiny MCP-style server: one request in, one response out (None for notifications)."""
    method, rid = req.get("method"), req.get("id")
    if rid is None:                       # a notification: no id, no response
        return None
    if method == "initialize":
        return reply(rid, result={"protocolVersion": req["params"]["protocolVersion"],
                                  "capabilities": {"tools": {}},
                                  "serverInfo": {"name": "orders-demo", "version": "0.1"}})
    if method == "tools/list":
        return reply(rid, result={"tools": TOOLS})
    if method == "tools/call":
        p = req["params"]
        if p["name"] != "get_order_status":
            return reply(rid, error={"code": -32602, "message": f"unknown tool: {p['name']}"})
        oid = p.get("arguments", {}).get("order_id")
        if oid not in ORDERS:             # a tool failure is a result with isError, not a protocol error
            return reply(rid, result={"content": [{"type": "text", "text": f"no order {oid}"}], "isError": True})
        return reply(rid, result={"content": [{"type": "text", "text": ORDERS[oid]}], "isError": False})
    return reply(rid, error={"code": -32601, "message": "method not found"})

class Client:
    """Talks to a server through a transport: here, JSON text lines to the handler."""
    def __init__(self, transport):
        self.transport, self.next_id = transport, 0
    def request(self, method, params=None):
        self.next_id += 1
        msg = {"jsonrpc": "2.0", "id": self.next_id, "method": method}
        if params is not None:
            msg["params"] = params
        return json.loads(self.transport(json.dumps(msg)))
    def notify(self, method):
        self.transport(json.dumps({"jsonrpc": "2.0", "method": method}))

def transport(line):
    out = handle(json.loads(line))
    return json.dumps(out) if out is not None else ""

def to_llm_tool(t):
    # the host adapts server tool definitions to the model API's own format
    return {"name": t["name"], "description": t["description"], "parameters": t["inputSchema"]}

c = Client(transport)
init = c.request("initialize", {"protocolVersion": "2025-06-18", "capabilities": {},
                                "clientInfo": {"name": "demo-host", "version": "0.1"}})
print("server:", init["result"]["serverInfo"], "| capabilities:", list(init["result"]["capabilities"]))
c.notify("notifications/initialized")
tools = c.request("tools/list")["result"]["tools"]
print("for the model:", [to_llm_tool(t)["name"] for t in tools])

for args in [{"order_id": "A-100"}, {"order_id": "A-999"}]:
    r = c.request("tools/call", {"name": "get_order_status", "arguments": args})
    print("call", args, "->", r["result"]["content"][0]["text"], "| isError:", r["result"]["isError"])
print("unknown tool ->", c.request("tools/call", {"name": "drop_table", "arguments": {}})["error"])
print("unknown method ->", c.request("resources/list")["error"])
```

```text
server: {'name': 'orders-demo', 'version': '0.1'} | capabilities: ['tools']
for the model: ['get_order_status']
call {'order_id': 'A-100'} -> shipped | isError: False
call {'order_id': 'A-999'} -> no order A-999 | isError: True
unknown tool -> {'code': -32602, 'message': 'unknown tool: drop_table'}
unknown method -> {'code': -32601, 'message': 'method not found'}
```

### Разбор

- Первая строка вывода — рукопожатие. Клиент отправил `initialize` со своей версией протокола и сведениями о себе, сервер ответил своими сведениями и перечнем возможностей (`tools`). Затем клиент отправил уведомление `notifications/initialized`: у него нет `id`, поэтому ответа нет (`transport` вернул пустую строку). Только после этого начинается работа.
- `tools/list` вернул описание инструмента вместе с `inputSchema`, а `to_llm_tool` переложил его в формат модели (`parameters`). Так хост узнаёт о возможностях сервера без собственного кода под каждый инструмент — в этом и смысл протокола.
- Вызов для `A-100` дал `shipped` и `isError: False`. Для несуществующего `A-999` результат тоже обычный ответ, но с `isError: True` и текстом «no order A-999»: ошибка инструмента — это содержимое, которое должна увидеть модель, чтобы исправиться (как в [модуле 05](../05-tool-use/basics.ru.md)).
- Неизвестный инструмент и неизвестный метод — ошибки протокола: у ответа нет `result`, есть поле `error` с кодом (`-32602`, `-32601`, стандартные коды JSON-RPC). Эти ошибки относятся к клиенту, а не к модели: хост обрабатывает их сам. Путать два канала нельзя: иначе модель будет получать технические сообщения, а программа не заметит реального сбоя.
- Запросы нумеруются: ответ несёт тот же `id`, что и запрос, поэтому клиент может держать несколько запросов в полёте. Кроме инструментов сервер может предоставлять ресурсы (данные для контекста) и шаблоны промптов; в примере сервер объявил только `tools`.

## Когда что использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| MCP-сервер | один набор инструментов для разных хостов и моделей | единственное приложение и один-два инструмента |
| функции прямо в приложении ([модуль 05](../05-tool-use/basics.ru.md)) | простота, полный контроль | инструменты нужны в нескольких приложениях |
| обычный REST API | сервис уже есть для людей и программ | модель должна находить и описывать инструменты сама |
| плагин конкретного хоста | глубокая интеграция в одно приложение | переносимость |

Сравнение: MCP относится к вызову инструментов так, как драйвер к устройству: сам по себе он ничего не умеет, но избавляет каждый хост от написания отдельной интеграции. Всё, что подключается через него, получает права вашего хоста, поэтому внешний сервер — это доверенный код, а описания его инструментов — потенциальный канал внедрения команд ([модуль 16](../16-security/basics.ru.md)).

## Попробуйте сами

1. Вызовите `get_order_status` без аргументов. Какой ответ и в каком поле?
2. Передайте `transport` уведомление `notifications/initialized` напрямую. Что вернётся?
3. Какой `id` будет у второго запроса нового клиента?

<details>
<summary>Ответы</summary>

1. Ответ в `result` с `isError: True` и текстом `no order None`: отсутствие аргумента — ошибка инструмента, а не протокола. Ждать от модели исправления можно только если текст понятен: стоит проверять аргументы и писать осмысленные сообщения.
2. Пустая строка: у уведомления нет `id`, и сервер не отвечает.
3. `2`: нумерация идёт с единицы и растёт на каждый запрос; уведомления номеров не занимают.

</details>

## Итоги

- MCP — общий протокол между хостом (приложением с моделью) и серверами инструментов, данных и шаблонов.
- Обмен — сообщения JSON-RPC; начинается с рукопожатия `initialize`.
- Описания инструментов приходят от сервера, хост переводит их в формат модели.
- Ошибка протокола (`error`) и ошибка инструмента (`isError`) — разные каналы.
- Внешний сервер — доверенный код: его подключают осознанно.

**Дальше:** агент и инструменты теперь работают, но как узнать, что ответы хорошие и что очередное изменение промпта их не ухудшило? Это задача оценки — в модуле [«Оценка качества»](../10-evals/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [08 · Агенты](../08-agents/overview.ru.md)

## Источники

- [Model Context Protocol — specification](https://modelcontextprotocol.io/specification)
- [JSON-RPC 2.0 Specification](https://www.jsonrpc.org/specification)
