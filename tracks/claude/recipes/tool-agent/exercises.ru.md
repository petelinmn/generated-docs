---
title: "Упражнения: Агент с инструментами"
lang: ru
track: claude
kind: recipe
doc: exercises
slug: tool-agent
part: 2
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Упражнения: Агент с инструментами

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Третий инструмент

**Задача:** добавьте функцию `price(sku)` и выполните её через `FUNCTIONS`.

**Ожидаемый результат:** результат `{"price": 10}`.

<details><summary>Подсказка</summary>

зарегистрировать функцию в словаре.

</details>

<details><summary>Решение</summary>

```python
import json

FUNCTIONS = {"price": lambda sku: {"price": {"A1": 10}[sku]}}
call = {"name": "price", "input": {"sku": "A1"}}
print(json.dumps(FUNCTIONS[call["name"]](**call["input"])))
```

```text
{"price": 10}
```

</details>

## 2. Неизвестный инструмент

**Задача:** покажите, что вернёт `run_tool` для несуществующего имени.

**Ожидаемый результат:** `is_error: True`.

<details><summary>Подсказка</summary>

ошибка ловится общим `except`.

</details>

<details><summary>Решение</summary>

```python
FUNCTIONS = {}

def run(name, args):
    try:
        return {"content": FUNCTIONS[name](**args)}
    except Exception as e:
        return {"content": f"{type(e).__name__}: {e}", "is_error": True}

print(run("drop_db", {}))
```

```text
{'content': "KeyError: 'drop_db'", 'is_error': True}
```

</details>

## 3. Ключ идемпотентности

**Задача:** сделайте повторный вызов с тем же id безопасным.

**Ожидаемый результат:** заказ создаётся один раз.

<details><summary>Подсказка</summary>

словарь результатов по `tool_use_id`.

</details>

<details><summary>Решение</summary>

```python
done, orders = {}, []

def create_order(call_id, sku):
    if call_id not in done:
        orders.append(sku)
        done[call_id] = {"order": len(orders)}
    return done[call_id]

print(create_order("t1", "A1"), create_order("t1", "A1"), len(orders))
```

```text
{'order': 1} {'order': 1} 1
```

</details>
