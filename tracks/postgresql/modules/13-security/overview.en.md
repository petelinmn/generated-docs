---
title: "Security"
lang: en
track: postgresql
kind: module
doc: overview
slug: 13-security
part: 3
levels: [1, 2, 3, 4]
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

PostgreSQL security is layered: connection, authentication, role privileges, row-level security and channel encryption.

## Key ideas

- Users and groups are roles.
- You need rights on both the schema and the object; future objects need default privileges.
- RLS without policies denies everything; superusers bypass it.
- Views and `SECURITY DEFINER` act with the owner's rights.
- Pass values as parameters.
- `scram-sha-256` and `sslmode=verify-full`.

## Minimal example

```sql
CREATE ROLE reader NOLOGIN;
GRANT USAGE ON SCHEMA public TO reader;
GRANT SELECT ON ALL TABLES IN SCHEMA public TO reader;
```

## When to use and when not

- ✅ Least privilege, always.
- ✅ RLS for multi-tenant data, as an extra layer.
- ❌ Session-setting RLS against a client that writes its own SQL.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | roles, privileges, default privileges |
| [2. Advanced](advanced.en.md) | RLS, views, `SECURITY DEFINER`, injection, TLS |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql 13-security level 5` |
| 6. Tests | not created yet — `/learn postgresql 13-security level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [01 · Basics](../01-postgresql-basics/overview.en.md), [07 · Views and functions](../07-views-functions/overview.en.md)
- Next: the following module of the [PostgreSQL roadmap](../../overview.en.md)
- The same idea in other tracks: [security in system design](../../../system-design/modules/15-security-architecture/overview.en.md)
- [Recipe: safe configuration](../../recipes/configuration/overview.en.md)
- [MSSQL: security](../../../mssql/modules/13-security/overview.en.md)
- Encryption theory: [symmetric encryption](../../../cryptography/modules/03-symmetric-encryption/overview.en.md)
- Access and operations in ClickHouse: [Operations and security](../../../clickhouse/modules/12-operations-and-security/overview.en.md)
- Application security: [Injection](../../../application-security/modules/02-injection/overview.en.md)
- [Oracle: security](../../../oracle/modules/14-security/overview.en.md)
