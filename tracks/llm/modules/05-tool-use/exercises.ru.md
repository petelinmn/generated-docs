---
title: "Упражнения: tool use"
lang: ru
track: llm
kind: module
doc: exercises
slug: 05-tool-use
part: 1
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-03
---

# Упражнения: tool use

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Реестр инструментов

**Задача:** напишите `run_tool(call)`, возвращающую результат или ошибку для неизвестного инструмента.

**Ожидаемый результат:** `{'ok': True, 'content': '4'}` и `{'ok': False, ...}`.

<details><summary>Подсказка</summary>

Храните функции в словаре.

</details>

<details><summary>Решение</summary>

```python
TOOLS = {"double": lambda x: x * 2}

def run_tool(call):
    fn = TOOLS.get(call["name"])
    if fn is None:
        return {"ok": False, "content": f"unknown tool: {call['name']}"}
    return {"ok": True, "content": str(fn(**call["args"]))}

print(run_tool({"name": "double", "args": {"x": 2}}))   # {'ok': True, 'content': '4'}
print(run_tool({"name": "nope", "args": {}}))           # {'ok': False, 'content': 'unknown tool: nope'}
```

</details>

## 2. 🟢 Перехват исключений

**Задача:** дополните `run_tool` так, чтобы исключение инструмента возвращалось как ошибка.

**Ожидаемый результат:** `{'ok': False, 'content': 'ZeroDivisionError: division by zero'}`.

<details><summary>Подсказка</summary>

Оберните вызов в `try`.

</details>

<details><summary>Решение</summary>

```python
TOOLS = {"inv": lambda x: 1 / x}

def run_tool(call):
    try:
        return {"ok": True, "content": str(TOOLS[call["name"]](**call["args"]))}
    except Exception as e:
        return {"ok": False, "content": f"{type(e).__name__}: {e}"}

print(run_tool({"name": "inv", "args": {"x": 0}}))   # {'ok': False, 'content': 'ZeroDivisionError: division by zero'}
```

</details>

## 3. 🟡 Проверка аргументов

**Задача:** напишите проверку: `x` должен быть числом от 0 до 100.

**Ожидаемый результат:** пусто для 50; ошибка для 500 и для строки.

<details><summary>Подсказка</summary>

Исключите `bool` и проверьте диапазон.

</details>

<details><summary>Решение</summary>

```python
def check_args(args):
    x = args.get("x")
    if isinstance(x, bool) or not isinstance(x, (int, float)):
        return ["x: expected number"]
    return [] if 0 <= x <= 100 else ["x: out of range 0..100"]

print(check_args({"x": 50}), check_args({"x": 500}), check_args({"x": "5"}))
# [] ['x: out of range 0..100'] ['x: expected number']
```

</details>

## 4. 🔴 Подтверждение опасных действий

**Задача:** добавьте в `run_tool` множество опасных инструментов и колбэк подтверждения.

**Ожидаемый результат:** отказ человека возвращает ошибку, инструмент не вызывается.

<details><summary>Подсказка</summary>

Передайте `confirm` параметром.

</details>

<details><summary>Решение</summary>

```python
DANGEROUS = {"delete"}
CALLS = []
TOOLS = {"delete": lambda path: CALLS.append(path) or "deleted"}

def run_tool(call, confirm):
    if call["name"] in DANGEROUS and not confirm(call):
        return {"ok": False, "content": "denied by user"}
    return {"ok": True, "content": TOOLS[call["name"]](**call["args"])}

print(run_tool({"name": "delete", "args": {"path": "a"}}, lambda c: False), CALLS)
print(run_tool({"name": "delete", "args": {"path": "a"}}, lambda c: True), CALLS)
# {'ok': False, 'content': 'denied by user'} []
# {'ok': True, 'content': 'deleted'} ['a']
```

</details>
