---
title: "Exercises: injection"
lang: en
track: application-security
kind: module
doc: exercises
slug: 02-injection
part: 1
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: injection

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Product search

**Task:** the function `search(db, text, sort, descending)` searches by substring and sorts by `name` or `price`. The characters `%` and `_` are searched literally.

**Expected result:**

```text
['toast', 'tea']
['100% juice']
[]
['toast', 'tea']
```

<details><summary>Hint</summary>

The value as a parameter, the column from a dictionary, the direction from a boolean flag.

</details>

<details><summary>Solution</summary>

```python
import sqlite3

SORT = {"name": "name", "price": "price"}

def search(db, text, sort="name", descending=False):
    column = SORT.get(sort, "name")
    direction = "DESC" if descending else "ASC"
    escaped = text.replace("\\", "\\\\").replace("%", "\\%").replace("_", "\\_")
    sql = f"SELECT name FROM products WHERE name LIKE ? ESCAPE '\\' ORDER BY {column} {direction}"
    return [row[0] for row in db.execute(sql, (f"%{escaped}%",))]

db = sqlite3.connect(":memory:")
db.executescript("CREATE TABLE products(name TEXT, price INT); INSERT INTO products VALUES ('tea',5),('100% juice',9),('toast',3);")
print(search(db, "t", "price"))
print(search(db, "%"))
print(search(db, "' OR 1=1 --"))
print(search(db, "t", "price; DROP TABLE products", True))
```

Nothing from input gets into the query text: only strings written in the code.

</details>

## 2. 🟡 Running a tool safely

**Task:** accept a host name and call a program, allowing neither command injection nor argument injection.

**Expected result:**

```text
lookup example.com
'a.com; rm -rf /' -> bad host name
'-oProxyCommand=x' -> bad host name
'a.com\n' -> bad host name
```

<details><summary>Hint</summary>

An allowing format, `fullmatch`, an argument list without a shell.

</details>

<details><summary>Solution</summary>

```python
import re, subprocess, sys

HOST = re.compile(r"[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?(\.[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?)*")

def lookup_command(host):
    if len(host) > 253 or not HOST.fullmatch(host):
        raise ValueError("bad host name")
    # sys.executable stands in for a real tool, so the example runs anywhere
    return [sys.executable, "-c", "import sys; print('lookup', sys.argv[1])", host]

for host in ["example.com", "a.com; rm -rf /", "-oProxyCommand=x", "a.com\n"]:
    try:
        print(subprocess.run(lookup_command(host), capture_output=True, text=True, timeout=10).stdout.strip())
    except ValueError as e:
        print(repr(host), "->", e)
```

The format does not let the value start with a hyphen, and the argument list rules out a shell.

</details>

## 3. 🔴 A small template engine of your own

**Task:** substitute only the fields `user.name` and `order.id` into a user template. Values must not be expanded again.

**Expected result:**

```text
Hi {{order.id}}, order 7
unknown field: user.password
{user.__class__}
```

<details><summary>Hint</summary>

One pass of `re.sub` with a replacement function and a set of allowed fields.

</details>

<details><summary>Solution</summary>

```python
import re

FIELDS = {"user.name", "order.id"}

def render(template, values):
    def replace(match):
        key = match.group(1)
        if key not in FIELDS:
            raise ValueError(f"unknown field: {key}")
        return str(values[key])
    return re.sub(r"\{\{\s*([a-z.]+)\s*\}\}", replace, template)

values = {"user.name": "{{order.id}}", "order.id": 7}
print(render("Hi {{ user.name }}, order {{order.id}}", values))
try:
    render("{{user.password}}", values)
except ValueError as e:
    print(e)
print(render("{user.__class__}", values))
```

The template cannot reach attributes: a field is only a dictionary key from the allowed set.

</details>
