---
title: "Security basics and threat modelling: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Security basics and threat modelling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Threat modelling step by step

Four questions: what are we building, what can go wrong, what are we doing about it, is that enough.

1. Draw the data flow: actors, processes, stores, arrows.
2. Mark the trust boundaries.
3. Go through STRIDE for every arrow and store.
4. Rate the risk and choose: eliminate, reduce, transfer or accept.
5. Create tasks and check the mitigations with tests.

An example for password reset:

| Threat | Mitigation |
|---|---|
| S: guessing the reset code | a long random token, a limit on attempts |
| T: a changed address in the link | the site address comes from settings, not from the `Host` header |
| R: "I did not change the password" | a log entry and an e-mail to the owner |
| I: the response shows whether an account exists | the same response in both cases |
| D: a thousand e-mails to someone's mailbox | a limit per address and per IP |
| E: a token works for another account | the token is bound to a user and single-use |

## Risk rating

A simple "likelihood × damage" matrix is enough. For other people's vulnerabilities there is CVSS, a FIRST standard with a score from 0 to 10. CVSS describes the severity of a vulnerability, not the risk for your particular system: consider whether the weak spot is reachable from outside.

| What | What it is | Example |
|---|---|---|
| CWE | a type of weakness | CWE-89, SQL injection |
| CVE | a specific vulnerability in a specific product | an entry like `CVE-year-number` |
| CVSS | a severity score | 0.0–10.0 |

## Input validation gotchas

The example in [basics](basics.en.md) uses `\A` and `\z`. The anchor `$` also matches before a trailing newline:

```csharp
Console.WriteLine(Regex.IsMatch("admin\n", "^[a-z]+$"));
Console.WriteLine(Regex.IsMatch("admin\n", @"\A[a-z]+\z"));
```

```text
True
False
```

`\d` means any Unicode digit, not only `0`–`9`:

```csharp
Console.WriteLine(Regex.IsMatch("١٢٣", @"\A\d+\z"));
Console.WriteLine(int.TryParse("١٢٣", out _));
Console.WriteLine(Regex.IsMatch("١٢٣", @"\A[0-9]+\z"));
```

```text
True
False
False
```

Python behaves the same with `$` and `\d`, but `int()` accepts such digits too:

```python
import re

print(bool(re.match(r"^[a-z]+$", "admin\n")), bool(re.fullmatch(r"[a-z]+", "admin\n")))
print(bool(re.fullmatch(r"\d+", "١٢٣")), int("١٢٣"), bool(re.fullmatch(r"[0-9]+", "١٢٣")))
print(int(" +1_000\n"))
```

```text
True False
True 123 False
1000
```

## Regular expressions and denial of service

Nested repetitions make a backtracking engine try exponentially many variants (ReDoS). In .NET set a timeout or `RegexOptions.NonBacktracking`:

```csharp
try { new Regex(@"\A(a+)+\z", RegexOptions.None, TimeSpan.FromMilliseconds(200)).IsMatch(new string('a', 40) + "!"); }
catch (RegexMatchTimeoutException) { Console.WriteLine("RegexMatchTimeoutException"); }
Console.WriteLine(new Regex(@"\A(a+)+\z", RegexOptions.NonBacktracking).IsMatch(new string('a', 40) + "!"));
```

```text
RegexMatchTimeoutException
False
```

## Mass assignment

If a request is bound straight to an entity, a client also fills the fields that are not in the form:

```csharp
var o = new JsonSerializerOptions(JsonSerializerDefaults.Web);
Console.WriteLine(JsonSerializer.Deserialize<User>("""{"name":"Eve","isAdmin":true}""", o));
Console.WriteLine(JsonSerializer.Deserialize<UpdateProfile>("""{"name":"Eve","isAdmin":true}""", o));

record User(string Name, bool IsAdmin);
record UpdateProfile(string Name);
```

```text
User { Name = Eve, IsAdmin = True }
UpdateProfile { Name = Eve }
```

Accept a separate request type with only the allowed fields. `UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow` additionally rejects extra fields with a `JsonException`.

## Best practices

- Parse input into a typed value once at the boundary and work with that value afterwards.
- Set limits on everything: body size, string length, number of items, time.
- Write tests for the forbidden cases, not only for the allowed ones.
- Return a generic message to the client, write the details to the log.

## Common mistakes

- ❌ A threat model once at the start → ✅ update it when data flows change.
- ❌ "Cleaning" input by cutting out dangerous words → ✅ reject invalid input and encode output.
- ❌ A `catch` that carries on after a failed check → ✅ deny.

## Related materials

- [Rate limiting](../../../csharp/recipes/rate-limiting/overview.en.md)
- [Injection](../02-injection/overview.en.md)

## Sources

- [OWASP: Threat Modeling Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Threat_Modeling_Cheat_Sheet.html)
- [.NET: Best practices for regular expressions](https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-regex)
- [FIRST: CVSS](https://www.first.org/cvss/)
