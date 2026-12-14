---
title: "Exercises: logging and error handling"
lang: en
track: application-security
kind: module
doc: exercises
slug: 13-logging-and-errors
part: 3
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: logging and error handling

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Failing safe

**Task:** a function returns `True` only if the check returned exactly `True`; an exception and any other value mean refusal.

**Expected result:**

```text
True False False False
```

<details><summary>Hint</summary>

`is True`.

</details>

<details><summary>Solution</summary>

```python
def allowed(check):
    try:
        return check() is True
    except Exception:
        return False

def boom():
    raise TimeoutError

print(allowed(lambda: True), allowed(lambda: "false"), allowed(lambda: None), allowed(boom))
```

The string `"false"` is truthy in Python, so a plain `if check():` would let it in.

</details>

## 2. 🟡 Masking nested data

**Task:** mask the values of the `password` and `token` keys at any depth.

**Expected result:**

```text
{'user': 'a', 'auth': {'password': '***'}, 'items': [{'token': '***'}]}
```

<details><summary>Hint</summary>

Recursion over dictionaries and lists.

</details>

<details><summary>Solution</summary>

```python
HIDDEN = {"password", "token"}

def redact(value):
    if isinstance(value, dict):
        return {k: "***" if k.lower() in HIDDEN else redact(v) for k, v in value.items()}
    if isinstance(value, list):
        return [redact(v) for v in value]
    return value

print(redact({"user": "a", "auth": {"password": "x"}, "items": [{"token": "y"}]}))
```

The function does not change the source data; it builds new data.

</details>

## 3. 🟡 A generic answer with an identifier

**Task:** run a handler; on an exception write the error type and identifier to the log list and return only the identifier to the client.

**Expected result:**

```text
(200, 'ok')
(500, 'error id: req-2')
['req-2 ValueError']
```

<details><summary>Hint</summary>

Pass the identifier as a parameter.

</details>

<details><summary>Solution</summary>

```python
LOG = []

def handle(action, request_id):
    try:
        return 200, action()
    except Exception as e:
        LOG.append(f"{request_id} {type(e).__name__}")
        return 500, f"error id: {request_id}"

def fail():
    raise ValueError("password=s3cr3t")

print(handle(lambda: "ok", "req-1"))
print(handle(fail, "req-2"))
print(LOG)
```

The exception message is not recorded: it might hold a secret. Real code writes the stack to a protected log.

</details>

## 4. 🔴 Detecting enumeration

**Task:** from a list of events find users refused on 3 or more different objects.

**Expected result:**

```text
['mallory']
```

<details><summary>Hint</summary>

A dictionary "user to set of objects".

</details>

<details><summary>Solution</summary>

```python
from collections import defaultdict

EVENTS = [("mallory", 1, 404), ("mallory", 2, 403), ("alice", 7, 404), ("alice", 7, 404),
          ("alice", 7, 404), ("mallory", 3, 404), ("bob", 5, 200)]

def suspects(events, threshold=3):
    seen = defaultdict(set)
    for user, obj, status in events:
        if status in (403, 404):
            seen[user].add(obj)
    return sorted(u for u, objects in seen.items() if len(objects) >= threshold)

print(suspects(EVENTS))
```

Counting different objects is better than counting all refusals: reloading a broken link does not cause a false alarm.

</details>
