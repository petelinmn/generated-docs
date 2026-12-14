---
title: "Инъекции: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 02-injection
part: 1
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Инъекции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** основы SQL, [границы доверия](../01-security-basics/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Инъекция позволяет атакующему выполнить то, чего программист не писал: прочитать всю таблицу, войти без пароля, запустить команду на сервере. В OWASP Top 10:2025 это категория A05.

## SQL-инъекция

Примеры используют SQLite и пакет `Microsoft.Data.Sqlite`. `Query` — короткая обёртка, которая выполняет запрос и возвращает первый столбец:

```csharp
SqliteCommand Cmd(string q, (string, object)[] p) { var c = db.CreateCommand(); c.CommandText = q; foreach (var (n, v) in p) c.Parameters.AddWithValue(n, v); return c; }
List<string> Query(string q, params (string, object)[] p) { using var c = Cmd(q, p); using var r = c.ExecuteReader(); var l = new List<string>(); while (r.Read()) l.Add(r.GetString(0)); return l; }
```

В таблице `users` две строки: `alice` и `bob`. Запрос склеен из строк:

```csharp
var evil = "' OR 1=1 --";
var sql = $"SELECT name FROM users WHERE name = '{evil}' AND password = 'x'";
Console.WriteLine(sql);
Console.WriteLine(string.Join(",", Query(sql)));
```

```text
SELECT name FROM users WHERE name = '' OR 1=1 --' AND password = 'x'
alice,bob
```

Кавычка закрыла строку, `OR 1=1` сделало условие всегда истинным, `--` закомментировало проверку пароля. Через `UNION` можно достать и другие столбцы:

```csharp
var u = "x' UNION SELECT password FROM users --";
Console.WriteLine(string.Join(",", Query($"SELECT name FROM users WHERE name = '{u}'")));
```

```text
qwerty,s3cret
```

## Параметризованные запросы

```csharp
Console.WriteLine("param: " + string.Join(",", Query("SELECT name FROM users WHERE name = $n AND password = $p", ("$n", evil), ("$p", "x"))) + "|");
```

```text
param: |
```

Текст запроса и значения передаются раздельно. База ищет пользователя с именем `' OR 1=1 --` и не находит. Пароли здесь открытым текстом только ради краткости: настоящие пароли [хешируют](../../../cryptography/modules/04-password-storage/basics.ru.md).

## Внедрение команд

Оболочка понимает `&`, `;`, `|` и другие операторы. Пример для Windows:

```csharp
var host = "example.com & echo INJECTED";
string Run(ProcessStartInfo psi) { psi.RedirectStandardOutput = true; psi.RedirectStandardError = true; using var p = Process.Start(psi)!; var o = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd(); p.WaitForExit(); return o.Trim(); }
Console.WriteLine(Run(new ProcessStartInfo("cmd.exe", "/d /c echo pinging " + host) { RedirectStandardInput = true }));
```

```text
pinging example.com 
INJECTED
```

Без оболочки и с `ArgumentList` значение остаётся одним аргументом:

```csharp
var psi = new ProcessStartInfo("python");
psi.ArgumentList.Add("-c"); psi.ArgumentList.Add("import sys; print(sys.argv[1:])"); psi.ArgumentList.Add(host);
Console.WriteLine(Run(psi));
```

```text
['example.com & echo INJECTED']
```

В Python то же: передавай список и не включай `shell=True`.

```python
import subprocess, sys

arg = "x; echo INJECTED"
print(subprocess.run([sys.executable, "-c", "import sys; print(sys.argv[1:])", arg], capture_output=True, text=True).stdout.strip())
```

```text
['x; echo INJECTED']
```

## Ошибки новичка

- ❌ `$"... WHERE id = {id}"` в обычной строке SQL → ✅ параметр.
- ❌ Заменять кавычки вручную → ✅ параметр: правила экранирования зависят от СУБД и настроек.
- ❌ «Значение приходит из выпадающего списка» → ✅ запрос можно собрать вручную.
- ❌ `shell=True` ради удобства → ✅ список аргументов.

## Связанные материалы

- [psycopg](../../../postgresql/libraries/psycopg/overview.ru.md)
- [Go и базы данных](../../../golang/modules/13-databases/overview.ru.md)

## Источники

- [OWASP: SQL Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
- [OWASP: OS Command Injection Defense](https://cheatsheetseries.owasp.org/cheatsheets/OS_Command_Injection_Defense_Cheat_Sheet.html)
- [.NET: ProcessStartInfo.ArgumentList](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.processstartinfo.argumentlist)
- [Python: subprocess security](https://docs.python.org/3/library/subprocess.html#security-considerations)
