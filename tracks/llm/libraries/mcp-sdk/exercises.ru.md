---
title: "Упражнения: MCP SDK"
lang: ru
track: llm
kind: library
doc: exercises
slug: mcp-sdk
part: 2
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Упражнения: MCP SDK

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Фильтр инструментов

**Задача:** оставьте только разрешённые инструменты перед передачей модели.

**Ожидаемый результат:** `['read']`.

<details><summary>Подсказка</summary>

фильтруйте по имени.

</details>

<details><summary>Решение</summary>

```python
tools = [{"name": "read"}, {"name": "delete"}]
print([t["name"] for t in tools if t["name"] in {"read"}])
```

```text
['read']
```

</details>

## 2. Префиксы имён

**Задача:** объедините инструменты двух серверов без коллизий имён.

**Ожидаемый результат:** два разных имени `search`.

<details><summary>Подсказка</summary>

добавьте имя сервера.

</details>

<details><summary>Решение</summary>

```python
servers = {"docs": ["search"], "mail": ["search"]}
print([f"{server}__{tool}" for server, tools in servers.items() for tool in tools])
```

```text
['docs__search', 'mail__search']
```

</details>

## 3. Обрезка результата

**Задача:** ограничьте длину результата инструмента и сообщите об этом модели.

**Ожидаемый результат:** строка с пометкой.

<details><summary>Подсказка</summary>

срез и суффикс.

</details>

<details><summary>Решение</summary>

```python
def cap(text, limit=20):
    return text if len(text) <= limit else f"{text[:limit]}... [truncated {len(text) - limit} chars]"

print(cap("x" * 30))
```

```text
xxxxxxxxxxxxxxxxxxxx... [truncated 10 chars]
```

</details>
