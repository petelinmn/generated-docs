---
title: "MCP и connectors: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 08-mcp
part: 2
tags: [claude, mcp, mcp-connector, tool-use, claude-code]
versions: "MCP specification 2026-07-28; Python SDK mcp 2.3.0; anthropic 2.14.0; anthropic-beta mcp-client-2025-11-20"
status: draft
updated: 2026-12-24
---

# MCP и connectors: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Tool use](../07-tool-use/overview.ru.md)

## О чём этот модуль

Инструмент из [модуля 07](../07-tool-use/basics.ru.md) живёт внутри одного приложения: другой клиент должен описать его заново. Model Context Protocol (MCP) выносит инструменты в отдельный сервер со стандартным протоколом, и один сервер обслуживает Claude Code, IDE и собственный код. Модуль объясняет роли хоста, клиента и сервера, три вида возможностей сервера (инструменты, ресурсы, подсказки-шаблоны) и то, как схема инструмента получается из подсказок типов и docstring; сквозной сценарий на Python воспроизводит эту идею маленьким сервером без сетевых зависимостей. Опирается на [модуль 07](../07-tool-use/basics.ru.md): имя, описание и схема входа инструмента, `is_error`; общая картина протокола — в треке [«LLM»](../../../llm/modules/09-mcp/basics.ru.md).

К концу модуля читатель умеет:

- различать хост, клиент и сервер;
- назвать три вида возможностей сервера и кто решает их использовать;
- объяснить, почему подсказки типов и docstring — это интерфейс для модели;
- вернуть ошибку инструмента так, чтобы модель могла ей воспользоваться.

## Как проверялся код

Сервер и клиент MCP запускались по-настоящему: Python-пакет `mcp` 2.3.0, транспорт stdio и Streamable HTTP на локальной машине. Ключа API нет: часть с Claude проверялась на локальной заглушке Messages API, то есть проверены формы запросов, а не решения модели.

## Зачем MCP

Инструмент из [tool use](../07-tool-use/overview.ru.md) живёт внутри вашего приложения. **Model Context Protocol (MCP)** выносит инструменты в отдельный сервер со стандартным протоколом, и один сервер работает с разными приложениями: Claude Code, IDE, вашим кодом.

| Участник | Роль |
|---|---|
| host | приложение с моделью |
| client | соединение приложения с одним сервером |
| server | предоставляет возможности |

| Что даёт сервер | Что это | Кто решает использовать |
|---|---|---|
| tools | действия | модель |
| resources | данные по URI | приложение |
| prompts | шаблоны сообщений | пользователь |

## Сервер

```bash
pip install "mcp==2.3.0"
```

```python
# server.py
from mcp.server.mcpserver import MCPServer
from mcp.server.mcpserver.exceptions import ToolError

mcp = MCPServer("shop", instructions="Look up orders of a demo shop.")
ORDERS = {"A-1": "shipped", "A-2": "pending"}


@mcp.tool()
def order_status(order_id: str) -> str:
    """Return the status of an order by its id, for example A-1."""
    if order_id not in ORDERS:
        raise ToolError(f"unknown order {order_id}; ids look like A-1")
    return ORDERS[order_id]


@mcp.resource("shop://orders/{order_id}")
def order_resource(order_id: str) -> str:
    """One order as text."""
    return f"{order_id}: {ORDERS.get(order_id, 'unknown')}"


@mcp.prompt()
def support_reply(order_id: str) -> str:
    """Draft a reply about an order."""
    return f"Write a short reply about order {order_id}."


if __name__ == "__main__":
    mcp.run()  # stdio by default
```

Типы и docstring становятся схемой и описанием инструмента: модель видит именно их.

## Клиент

```python
# client.py
import asyncio
import sys

from mcp import Client, StdioServerParameters


async def main():
    params = StdioServerParameters(command=sys.executable, args=["server.py"])
    async with Client(params) as client:
        print(client.protocol_version, client.server_info.name)
        tools = (await client.list_tools()).tools
        print([t.name for t in tools])
        for order_id in ("A-1", "Z"):
            r = await client.call_tool("order_status", {"order_id": order_id})
            print(r.is_error, r.content[0].text)
        print((await client.read_resource("shop://orders/A-2")).contents[0].text)
        print((await client.get_prompt("support_reply", {"order_id": "A-1"})).messages[0].content.text)


asyncio.run(main())
```

```text
2026-07-28 shop
['order_status']
False shipped
True Error executing tool order_status: unknown order Z; ids look like A-1
A-2: pending
Write a short reply about order A-1.
```

Ошибка инструмента приходит обычным результатом с `isError`, чтобы модель могла прочитать и исправиться.

## Транспорты

| Транспорт | Как связаны | Когда |
|---|---|---|
| stdio | клиент запускает сервер процессом, сообщения идут через stdin/stdout | локальные инструменты |
| Streamable HTTP | HTTP-запросы на один адрес | общий удалённый сервер |

Старый транспорт HTTP+SSE объявлен устаревшим.

## Частые ошибки новичков

- `print` в stdout у stdio-сервера: в stdout должен идти только протокол. Пишите в stderr.
- Расплывчатые docstring: модель не поймёт, когда вызывать.
- Подключать чужой сервер, не глядя: он получает аргументы и возвращает текст, который читает модель.

## Аналогия: универсальная розетка

До стандарта у каждого прибора была своя вилка и свой адаптер. Стандартная розетка позволяет подключить любое устройство без переделки: прибор (клиент) один раз получает одну вилку, а мастерская (сервер) делает один тип розетки для всех. Так и с MCP: один сервер для Claude Code, IDE и вашего кода.

```mermaid
flowchart LR
  H[host: app with the model] --> C1[client 1]
  H --> C2[client 2]
  C1 --> S1[server: shop]
  C2 --> S2[server: files]
  S1 --> T[tools: model decides]
  S1 --> R[resources: app decides]
  S1 --> P[prompts: user decides]
```

## Сценарий: маленький сервер с тремя видами возможностей

`MiniServer` — упрощённая модель сервера MCP: декоратор `tool` строит описание и схему входа из docstring и подсказок типов, `resource` регистрирует данные по адресу, `prompt` — шаблон сообщения. Ошибка `ToolError` превращается в результат с `is_error`. Это не реализация протокола (нет JSON-RPC и транспорта), а модель идеи; настоящий сервер на пакете `mcp` показан выше в модуле. Скрипт `mini_mcp.py` использует только стандартную библиотеку (Python 3.13):

```python
import inspect

PY_TO_JSON = {str: "string", int: "integer", float: "number", bool: "boolean"}

class ToolError(Exception):
    """An error the model should see (it becomes is_error=True)."""

class MiniServer:
    """A tiny model of an MCP server: tools (model decides), resources (app decides), prompts (user decides)."""
    def __init__(self, name):
        self.name, self.tools, self.resources, self.prompts = name, {}, {}, {}

    def tool(self, fn):
        sig = inspect.signature(fn)
        props = {p: {"type": PY_TO_JSON[prm.annotation]} for p, prm in sig.parameters.items()}
        self.tools[fn.__name__] = {"fn": fn, "description": inspect.getdoc(fn),
                                   "input_schema": {"type": "object", "properties": props, "required": list(props)}}
        return fn

    def resource(self, uri_prefix):
        def deco(fn): self.resources[uri_prefix] = fn; return fn
        return deco

    def prompt(self, fn):
        self.prompts[fn.__name__] = fn; return fn

    def list_tools(self):
        return [{"name": n, "description": t["description"], "input_schema": t["input_schema"]} for n, t in self.tools.items()]

    def call_tool(self, name, args):
        try:
            return {"is_error": False, "text": self.tools[name]["fn"](**args)}
        except ToolError as e:
            return {"is_error": True, "text": str(e)}

    def read_resource(self, uri):
        for prefix, fn in self.resources.items():
            if uri.startswith(prefix):
                return fn(uri[len(prefix):])
        raise KeyError(uri)

mcp = MiniServer("shop")
ORDERS = {"A-1": "shipped", "A-2": "pending"}

@mcp.tool
def order_status(order_id: str) -> str:
    """Return the status of an order by its id, for example A-1."""
    if order_id not in ORDERS:
        raise ToolError(f"unknown order {order_id}; ids look like A-1")
    return ORDERS[order_id]

@mcp.resource("shop://orders/")
def order_resource(order_id):
    return f"{order_id}: {ORDERS.get(order_id, 'unknown')}"

@mcp.prompt
def support_reply(order_id: str) -> str:
    return f"Write a short reply about order {order_id}."

print("tools:", mcp.list_tools())
for oid in ("A-1", "Z"):
    print("call", oid, "->", mcp.call_tool("order_status", {"order_id": oid}))
print("resource:", mcp.read_resource("shop://orders/A-2"))
print("prompt:", mcp.prompts["support_reply"]("A-1"))
```

```text
tools: [{'name': 'order_status', 'description': 'Return the status of an order by its id, for example A-1.', 'input_schema': {'type': 'object', 'properties': {'order_id': {'type': 'string'}}, 'required': ['order_id']}}]
call A-1 -> {'is_error': False, 'text': 'shipped'}
call Z -> {'is_error': True, 'text': 'unknown order Z; ids look like A-1'}
resource: A-2: pending
prompt: Write a short reply about order A-1.
```

### Разбор

- Схема: функция `order_status(order_id: str)` превратилась в инструмент с описанием из docstring и схемой `{"order_id": {"type": "string"}}`, где поле обязательно. Именно это видит модель, поэтому имена, подсказки типов и docstring пишут для неё, а не только для разработчика.
- Вызов и ошибка: для `A-1` получен результат `shipped`, а для `Z` — `is_error: True` с сообщением `unknown order Z; ids look like A-1`, которое подсказывает формат. Исключение не вышло наружу, и модель сможет повторить вызов с исправленным аргументом.
- Ресурс и подсказка: ресурс `shop://orders/A-2` отдаёт данные по адресу (их читает приложение, а не модель), а подсказка `support_reply` — заготовленный шаблон сообщения, который выбирает пользователь. Три вида возможностей различаются тем, кто решает их использовать.

## Когда что использовать

| Решение | Подходит | Не подходит, лучше |
|---|---|---|
| MCP-сервер | один набор инструментов для многих клиентов | один инструмент внутри одного приложения: обычный tool use |
| инструмент (tool) | действие, которое выбирает модель | статичные данные: ресурс |
| ресурс (resource) | данные по URI для приложения | действие с побочным эффектом: инструмент |
| подсказка (prompt) | типовой шаблон для пользователя | динамическое решение модели: инструмент |

Сравнение: функциональные вызовы моделей разных поставщиков описываются по-разному, а MCP даёт общий формат для всех. Цена — дополнительный процесс или сервис и вопросы доверия: чужой MCP-сервер выполняет код с вашими правами ([безопасность, модуль 16](../16-security/basics.ru.md)).

## Попробуйте сами

1. Уберите docstring у `order_status`. Что станет с описанием инструмента?
2. Добавьте параметр `limit: int`. Как изменится схема?
3. Почему ресурс нельзя заменить инструментом без потерь?

<details>
<summary>Ответы</summary>

1. Описание станет `None`: модель получит инструмент без объяснения, когда его применять, и будет выбирать хуже.
2. В `properties` появится `limit` с типом `integer`, и в этой модели он станет обязательным; в настоящих серверах необязательные параметры задаются значением по умолчанию.
3. Инструмент выбирает модель, а ресурс читает приложение: если данные нужны всегда (например, справочник в контексте), их не нужно оформлять вызовом и платить шагом цикла.

</details>

## Итоги

- MCP выносит инструменты в отдельный сервер со стандартным протоколом; хост использует клиенты для подключения к серверам.
- Сервер предлагает инструменты (решает модель), ресурсы (решает приложение) и подсказки (решает пользователь).
- Схему инструмента строят из подсказок типов и docstring: это интерфейс для модели.
- Чужой сервер — это чужой код с вашими правами: подключают осознанно.

**Дальше:** сервер можно подключить и к Claude Code; как устроен сам агент для разработки — в модуле [«Claude Code»](../09-claude-code/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Tool use](../07-tool-use/basics.ru.md)

## Источники

- [Architecture overview](https://modelcontextprotocol.io/docs/learn/architecture)
- [stdio transport](https://modelcontextprotocol.io/specification/2026-07-28/basic/transports/stdio)
- [Tools](https://modelcontextprotocol.io/specification/2026-07-28/server/tools)
