---
title: "Safe configuration"
lang: en
track: postgresql
kind: recipe
doc: overview
slug: configuration
part: 3
levels: [1, 2, 3, 4]
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Safe configuration

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The application connects with its own least-privileged role, and connection settings and secrets come from outside.

## Key ideas

- No secrets in code.
- Separate migration and application roles.
- Default privileges for tables and sequences.
- `verify-full`, timeouts, `application_name`.

## Minimal example

```text
postgresql://app@db.example:5432/shop?sslmode=verify-full&connect_timeout=5
```

## When to use and when not

- ✅ Every application outside a disposable lab.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | connection string and environment |
| [2. Production](advanced.en.md) | roles and rights |
| [3. Scale](expert.en.md) | rotation, poolers, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql configuration level 5` |
| 6. Tests | not created yet — `/learn postgresql configuration level 6` |

## Related materials

- Prerequisites: [security](../../modules/13-security/overview.en.md)
- The same idea in other tracks: [security in system design](../../../system-design/modules/15-security-architecture/overview.en.md)
