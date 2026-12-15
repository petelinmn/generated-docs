---
title: "Injection"
lang: en
track: application-security
kind: module
doc: overview
slug: 02-injection
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Injection

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Injection happens when user data gets into a string that something later parses as a language: SQL, a command shell, a template, an expression. The data becomes a part of the command. The main defence is not to glue: pass the command and the values separately.

## Key ideas

- The problem is not "bad characters" but mixing code and data.
- A parameterized query sends values apart from the SQL text.
- Table and column names cannot be parameters: an allowlist is needed.
- Start programs without a shell, passing arguments as a list.
- A value that starts with a hyphen can become a program option.
- User input must not be a template, an expression or code.
- Data from your own database can be hostile too.

## Minimal example

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.executescript("CREATE TABLE users(name TEXT); INSERT INTO users VALUES ('alice'),('bob');")
evil = "' OR 1=1 --"
print(db.execute(f"SELECT name FROM users WHERE name = '{evil}'").fetchall())
print(db.execute("SELECT name FROM users WHERE name = ?", (evil,)).fetchall())
```

```text
[('alice',), ('bob',)]
[]
```

## When to use and when not

- ✅ Parameters or an ORM for every value in a query.
- ✅ A library instead of running an external program, where possible.
- ❌ Home-made escaping when a parameterized interface exists.
- ❌ `eval` to parse user data.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | SQL injection, parameters, command injection |
| [2. Advanced](advanced.en.md) | ORDER BY, LIKE, IN, EF Core, arguments, templates, logs, CSV |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn application-security 02-injection level 5` |
| 6. Tests | not generated yet — `/learn application-security 02-injection level 6` |

## Related materials

- Prerequisites: [01 · Basics and threat modelling](../01-security-basics/overview.en.md)
- Next: [03 · XSS](../03-xss/overview.en.md)
- Database permissions: [PostgreSQL](../../../postgresql/modules/13-security/overview.en.md), [SQL Server](../../../mssql/modules/13-security/overview.en.md)
- Parameterized queries in applications: [SQL in applications](../../../sql/modules/16-sql-in-applications/overview.en.md)
- [Prompt injection](../../../llm/modules/16-security/overview.en.md)
