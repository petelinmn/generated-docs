---
title: "Safe configuration: scale and edge cases"
lang: en
track: postgresql
kind: recipe
doc: expert
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Safe configuration: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Precedence of sources

Parameters in the connection string win over environment variables. Instead of `PGPASSWORD` you can use the password file `~/.pgpass` (mode `0600` on Unix) or the service file `pg_service.conf`.

## Secret rotation

To change a password without downtime, keep two `LOGIN` roles that are both members of a role holding the rights: switch the application to the second, then change the first one's password. Changing a password does not drop existing connections.

## Poolers

An external pooler in transaction mode keeps no session state: `SET`, temporary tables and session advisory locks behave unexpectedly. Role settings (`ALTER ROLE ... SET`) apply when a server connection is opened.

## Several hosts

libpq accepts a list: `host=a,b port=5432,5432 target_session_attrs=read-write` makes the client find a node that accepts writes. It does not replace [failover](../../modules/11-replication/overview.en.md).

## Parsing a string

```python
from psycopg import conninfo

print(conninfo.conninfo_to_dict(
    "postgresql://app:p%40ss@db.example:5432/shop?sslmode=verify-full&connect_timeout=5"))
```

```text
{'user': 'app', 'password': 'p@ss', 'connect_timeout': '5', 'dbname': 'shop', 'host': 'db.example', 'port': '5432', 'sslmode': 'verify-full'}
```

That dictionary contains the password: do not log it.

## Role settings and SET ROLE

`ALTER ROLE ... SET` applies when logging in as that role, not when switching to it:

```sql
ALTER ROLE app SET statement_timeout = '5s';
SET ROLE app;
SHOW statement_timeout;   -- 0
```

```text
$ psql -U app -c 'SHOW statement_timeout'
 5s
```

Connections that are already open do not get the new value either: the pool has to be recreated. A setting should be checked under the application role itself and in a new connection.

## Interview questions

**1. Where do you keep the password?**

<details><summary>Answer</summary>

In a secret store or the environment, not in the repository.

</details>

**2. Why separate roles for migrations and the application?**

<details><summary>Answer</summary>

A compromised application cannot alter or drop the schema.

</details>

**3. Trick: after a password change, do old connections drop?**

<details><summary>Answer</summary>

No, the password is checked on connect.

</details>

**4. What does `application_name` give?**

<details><summary>Answer</summary>

Identification of sessions in views and logs.

</details>

## Code review checklist

- The password comes from the environment or a secret store and is not logged with the connection string.
- `sslmode=verify-full` is set for a remote server.
- `connect_timeout`, `application_name` and role-level timeouts are set.
- The application role is separate from the migration role.
- The pool size of all instances fits into the connection limit.

## Related materials

- [Operations](../../modules/14-operations/overview.en.md)
- [Security in system design](../../../system-design/modules/15-security-architecture/overview.en.md)

## Sources

- [The Password File](https://www.postgresql.org/docs/17/libpq-pgpass.html)
- [The Connection Service File](https://www.postgresql.org/docs/17/libpq-pgservice.html)
- [Connection Strings](https://www.postgresql.org/docs/17/libpq-connect.html)
