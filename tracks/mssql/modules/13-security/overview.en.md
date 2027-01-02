---
title: "Security"
lang: en
track: mssql
kind: module
doc: overview
slug: 13-security
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Who may log in, what they may do and which rows and values they see.

## Key ideas

- A login is the server, a user the database.
- `DENY` beats `GRANT`.
- RLS filters rows.
- Masking is not protection.
- Parameters against injection.

## Minimal example

```sql
GRANT SELECT ON SCHEMA::sales TO reader;
```

## When to use and when not

- ✅ Always.
- ❌ Do not treat masking as encryption.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | logins, roles |
| [2. Advanced](advanced.en.md) | `DENY`, ownership chaining, RLS |
| [3. Expert](expert.en.md) | encryption and masking |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 13 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [basics](../01-mssql-basics/overview.en.md)
- Next: [operations](../14-operations/overview.en.md)
- Counterpart: [PostgreSQL: security](../../../postgresql/modules/13-security/overview.en.md)
- Application security: [Injection](../../../application-security/modules/02-injection/overview.en.md)
