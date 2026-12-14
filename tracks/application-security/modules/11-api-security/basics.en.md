---
title: "API security: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# API security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP, REST, [access control](../05-access-control/basics.en.md) · **Time:** ~1.5 h

## Why it matters

A mobile app shows three profile fields, while the API returns twenty, including the password hash and the administrator flag. The attacker reads the response, not the screen.

## OWASP API Security Top 10 (2023)

| No. | Risk | Essence |
|---|---|---|
| API1 | Broken Object Level Authorization | someone else's object by identifier |
| API2 | Broken Authentication | weak identity check |
| API3 | Broken Object Property Level Authorization | reading or changing forbidden fields |
| API4 | Unrestricted Resource Consumption | no limits |
| API5 | Broken Function Level Authorization | access to others' functions |
| API6 | Unrestricted Access to Sensitive Business Flows | automating purchases, sign-ups |
| API7 | Server Side Request Forgery | [SSRF](../06-ssrf/overview.en.md) |
| API8 | Security Misconfiguration | wrong settings |
| API9 | Improper Inventory Management | forgotten versions and hosts |
| API10 | Unsafe Consumption of APIs | trusting third-party APIs |

## Only the needed fields

```python
user = {"id": 7, "name": "eve", "password_hash": "x", "is_admin": False}

def public_view(u):
    return {"id": u["id"], "name": u["name"]}

print(public_view(user))
```

```text
{'id': 7, 'name': 'eve'}
```

An explicit field list is safer than removing extras: a new field does not leak by itself.

## Authentication

An API usually accepts a token in the `Authorization` header. Verify the signature, issuer, audience and expiry. An API key identifies an application, not a user.

## Beginner mistakes

- ❌ Returning the database entity as is → ✅ a response DTO.
- ❌ Protecting `GET` but forgetting `DELETE` → ✅ permissions for every method.
- ❌ A key in the query string → ✅ in a header.

## Related materials

- [JWT in ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [OWASP API Security Top 10 2023](https://api-security.owasp.org/editions/2023/en/0x11-t10)
- [OWASP: REST Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
