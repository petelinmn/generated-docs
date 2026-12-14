---
title: "Injection: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 02-injection
part: 1
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Injection: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What cannot be a parameter

A parameter is a value. It will not become a column name:

```csharp
var order = "password";
Console.WriteLine(string.Join(",", Query("SELECT name FROM users ORDER BY $o", ("$o", order))));
Console.WriteLine(string.Join(",", Query("SELECT name FROM users ORDER BY name")));
Console.WriteLine(string.Join(",", Query("SELECT name FROM users ORDER BY password")));
```

```text
alice,bob
alice,bob
bob,alice
```

Sorting by a parameter sorts by a constant, and the order does not change. Names and directions need an allowlist that turns input into text written in advance:

```csharp
var columns = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){ ["name"]="name", ["id"]="id" };
Console.WriteLine(columns.GetValueOrDefault("password", "id"));
```

```text
id
```

## LIKE

A parameter protects from injection, but `%` and `_` remain pattern characters:

```csharp
Console.WriteLine(string.Join(",", Query("SELECT name FROM users WHERE name LIKE $p || '%'", ("$p", "%"))));
var esc = "%".Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
Console.WriteLine("[" + string.Join(",", Query(@"SELECT name FROM users WHERE name LIKE $p || '%' ESCAPE '\'", ("$p", esc))) + "]");
```

```text
alice,bob
[]
```

## A list in IN

Generate one parameter per element and limit the length of the list:

```csharp
var ids = new[] { 1, 2 };
var names = ids.Select((_, i) => "$p" + i).ToArray();
Console.WriteLine($"SELECT name FROM users WHERE id IN ({string.Join(",", names)})");
```

```text
SELECT name FROM users WHERE id IN ($p0,$p1)
```

## An ORM gives no guarantee

EF Core LINQ queries are parameterized. With raw SQL everything depends on the method. The table has two rows, `evil` is `' OR 1=1 --`:

```csharp
Console.WriteLine(db.Users.FromSql($"SELECT * FROM Users WHERE Name = {evil}").Count());
Console.WriteLine(db.Users.FromSqlRaw($"SELECT * FROM Users WHERE Name = '{evil}'").AsEnumerable().Count());
Console.WriteLine(db.Users.FromSqlRaw("SELECT * FROM Users WHERE Name = {0}", evil).Count());
Console.WriteLine(db.Database.SqlQuery<string>($"SELECT Name AS Value FROM Users WHERE Name = {evil}").AsEnumerable().Count());
```

```text
0
2
0
0
```

`FromSql` and `SqlQuery` receive a `FormattableString`, and the interpolated values become parameters. `FromSqlRaw` receives a ready string; the analyzer warns about it (EF1002). It is safe only with `{0}` placeholders.

## Argument injection

There is no shell, but the program parses its arguments itself, and a value with a hyphen becomes an option:

```python
import os, subprocess
ref = "--output=pwned.txt"  # a "branch name" sent by the user
subprocess.run(["git", "log", ref], check=True)
print(os.path.exists("pwned.txt"))
r = subprocess.run(["git", "log", "--end-of-options", ref], capture_output=True, text=True)
print(r.returncode, r.stderr.splitlines()[0])
```

```text
True
128 fatal: option '--output=pwned.txt' must come before non-option arguments
```

Git created a file from the "branch name". The defence: an allowing format for the value (the first character is not `-`) and an end-of-options separator if the program supports one (`--end-of-options` in git, `--` in many tools).

## Templates and code

User input is data for a template, not the template itself:

```python
import jinja2
from jinja2.sandbox import SandboxedEnvironment

evil = "{{ 7*7 }} {{ cycler.__init__.__globals__.os.name }}"
print(jinja2.Environment().from_string("Hi " + evil).render())
print(jinja2.Environment().from_string("Hi {{ n }}").render(n=evil))
try:
    SandboxedEnvironment().from_string(evil).render()
except Exception as e:
    print(type(e).__name__)
```

```text
Hi 49 nt
Hi {{ 7*7 }} {{ cycler.__init__.__globals__.os.name }}
SecurityError
```

In the first case a template from input reached the `os` module (SSTI). In the second the input stayed text. A sandbox lowers the risk but does not make other people's templates safe.

The same goes for `eval`; for literals there is `ast.literal_eval`:

```python
import ast

print(eval("__import__('os').name"))
for s in ["[1, 2, {'a': 3}]", "__import__('os').name"]:
    try: print(ast.literal_eval(s))
    except ValueError as e: print("ValueError")
```

```text
nt
[1, 2, {'a': 3}]
ValueError
```

`ast.literal_eval` does not execute code, but the documentation warns that crafted input can exhaust memory or the stack.

## Logs and CSV

```python
import logging, sys

logging.basicConfig(stream=sys.stdout, format="%(levelname)s %(message)s", level="INFO")
user = "bob\nINFO admin logged in"
logging.info("failed login: %s", user)
logging.info("failed login: %r", user)
```

```text
INFO failed login: bob
INFO admin logged in
INFO failed login: 'bob\nINFO admin logged in'
```

A newline forged a log entry. Structured logging and escaping help. CSV has a similar problem: a cell starting with `=`, `+`, `-` or `@` may be executed by a spreadsheet as a formula.

## Best practices

- Use a safe interface rather than escaping.
- Give the database account minimal rights.
- Turn on analyzer warnings (CA2100, EF1002) and do not suppress them without a reason.
- Do not show the database error text to the client.

## Common mistakes

- ❌ A stored procedure as a defence while it glues SQL inside → ✅ parameters inside too.
- ❌ Trusting values from your own database → ✅ parameterize them too.
- ❌ Looking for the word `DROP` in a query → ✅ do not glue.

## Comparison with other tracks

[XSS](../03-xss/basics.en.md) is the same mistake where the executor is a browser. [Prompt injection](../../../llm/modules/16-security/overview.en.md) is similar, but a language model has no reliable analogue of parameters.

## Related materials

- [Programmability in SQL Server](../../../mssql/modules/07-programmability/overview.en.md)
- [An agent with tools](../../../llm/recipes/agent-with-tools/overview.en.md)

## Sources

- [EF Core: SQL queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Jinja: sandbox](https://jinja.palletsprojects.com/en/stable/sandbox/)
- [Python: ast.literal_eval](https://docs.python.org/3/library/ast.html#ast.literal_eval)
- [OWASP: CSV Injection](https://owasp.org/www-community/attacks/CSV_Injection)
