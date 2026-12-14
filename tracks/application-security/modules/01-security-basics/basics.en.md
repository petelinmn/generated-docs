---
title: "Security basics and threat modelling: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Security basics and threat modelling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** programming in C# or Python · **Time:** ~1.5 h

## Why it matters

Ordinary testing checks that a program does what it should. Security checks that it does nothing else, even when a user tries hard.

## Terms

| Term | Meaning | Example |
|---|---|---|
| asset | something of value | a customer database, money in an account |
| threat | what can happen to an asset | the database is stolen |
| vulnerability | a weak spot through which a threat happens | an SQL query glued from strings |
| exploit | a way to use a vulnerability | the string `' OR 1=1 --` |
| risk | likelihood and damage together | high: the login form is open to everyone |
| mitigation | what lowers the risk | a parameterized query |

The properties being protected: confidentiality, integrity and availability (CIA).

## Trust boundaries and attack surface

A trust boundary is a place where data passes from a less trusted part to a more trusted one: browser → server, someone's API → your service, file → parser. Everything that crosses the boundary must be checked on the receiving side. A check in the browser is a convenience, not a defence: a request can be sent without a browser.

```mermaid
flowchart LR
    U[Browser] -->|trust boundary| A[Web API]
    A --> D[(Database)]
    P[Partner API] -->|trust boundary| A
```

The attack surface is all the entry points: API endpoints, forms, file uploads, queues, headers. The fewer there are, the easier the defence.

## STRIDE: what can go wrong

| Letter | Threat | Violates | Example | Mitigation |
|---|---|---|---|---|
| S | spoofing | authenticity | someone else's token | strong authentication |
| T | tampering | integrity | a changed price in a request | server-side check, signature |
| R | repudiation | non-repudiation | "I did not send that money" | audit log |
| I | information disclosure | confidentiality | a stack trace in a response | generic error messages |
| D | denial of service | availability | a million heavy requests | limits and timeouts |
| E | elevation of privilege | authorization | a user became an admin | a permission check on every action |

## Input validation

An allowlist describes what is permitted. A denylist enumerates the bad and always forgets something.

```csharp
var userName = new Regex(@"\A[a-z0-9_]{3,20}\z");
foreach (var s in new[] { "alice_01", "bob", "a", "Robert'); DROP--", "admin\n" })
    Console.WriteLine($"{JsonSerializer.Serialize(s)} -> {userName.IsMatch(s)}");
```

```text
"alice_01" -> True
"bob" -> True
"a" -> False
"Robert'); DROP--" -> False
"admin\n" -> False
```

Check type, length, range, format and meaning: the end date is not before the start date, the quantity is greater than zero. Input validation shrinks the attack surface but does not replace [protection against injection](../02-injection/basics.en.md): the name `O'Brien` is valid and contains a quote.

## Defence principles

- **Least privilege:** an application does not need a database administrator.
- **Defense in depth:** several independent layers.
- **Secure by default:** a new endpoint is closed until it is opened.
- **Fail closed:** could not check — deny.
- **Simplicity:** what is hard to explain is hard to defend.

```csharp
bool Check(string u) => u == "alice" ? true : throw new TimeoutException();
bool Open(string u){ var allowed = true; try { allowed = Check(u); } catch (TimeoutException) { } return allowed; }
bool Closed(string u){ try { return Check(u); } catch (TimeoutException) { return false; } }
Console.WriteLine($"fail-open: {Open("mallory")}, fail-closed: {Closed("mallory")}");
```

```text
fail-open: True, fail-closed: False
```

## Beginner mistakes

- ❌ "It is an internal service, no need to check" → ✅ internal services get broken into too.
- ❌ Checking only in the UI → ✅ check on the server.
- ❌ A hidden address or an unknown algorithm as a defence → ✅ assume the attacker knows how the system works.
- ❌ A variable `allowed = true` before the check → ✅ denied by default.

## Related materials

- [Cryptography basics](../../../cryptography/modules/01-crypto-basics/basics.en.md): Kerckhoffs's principle and randomness
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)

## Sources

- [OWASP: Input Validation Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Input_Validation_Cheat_Sheet.html)
- [Microsoft: STRIDE threats](https://learn.microsoft.com/en-us/azure/security/develop/threat-modeling-tool-threats)
