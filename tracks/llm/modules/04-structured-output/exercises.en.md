---
title: "Exercises: structured output"
lang: en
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

# Exercises: structured output

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 Extract JSON

**Task:** write `extract_json(text)` that takes the object between the first `{` and the last `}`.

**Expected result:** `{'a': 1}` for `'ok {"a": 1} bye'`.

<details><summary>Hint</summary>

Use `find`, `rfind` and `json.loads`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟢 Type check

**Task:** write `check(data, schema)` returning a list of errors; `True` must not count as `int`.

**Expected result:** `['a: expected int']` for `{'a': True}` and schema `{'a': int}`.

<details><summary>Hint</summary>

Exclude `bool` with a separate condition.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Allowed values

**Task:** add an enumeration check: the `level` field only from `low`, `mid`, `high`.

**Expected result:** an error for `'extreme'`, empty for `'mid'`.

<details><summary>Hint</summary>

Keep the allowed values in a set.

</details>

<details><summary>Solution</summary>

```python
ALLOWED = {"low", "mid", "high"}

def check_level(data):
    v = data.get("level")
    return [] if v in ALLOWED else [f"level: {v!r} not in {sorted(ALLOWED)}"]

print(check_level({"level": "extreme"}))   # ["level: 'extreme' not in ['high', 'low', 'mid']"]
print(check_level({"level": "mid"}))       # []
```

</details>

## 4. 🔴 Retry with a limit

**Task:** write a function that calls a model up to `n` times and raises `RuntimeError` on failure.

**Expected result:** success on the second attempt returns `(result, 2)`; three failures raise `RuntimeError`.

<details><summary>Hint</summary>

Use an attempt counter and `for`.

</details>

<details><summary>Solution</summary>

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
