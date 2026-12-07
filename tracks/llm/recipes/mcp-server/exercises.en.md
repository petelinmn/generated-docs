---
title: "Exercises: Your own MCP server"
lang: en
track: llm
kind: recipe
doc: exercises
slug: mcp-server
part: 2
tags: [mcp, mcp-server, tool-use, sqlite, testing]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Exercises: Your own MCP server

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Cursor pagination

**Task:** return a page of two ids after a cursor.

**Expected result:** `([3, 4], 4)`.

<details><summary>Hint</summary>

`WHERE id > ?`.

</details>

<details><summary>Solution</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE n(id INTEGER PRIMARY KEY)")
db.executemany("INSERT INTO n VALUES (?)", [(i,) for i in range(1, 6)])
rows = [r[0] for r in db.execute("SELECT id FROM n WHERE id > ? ORDER BY id LIMIT 2", (2,))]
print((rows, rows[-1] if rows else None))
```

```text
([3, 4], 4)
```

</details>

## 2. Escaping LIKE

**Task:** write a function escaping `%`, `_` and the backslash.

**Expected result:** `50\%\_a`.

<details><summary>Hint</summary>

the backslash first.

</details>

<details><summary>Solution</summary>

```python
def escape(text):
    return text.replace("\\", "\\\\").replace("%", "\\%").replace("_", "\\_")

print(escape("50%_a"))
```

```text
50\%\_a
```

</details>

## 3. Cyrillic case

**Task:** show that `LIKE` misses Cyrillic in another case and that Python's `lower` helps.

**Expected result:** `0` and `1`.

<details><summary>Hint</summary>

register a function.

</details>

<details><summary>Solution</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
word, query = "План", "план"       # "Plan" and "plan" in Russian
db.create_function("plower", 1, str.lower)
print(db.execute("SELECT ? LIKE ?", (word, query)).fetchone()[0])
print(db.execute("SELECT plower(?) LIKE plower(?)", (word, query)).fetchone()[0])
```

```text
0
1
```

</details>
