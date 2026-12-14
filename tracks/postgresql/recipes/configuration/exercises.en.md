---
title: "Exercises: configuration"
lang: en
track: postgresql
kind: recipe
doc: exercises
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: configuration

🌐 [Русский](exercises.ru.md) · **English**

> The roles of [the production solution](advanced.en.md) already exist.

## 1. 🟢 Who am I?

**Task:** show the current user, search path and statement timeout of the session.

<details><summary>Hint</summary>

`current_setting`.

</details>

<details><summary>Solution</summary>

```sql
SELECT current_user, current_setting('search_path'), current_setting('statement_timeout');
```

Connect as `app` over the network: `SET ROLE` does not apply role settings.

</details>

## 2. 🟡 A read-only role

**Task:** add `reporting` with read access to all current and future tables of schema `s`.

<details><summary>Hint</summary>

`GRANT` plus default privileges for `migrator`.

</details>

<details><summary>Solution</summary>

```sql
CREATE ROLE reporting LOGIN PASSWORD 'r';
GRANT CONNECT ON DATABASE learn TO reporting;
GRANT USAGE ON SCHEMA s TO reporting;
GRANT SELECT ON ALL TABLES IN SCHEMA s TO reporting;
ALTER DEFAULT PRIVILEGES FOR ROLE migrator IN SCHEMA s GRANT SELECT ON TABLES TO reporting;
```

The password `r` is for a lab only.

</details>

## 3. 🔴 Rights for rotation

**Task:** make two login roles that get their rights through a shared role.

<details><summary>Hint</summary>

A `NOLOGIN` group role.

</details>

<details><summary>Solution</summary>

```sql
CREATE ROLE app_rights NOLOGIN;
GRANT USAGE ON SCHEMA s TO app_rights;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA s TO app_rights;
CREATE ROLE app_blue LOGIN PASSWORD 'b' IN ROLE app_rights;
CREATE ROLE app_green LOGIN PASSWORD 'g' IN ROLE app_rights;
```

Settings such as `search_path` are set on each login role: they are not inherited through membership.

</details>
