---
title: "Упражнения: инъекции"
lang: ru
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

# Упражнения: инъекции

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Поиск товаров

**Задача:** функция `search(db, text, sort, descending)` ищет по подстроке и сортирует по `name` или `price`. Знаки `%` и `_` ищутся буквально.

**Ожидаемый результат:**

```text
['toast', 'tea']
['100% juice']
[]
['toast', 'tea']
```

<details><summary>Подсказка</summary>

Значение — параметром, столбец — из словаря, направление — из булевого флага.

</details>

<details><summary>Решение</summary>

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

Из ввода в текст запроса не попадает ничего: только строки, написанные в коде.

</details>

## 2. 🟡 Безопасный запуск утилиты

**Задача:** принять имя хоста и вызвать программу, не допустив ни внедрения команд, ни внедрения аргументов.

**Ожидаемый результат:**

```text
lookup example.com
'a.com; rm -rf /' -> bad host name
'-oProxyCommand=x' -> bad host name
'a.com\n' -> bad host name
```

<details><summary>Подсказка</summary>

Разрешающий формат, `fullmatch`, список аргументов без оболочки.

</details>

<details><summary>Решение</summary>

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

Формат не даёт значению начаться с дефиса, а список аргументов исключает оболочку.

</details>

## 3. 🔴 Свой маленький шаблонизатор

**Задача:** подставить в пользовательский шаблон только поля `user.name` и `order.id`. Значения не должны раскрываться повторно.

**Ожидаемый результат:**

```text
Hi {{order.id}}, order 7
unknown field: user.password
{user.__class__}
```

<details><summary>Подсказка</summary>

Один проход `re.sub` с функцией замены и множество разрешённых полей.

</details>

<details><summary>Решение</summary>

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

Шаблон не может обратиться к атрибутам: поле — это только ключ словаря из разрешённого набора.

</details>
