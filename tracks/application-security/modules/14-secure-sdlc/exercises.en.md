---
title: "Exercises: secure development"
lang: en
track: application-security
kind: module
doc: exercises
slug: 14-secure-sdlc
part: 3
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Exercises: secure development

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Negative tests

**Task:** check `can_delete(role)` on all roles and print those allowed.

**Expected result:**

```text
['admin']
```

<details><summary>Hint</summary>

List an unknown role and an empty one too.

</details>

<details><summary>Solution</summary>

```python
def can_delete(role):
    return role == "admin"

ROLES = ["admin", "editor", "user", "", "ADMIN", None]
allowed = [r for r in ROLES if can_delete(r)]
assert allowed == ["admin"]
print(allowed)
```

Checking the full list of the allowed catches extra access that an "admin can" test would miss.

</details>

## 2. 🟡 Fixing the parser

**Task:** fix the parsing so that any input gives either a result or `ValueError`, and check it on 10000 random strings.

**Expected result:**

```text
no unexpected errors
```

<details><summary>Hint</summary>

Check that `len(data) >= 2 + data[0]`.

</details>

<details><summary>Solution</summary>

```python
import random

def parse_header(data):
    if not data or len(data) < 2 + data[0]:
        raise ValueError("truncated")
    return data[1:1 + data[0]], data[1 + data[0]]

rng = random.Random(1)
for _ in range(10000):
    try:
        parse_header(rng.randbytes(rng.randrange(0, 8)))
    except ValueError:
        pass
print("no unexpected errors")
```

The property "only expected errors" is a simple and useful oracle.

</details>

## 3. 🟡 A tiny analyzer

**Task:** find `eval` and `pickle.loads` calls in Python source by the syntax tree.

**Expected result:**

```text
[(2, 'eval'), (3, 'pickle.loads')]
```

<details><summary>Hint</summary>

`ast.walk` and `ast.Call`; get the name with `ast.unparse(node.func)`.

</details>

<details><summary>Solution</summary>

```python
import ast

BANNED = {"eval", "pickle.loads"}

def scan(source):
    found = [(n.lineno, ast.unparse(n.func)) for n in ast.walk(ast.parse(source))
             if isinstance(n, ast.Call) and ast.unparse(n.func) in BANNED]
    return sorted(found)

code = 'text = "eval(x)"\neval(text)\npickle.loads(data)\n'
print(scan(code))
```

Text inside a string is not counted as a call, unlike with text search. But such an analyzer misses the alias `from pickle import loads`.

</details>

## 4. 🔴 Prioritising findings

**Task:** sort findings: first those reachable from outside and already exploited, then by severity.

**Expected result:**

```text
['B', 'C', 'A']
```

<details><summary>Hint</summary>

The sort key is a tuple.

</details>

<details><summary>Solution</summary>

```python
findings = [
    {"id": "A", "cvss": 9.8, "reachable": False, "exploited": False},
    {"id": "B", "cvss": 7.5, "reachable": True, "exploited": True},
    {"id": "C", "cvss": 8.8, "reachable": True, "exploited": False},
]

ordered = sorted(findings, key=lambda f: (f["reachable"], f["exploited"], f["cvss"]), reverse=True)
print([f["id"] for f in ordered])
```

The highest score ended up last: the vulnerable code is unreachable. That decision must be rechecked after changes.

</details>
