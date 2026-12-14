---
title: "Инъекции: продвинутая теория"
lang: ru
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

# Инъекции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## То, что нельзя передать параметром

Параметр — это значение. Имя столбца им не станет:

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

Сортировка по параметру сортирует по константе, и порядок не меняется. Для имён и направлений нужен разрешающий список, который переводит ввод в заранее написанный текст:

```csharp
var columns = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){ ["name"]="name", ["id"]="id" };
Console.WriteLine(columns.GetValueOrDefault("password", "id"));
```

```text
id
```

## LIKE

Параметр защищает от инъекции, но `%` и `_` остаются знаками шаблона:

```csharp
Console.WriteLine(string.Join(",", Query("SELECT name FROM users WHERE name LIKE $p || '%'", ("$p", "%"))));
var esc = "%".Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
Console.WriteLine("[" + string.Join(",", Query(@"SELECT name FROM users WHERE name LIKE $p || '%' ESCAPE '\'", ("$p", esc))) + "]");
```

```text
alice,bob
[]
```

## Список в IN

Генерируй по параметру на элемент и ограничивай длину списка:

```csharp
var ids = new[] { 1, 2 };
var names = ids.Select((_, i) => "$p" + i).ToArray();
Console.WriteLine($"SELECT name FROM users WHERE id IN ({string.Join(",", names)})");
```

```text
SELECT name FROM users WHERE id IN ($p0,$p1)
```

## ORM не даёт гарантии

LINQ-запросы EF Core параметризуются. В сыром SQL всё зависит от метода. В таблице две строки, `evil` — это `' OR 1=1 --`:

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

`FromSql` и `SqlQuery` получают `FormattableString`, и подстановки становятся параметрами. `FromSqlRaw` получает готовую строку; анализатор предупреждает об этом (EF1002). Безопасен он только с плейсхолдерами `{0}`.

## Внедрение аргументов

Оболочки нет, но программа сама разбирает аргументы, и значение с дефисом становится опцией:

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

Git создал файл по «имени ветки». Защита: разрешающий формат значения (первый символ не `-`) и разделитель конца опций, если программа его поддерживает (`--end-of-options` у git, `--` у многих утилит).

## Шаблоны и код

Ввод пользователя — это данные для шаблона, а не сам шаблон:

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

В первом случае шаблон из ввода добрался до модуля `os` (SSTI). Во втором ввод остался текстом. Песочница снижает риск, но не делает чужие шаблоны безопасными.

То же с `eval`; для литералов есть `ast.literal_eval`:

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

`ast.literal_eval` не выполняет код, но документация предупреждает: на специально подобранном вводе он может исчерпать память или стек.

## Логи и CSV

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

Перевод строки подделал запись. Помогают структурированные логи и экранирование. Похожая проблема у CSV: ячейку, начинающуюся с `=`, `+`, `-` или `@`, табличный редактор может выполнить как формулу.

## Лучшие практики

- Используй безопасный интерфейс, а не экранирование.
- Давай учётной записи базы минимум прав.
- Включай предупреждения анализаторов (CA2100, EF1002) и не подавляй их без причины.
- Не показывай клиенту текст ошибки базы.

## Частые ошибки

- ❌ Хранимая процедура как защита, хотя внутри она склеивает SQL → ✅ параметры и внутри.
- ❌ Доверять значениям из своей базы → ✅ параметризуй и их.
- ❌ Искать в запросе слово `DROP` → ✅ не склеивать.

## Сравнение с другими треками

[XSS](../03-xss/basics.ru.md) — та же ошибка, где исполнитель — браузер. [Prompt injection](../../../llm/modules/16-security/overview.ru.md) похожа, но у языковой модели нет надёжного аналога параметров.

## Связанные материалы

- [Программирование в SQL Server](../../../mssql/modules/07-programmability/overview.ru.md)
- [Агент с инструментами](../../../llm/recipes/agent-with-tools/overview.ru.md)

## Источники

- [EF Core: SQL queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Jinja: sandbox](https://jinja.palletsprojects.com/en/stable/sandbox/)
- [Python: ast.literal_eval](https://docs.python.org/3/library/ast.html#ast.literal_eval)
- [OWASP: CSV Injection](https://owasp.org/www-community/attacks/CSV_Injection)
