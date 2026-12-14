---
title: "Security basics and threat modelling"
lang: en
track: application-security
kind: module
doc: overview
slug: 01-security-basics
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Security basics and threat modelling

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Security starts with the question "what can go wrong, and who would want it to". A threat model answers it before the code is written: what we protect, where the program accepts other people's data and what happens if that data is hostile. Then a few principles do the work: check at the boundary, allow only what is known, give the minimum of rights and refuse on error.

## Key ideas

- Any data from outside a trust boundary is hostile until it is checked.
- A threat model is assets, data flows, trust boundaries, threats and mitigations.
- STRIDE helps not to miss a category of threats.
- An allowlist is more reliable than a denylist.
- Input validation does not replace protection on output: query parameters and encoding.
- An error in a check must deny access (fail closed).
- Defence is built in layers: one layer will fail some day.

## Minimal example

```csharp
var userName = new Regex(@"\A[a-z0-9_]{3,20}\z");
Console.WriteLine(userName.IsMatch("alice_01"));               // True
Console.WriteLine(userName.IsMatch("Robert'); DROP--"));       // False
Console.WriteLine(userName.IsMatch("admin\n"));                // False
```

## When to use and when not

- ✅ A threat model for a new feature that takes data, money or rights.
- ✅ Revisiting the model for a new integration or a new trust boundary.
- ❌ A long document that nobody will update: one diagram and a table are better.
- ❌ Input validation as the only defence against injection.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | terms, trust boundaries, STRIDE, input validation, principles |
| [2. Advanced](advanced.en.md) | threat modelling step by step, risk rating, validation gotchas |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn application-security 01-security-basics level 5` |
| 6. Tests | not generated yet — `/learn application-security 01-security-basics level 6` |

## Related materials

- Next: [02 · Injection](../02-injection/overview.en.md)
- [Cryptography basics and threat model](../../../cryptography/modules/01-crypto-basics/overview.en.md)
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)
- ASP.NET Core: [Authentication](../../../aspnet-core/modules/09-authentication/overview.en.md)
