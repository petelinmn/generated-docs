---
title: "Safe configuration: the minimal solution"
lang: en
track: postgresql
kind: recipe
doc: basics
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Safe configuration: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [security](../../modules/13-security/basics.en.md) · **Time:** ~1 h

An application needs two things: its own role without extra rights and a connection string that is not in the code.

## The connection string

There are two equivalent forms: a URI and `key=value` pairs. Special characters in a URI are percent-encoded (`@` → `%40`).

```text
postgresql://app:p%40ss@db.example:5432/shop?sslmode=verify-full&connect_timeout=5
host=db.example port=5432 dbname=shop user=app sslmode=verify-full
```

## Environment variables

libpq and [psycopg](../../libraries/psycopg/overview.en.md) read `PGHOST`, `PGPORT`, `PGDATABASE`, `PGUSER`, `PGPASSWORD`, `PGSSLMODE`, so the code can be:

```python
import psycopg

with psycopg.connect() as conn:   # everything comes from PG* variables
    print(conn.execute("SELECT current_user").fetchone())
```

## Beginner mistakes

- ❌ A password in the repository → ✅ a secret store or a `.env` listed in `.gitignore`.
- ❌ The application as a superuser → ✅ a separate role.

## Related materials

- [Security](../../modules/13-security/overview.en.md)

## Sources

- [Connection Strings](https://www.postgresql.org/docs/17/libpq-connect.html)
- [Environment Variables](https://www.postgresql.org/docs/17/libpq-envars.html)
