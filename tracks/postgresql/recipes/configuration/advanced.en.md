---
title: "Safe configuration: production"
lang: en
track: postgresql
kind: recipe
doc: advanced
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Safe configuration: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Two roles: `migrator` owns the schema, `app` only works with data. Run as a superuser in the `learn` database; the passwords are for a lab.

```sql
CREATE ROLE migrator LOGIN PASSWORD 'm';
CREATE ROLE app LOGIN PASSWORD 'a' CONNECTION LIMIT 20;
CREATE SCHEMA s AUTHORIZATION migrator;
REVOKE ALL ON DATABASE learn FROM PUBLIC;
GRANT CONNECT ON DATABASE learn TO migrator, app;
GRANT USAGE ON SCHEMA s TO app;
ALTER DEFAULT PRIVILEGES FOR ROLE migrator IN SCHEMA s
    GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO app;
ALTER DEFAULT PRIVILEGES FOR ROLE migrator IN SCHEMA s
    GRANT USAGE, SELECT ON SEQUENCES TO app;
ALTER ROLE app SET search_path = s;
ALTER ROLE migrator SET search_path = s;
ALTER ROLE app SET statement_timeout = '5s';
```

Check: the application writes data but cannot change the schema.

```sql
SET ROLE migrator;
CREATE TABLE s.t (id serial PRIMARY KEY, v text);
RESET ROLE;
SET ROLE app;
INSERT INTO s.t (v) VALUES ('ok') RETURNING id;
DROP TABLE s.t;
CREATE TABLE s.x (i int);
RESET ROLE;
```

```text
 id
----
  1
ERROR:  must be owner of table t
ERROR:  permission denied for schema s
```

## Connection parameters

- `sslmode=verify-full` and a root certificate (`sslrootcert`).
- `connect_timeout` so you never wait forever.
- `application_name` to recognize the service in `pg_stat_activity`.
- `statement_timeout` and other timeouts on the role.

## Common mistakes

- ❌ `serial` without sequence rights → ✅ default privileges on `SEQUENCES`.
- ❌ Default privileges without `FOR ROLE` → ✅ they belong to whoever creates the objects.

## Sources

- [ALTER DEFAULT PRIVILEGES](https://www.postgresql.org/docs/17/sql-alterdefaultprivileges.html)
- [ALTER ROLE](https://www.postgresql.org/docs/17/sql-alterrole.html)
