---
title: "Injection: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 02-injection
part: 1
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Injection: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

An interpreter receives one string, splits it into tokens and builds a tree. If input was added before parsing, it takes part in building the tree. With parameterization the tree is built from text with placeholders, and values are put into the finished tree and cannot add nodes to it.

```mermaid
flowchart LR
    A[Text with placeholders] --> P[Parse] --> T[Syntax tree] --> E[Execute]
    V[Values] --> E
```

## Reference

| Kind of injection | Interpreter | Main defence | CWE |
|---|---|---|---|
| SQL | database | parameters | CWE-89 |
| OS command | shell | no shell, argument list | CWE-78 |
| argument | the program itself | value format, end of options | CWE-88 |
| code | `eval`, scripts | do not execute input | CWE-94 |
| template | template engine | input only as data | CWE-1336 |
| expression | Expression Language | do not evaluate input | CWE-917 |
| XPath | XML queries | XPath variables | CWE-643 |
| LDAP | directory | escaping per RFC 4515 | CWE-90 |
| NoSQL | document database | check the value type | CWE-943 |
| markup | browser | [output encoding](../03-xss/basics.en.md) | CWE-79 |
| logs | log reader and analyzer | structured logging | CWE-117 |
| CSV formulas | spreadsheet | a prefix for dangerous cells | CWE-1236 |

### How SQL injection is detected

| Technique | Where the attacker gets data from |
|---|---|
| error-based | error messages |
| union-based | the query result |
| blind boolean | a difference between two responses |
| blind time-based | the response time |
| second order | input is stored and executed later |

So "we do not show errors" does not protect: blind techniques only need a difference in the response.

## Gotchas

### Second-order injection

A value is written safely and glued later:

```csharp
var stored = "x' OR role='admin";
Exec("INSERT INTO users(name,password,role) VALUES ($n,'p','user')", ("$n", stored));
var fromDb = Query("SELECT name FROM users WHERE id = 3")[0];
Console.WriteLine(string.Join(",", Query($"SELECT name FROM users WHERE name = '{fromDb}'")));
```

```text
alice
```

A query over "our own data" returned the administrator.

### Interpolation through a variable

The safety of `FromSql` depends on the argument type. Build the string in advance and pass it to `FromSqlRaw`, and the protection is gone:

```csharp
string q = $"SELECT * FROM Users WHERE Name = '{evil}'";
Console.WriteLine(db.Users.FromSqlRaw(q).AsEnumerable().Count());
Console.WriteLine(db.Users.Where(u => u.Name == evil).Count());
```

```text
2
0
```

### str.format reads object internals

```python
class Config: SECRET = "p@ss"
class Greeting:
    def __init__(self): self.name = "Bob"
    def check(self): pass
tmpl = "Hello {u.check.__globals__[Config].SECRET}"
print(tmpl.format(u=Greeting()))
```

```text
Hello p@ss
```

If a user supplies the format string, they walk the attributes. For user templates there is `string.Template`, which only knows names.

### t-strings do not protect by themselves

In Python 3.14 a t-string hands over the parts and the values separately. It is made safe only by a function that puts placeholders:

```python
from string.templatelib import Interpolation

def sql(t):
    q, p = [], []
    for part in t:
        if isinstance(part, Interpolation): q.append("?"); p.append(part.value)
        else: q.append(part)
    return "".join(q), p

evil = "' OR 1=1 --"
q, p = sql(t"SELECT name FROM users WHERE name = {evil}")
print(q, p)
```

```text
SELECT name FROM users WHERE name = ? ["' OR 1=1 --"]
```

### An object arrived instead of a string

```python
import json

body = json.loads('{"name": {"$ne": null}}'); print(type(body["name"]).__name__, body["name"])
```

```text
dict {'$ne': None}
```

Passed straight into a document database filter, such a value becomes an operator. Check the type.

### A program name without a path

Windows looks for an executable in the program's own folder first and only then in the system folders. `Process.Start("cmd.exe")` starts someone else's `cmd.exe` placed next to the application. When this matters, give the full path, for example from `Environment.SystemDirectory`.

## Trade-offs and alternatives

- Parameters are almost free and help plan reuse; there are exceptions with very skewed data, solved by the database's own means, not by gluing.
- Dynamic SQL is sometimes needed: a query builder with an allowlist is better than manual gluing.
- A WAF cuts off part of mass attacks but does not replace fixing the code.
- Instead of an external program there is often a library: it removes both the shell and argument parsing.

## Interview questions

**1. What is injection in one sentence?**

<details><summary>Answer</summary>

Data is interpreted as a part of a command.

</details>

**2. Why is parameterization more reliable than escaping?**

<details><summary>Answer</summary>

Values do not take part in parsing the command. Escaping depends on the context and the interpreter's rules and is easy to apply wrongly.

</details>

**3. Can a table name be passed as a parameter?**

<details><summary>Answer</summary>

No. An allowlist is needed.

</details>

**4. Does an ORM guarantee protection?**

<details><summary>Answer</summary>

No: raw SQL and dynamic expressions remain vulnerable.

</details>

**5. What is second-order injection?**

<details><summary>Answer</summary>

A malicious value is stored first and executed when it is used later.

</details>

**6. Is there injection if errors and data are not visible in the response?**

<details><summary>Answer</summary>

Yes: blind injection uses differences in responses or timing.

</details>

**7. How does argument injection differ from command injection?**

<details><summary>Answer</summary>

It needs no shell: the program takes the value for one of its options.

</details>

**8. Is `shlex.quote` enough on Windows?**

<details><summary>Answer</summary>

No: it is designed for POSIX shells. Better not to use a shell at all.

</details>

**9. What is SSTI and why is it dangerous?**

<details><summary>Answer</summary>

Input is executed as a template on the server; this often leads to code execution.

</details>

**10. How to protect when a user needs their own filters?**

<details><summary>Answer</summary>

Parse them into your own structure with allowed fields and operators and build a parameterized query from it.

</details>

**11. Do minimal database rights help?**

<details><summary>Answer</summary>

They do not remove injection but limit the damage.

</details>

## Cheat sheet

| What is inserted | How |
|---|---|
| a value in SQL | a parameter |
| a column name, a direction | an allowlist |
| a LIKE substring | a parameter and `ESCAPE` |
| a program argument | a list, a format, end of options |
| a template variable | data, not template text |
| a string into a log | a field of a structured log |

## Related materials

- [Roles and privileges in PostgreSQL](../../../postgresql/modules/13-security/overview.en.md)
- [CI security: script injection](../../../cicd/modules/14-pipeline-security/overview.en.md)

## Sources

- [OWASP Top 10:2025: A05 Injection](https://top10.owasp.org/2025/A05_2025-Injection)
- [OWASP: Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Injection_Prevention_Cheat_Sheet.html)
- [Python: string.templatelib](https://docs.python.org/3/library/string.templatelib.html)
- [Windows: CreateProcessW](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-createprocessw)
