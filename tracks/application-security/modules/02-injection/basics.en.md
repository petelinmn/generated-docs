---
title: "Injection: basics"
lang: en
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

# Injection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** SQL basics, [trust boundaries](../01-security-basics/basics.en.md) · **Time:** ~1.5 h

## Why it matters

Injection lets an attacker execute what the programmer never wrote: read a whole table, log in without a password, run a command on the server. In the OWASP Top 10:2025 it is category A05.

## SQL injection

The examples use SQLite and the `Microsoft.Data.Sqlite` package. `Query` is a short wrapper that runs a query and returns the first column:

```csharp
SqliteCommand Cmd(string q, (string, object)[] p) { var c = db.CreateCommand(); c.CommandText = q; foreach (var (n, v) in p) c.Parameters.AddWithValue(n, v); return c; }
List<string> Query(string q, params (string, object)[] p) { using var c = Cmd(q, p); using var r = c.ExecuteReader(); var l = new List<string>(); while (r.Read()) l.Add(r.GetString(0)); return l; }
```

The `users` table has two rows: `alice` and `bob`. The query is glued from strings:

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

The quote closed the string, `OR 1=1` made the condition always true, `--` commented out the password check. `UNION` can fetch other columns as well:

```csharp
var u = "x' UNION SELECT password FROM users --";
Console.WriteLine(string.Join(",", Query($"SELECT name FROM users WHERE name = '{u}'")));
```

```text
qwerty,s3cret
```

## Parameterized queries

```csharp
Console.WriteLine("param: " + string.Join(",", Query("SELECT name FROM users WHERE name = $n AND password = $p", ("$n", evil), ("$p", "x"))) + "|");
```

```text
param: |
```

The query text and the values are sent separately. The database looks for a user named `' OR 1=1 --` and finds none. Passwords are in plain text here only for brevity: real passwords are [hashed](../../../cryptography/modules/04-password-storage/basics.en.md).

## Command injection

A shell understands `&`, `;`, `|` and other operators. An example for Windows:

```csharp
var host = "example.com & echo INJECTED";
string Run(ProcessStartInfo psi) { psi.RedirectStandardOutput = true; psi.RedirectStandardError = true; using var p = Process.Start(psi)!; var o = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd(); p.WaitForExit(); return o.Trim(); }
Console.WriteLine(Run(new ProcessStartInfo("cmd.exe", "/d /c echo pinging " + host) { RedirectStandardInput = true }));
```

```text
pinging example.com 
INJECTED
```

Without a shell and with `ArgumentList` the value stays a single argument:

```csharp
var psi = new ProcessStartInfo("python");
psi.ArgumentList.Add("-c"); psi.ArgumentList.Add("import sys; print(sys.argv[1:])"); psi.ArgumentList.Add(host);
Console.WriteLine(Run(psi));
```

```text
['example.com & echo INJECTED']
```

The same in Python: pass a list and do not enable `shell=True`.

```python
import subprocess, sys

arg = "x; echo INJECTED"
print(subprocess.run([sys.executable, "-c", "import sys; print(sys.argv[1:])", arg], capture_output=True, text=True).stdout.strip())
```

```text
['x; echo INJECTED']
```

## Beginner mistakes

- ❌ `$"... WHERE id = {id}"` in an ordinary SQL string → ✅ a parameter.
- ❌ Replacing quotes by hand → ✅ a parameter: escaping rules depend on the database and its settings.
- ❌ "The value comes from a drop-down list" → ✅ a request can be built by hand.
- ❌ `shell=True` for convenience → ✅ a list of arguments.

## Related materials

- [psycopg](../../../postgresql/libraries/psycopg/overview.en.md)
- [Go and databases](../../../golang/modules/13-databases/overview.en.md)

## Sources

- [OWASP: SQL Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
- [OWASP: OS Command Injection Defense](https://cheatsheetseries.owasp.org/cheatsheets/OS_Command_Injection_Defense_Cheat_Sheet.html)
- [.NET: ProcessStartInfo.ArgumentList](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.processstartinfo.argumentlist)
- [Python: subprocess security](https://docs.python.org/3/library/subprocess.html#security-considerations)
