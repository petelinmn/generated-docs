---
title: "Упражнения: MCP"
lang: ru
track: llm
kind: module
doc: exercises
slug: 09-mcp
part: 2
tags: [llm,mcp,json-rpc,tools,resources,client-server]
versions: "Python 3.12+ (checked on 3.15); message shapes only, no SDK run"
status: draft
updated: 2026-12-03
---

# Упражнения: MCP

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Запрос JSON-RPC

**Задача:** напишите `make_request(id, method, params=None)`, которая не добавляет `params`, если он `None`.

**Ожидаемый результат:** у `ping` нет ключа `params`.

<details><summary>Подсказка</summary>

Добавляйте ключ только при необходимости.

</details>

<details><summary>Решение</summary>

```python
def make_request(rid, method, params=None):
    msg = {"jsonrpc": "2.0", "id": rid, "method": method}
    if params is not None:
        msg["params"] = params
    return msg

print(make_request(1, "ping"))                  # {'jsonrpc': '2.0', 'id': 1, 'method': 'ping'}
print("params" in make_request(2, "x", {"a": 1}))   # True
```

</details>

## 2. 🟢 Ответ с ошибкой

**Задача:** напишите `error(id, code, message)`.

**Ожидаемый результат:** `{'jsonrpc': '2.0', 'id': 3, 'error': {'code': -32601, 'message': 'x'}}`.

<details><summary>Подсказка</summary>

Верните словарь с ключом `error`.

</details>

<details><summary>Решение</summary>

```python
def error(rid, code, message):
    return {"jsonrpc": "2.0", "id": rid, "error": {"code": code, "message": message}}

print(error(3, -32601, "x"))
```

</details>

## 3. 🟡 Адаптер инструмента

**Задача:** напишите `to_llm(tool)`, переименовывающую `inputSchema` в `parameters`.

**Ожидаемый результат:** ключи `name`, `description`, `parameters`.

<details><summary>Подсказка</summary>

Постройте новый словарь.

</details>

<details><summary>Решение</summary>

```python
def to_llm(tool):
    return {"name": tool["name"], "description": tool["description"],
            "parameters": tool["inputSchema"]}

print(sorted(to_llm({"name": "a", "description": "d", "inputSchema": {}})))   # ['description', 'name', 'parameters']
```

</details>

## 4. 🔴 Префиксы имён

**Задача:** объедините инструменты нескольких серверов, добавив префикс сервера к имени.

**Ожидаемый результат:** `['fs__read', 'db__read']`.

<details><summary>Подсказка</summary>

Используйте разделитель `__`.

</details>

<details><summary>Решение</summary>

```python
def merge(servers):
    return [f"{srv}__{t}" for srv, tools in servers.items() for t in tools]

print(merge({"fs": ["read"], "db": ["read"]}))   # ['fs__read', 'db__read']
```

</details>
