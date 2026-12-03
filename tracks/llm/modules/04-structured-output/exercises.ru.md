---
title: "Упражнения: структурированный вывод"
lang: ru
track: llm
kind: module
doc: exercises
slug: 04-structured-output
part: 1
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Упражнения: структурированный вывод

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Извлечь JSON

**Задача:** напишите `extract_json(text)`, берущую объект между первой `{` и последней `}`.

**Ожидаемый результат:** `{'a': 1}` для `'ok {"a": 1} bye'`.

<details><summary>Подсказка</summary>

Используйте `find`, `rfind` и `json.loads`.

</details>

<details><summary>Решение</summary>

```python
import json

def extract_json(text):
    s, e = text.find("{"), text.rfind("}")
    if s == -1 or e < s:
        raise ValueError("no JSON object found")
    return json.loads(text[s:e + 1])

print(extract_json('ok {"a": 1} bye'))   # {'a': 1}
```

</details>

## 2. 🟢 Проверка типов

**Задача:** напишите `check(data, schema)`, возвращающую список ошибок; `True` не должно считаться `int`.

**Ожидаемый результат:** `['a: expected int']` для `{'a': True}` и схемы `{'a': int}`.

<details><summary>Подсказка</summary>

Исключите `bool` отдельным условием.

</details>

<details><summary>Решение</summary>

```python
def check(data, schema):
    errors = []
    for k, t in schema.items():
        if k not in data:
            errors.append(f"missing: {k}")
        elif not isinstance(data[k], t) or isinstance(data[k], bool) and t is not bool:
            errors.append(f"{k}: expected {t.__name__}")
    return errors

print(check({"a": True}, {"a": int}))   # ['a: expected int']
print(check({}, {"a": int}))            # ['missing: a']
```

</details>

## 3. 🟡 Допустимые значения

**Задача:** добавьте проверку перечисления: поле `level` только из `low`, `mid`, `high`.

**Ожидаемый результат:** ошибка для `'extreme'`, пусто для `'mid'`.

<details><summary>Подсказка</summary>

Храните допустимые значения в множестве.

</details>

<details><summary>Решение</summary>

```python
ALLOWED = {"low", "mid", "high"}

def check_level(data):
    v = data.get("level")
    return [] if v in ALLOWED else [f"level: {v!r} not in {sorted(ALLOWED)}"]

print(check_level({"level": "extreme"}))   # ["level: 'extreme' not in ['high', 'low', 'mid']"]
print(check_level({"level": "mid"}))       # []
```

</details>

## 4. 🔴 Повтор с предельным числом

**Задача:** напишите функцию, которая вызывает модель до `n` раз и при неудаче бросает `RuntimeError`.

**Ожидаемый результат:** успех на второй попытке возвращает `(результат, 2)`; три отказа дают `RuntimeError`.

<details><summary>Подсказка</summary>

Используйте счётчик попыток и `for`.

</details>

<details><summary>Решение</summary>

```python
import json

def ask(model, n=3):
    for i in range(1, n + 1):
        try:
            return json.loads(model()), i
        except json.JSONDecodeError:
            pass
    raise RuntimeError("gave up")

it = iter(["oops", '{"ok": 1}'])
print(ask(lambda: next(it)))      # ({'ok': 1}, 2)
try: ask(lambda: "bad")
except RuntimeError as e: print(e)   # gave up
```

</details>
