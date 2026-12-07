---
title: "Упражнения: Свой MCP-сервер"
lang: ru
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

# Упражнения: Свой MCP-сервер

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Курсорная пагинация

**Задача:** верните порцию из двух id после курсора.

**Ожидаемый результат:** `([3, 4], 4)`.

<details><summary>Подсказка</summary>

`WHERE id > ?`.

</details>

<details><summary>Решение</summary>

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

## 2. Экранирование LIKE

**Задача:** напишите функцию, экранирующую `%`, `_` и обратный слеш.

**Ожидаемый результат:** `50\%\_a`.

<details><summary>Подсказка</summary>

сначала слеш.

</details>

<details><summary>Решение</summary>

```python
def escape(text):
    return text.replace("\\", "\\\\").replace("%", "\\%").replace("_", "\\_")

print(escape("50%_a"))
```

```text
50\%\_a
```

</details>

## 3. Регистр кириллицы

**Задача:** покажите, что `LIKE` не найдёт кириллицу в другом регистре, а `lower` в Python поможет.

**Ожидаемый результат:** `0` и `1`.

<details><summary>Подсказка</summary>

зарегистрируйте функцию.

</details>

<details><summary>Решение</summary>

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
