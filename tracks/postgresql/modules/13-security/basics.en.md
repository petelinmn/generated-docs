---
title: "Security: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../01-postgresql-basics/basics.en.md), [DDL](../03-data-modeling-ddl/basics.en.md) · **Time:** ~2 h

## What this module is about

Copies of the data are ready ([module 12](../12-backups-and-recovery/basics.en.md)) but by default anyone who connects as a superuser can do everything: from reading other people's orders to dropping tables. In [module 03](../03-data-modeling-ddl/basics.en.md) objects were created without regard to who uses them. Now every user and application gets boundaries. By the end of the module the reader can:

- create roles and groups and grant privileges by level (schema, table);
- check privileges with `SET ROLE` without reconnecting;
- set privileges for future tables (`ALTER DEFAULT PRIVILEGES`);
- restrict rows with a row-level security (RLS) policy;
- pass values as parameters instead of concatenating SQL.

## The model: a building with passes

A **role** is a single entity for a user and a group. A **privilege** is a permission for an action on an object: `USAGE` on a schema, `SELECT` on a table. A pass is checked at every door: to enter an office one must pass both the entrance (schema) and the office itself (table). **Row-level security (RLS)** adds one more check: even with access to a table a role sees only the rows permitted by a **policy**.

```mermaid
flowchart LR
  U[alice] -->|member of| G[m13_read]
  G -->|USAGE| S[schema m13]
  G -->|SELECT| T[table orders]
  T -->|RLS policy by_tenant| R[only rows of her tenant]
```

## Why it matters

If an application connects as a superuser, any bug or SQL injection reaches everything. Least privilege: each role gets exactly what it needs.

Protection is layered: who may connect (`pg_hba.conf`), who they are (authentication), what they may do (privileges), which rows they see (RLS), and whether the channel is encrypted (TLS).

## Roles

In PostgreSQL both users and groups are roles. A role with `LOGIN` may connect; a group role is usually `NOLOGIN`. The passwords here are for a lab only. Run as a superuser.

```sql
CREATE DATABASE app;
\c app
CREATE ROLE app_read NOLOGIN;
CREATE ROLE alice LOGIN PASSWORD 'alice-pass';
GRANT app_read TO alice;

CREATE SCHEMA shop;
CREATE TABLE shop.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
INSERT INTO shop.orders VALUES (1, 'acme', 10), (2, 'globex', 20);
```

## Privileges at each level

Reading a table needs rights on both the schema and the table. `SET ROLE` lets you check without reconnecting:

```sql
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT USAGE ON SCHEMA shop TO app_read;
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT SELECT ON ALL TABLES IN SCHEMA shop TO app_read;
SET ROLE alice;
SELECT count(*) FROM shop.orders;
DELETE FROM shop.orders;
RESET ROLE;
```

```text
ERROR:  permission denied for schema shop
ERROR:  permission denied for table orders
 count
-------
     2
ERROR:  permission denied for table orders
```

## Future tables

`ALL TABLES` covers only existing ones. Set default privileges for new ones:

```sql
CREATE TABLE shop.later (id int);
SET ROLE alice; SELECT * FROM shop.later; RESET ROLE;

ALTER DEFAULT PRIVILEGES IN SCHEMA shop GRANT SELECT ON TABLES TO app_read;
CREATE TABLE shop.later2 (id int);
SET ROLE alice; SELECT count(*) FROM shop.later2; RESET ROLE;
```

```text
ERROR:  permission denied for table later
 count
-------
     0
```

`ALTER DEFAULT PRIVILEGES` affects objects created by **the role that ran the command** (or the one named in `FOR ROLE`).

Since version 15 `PUBLIC` has no `CREATE` right in the `public` schema.

## SQL injection

Never concatenate SQL from user input: pass values as parameters. Every driver supports this, for example [psycopg](../../overview.en.md#libraries-and-tools).

## A scenario: orders of two tenants

The script as a superuser creates the schema `m13`, the group `m13_read` and the user `m13_alice` and an orders table of three rows (tenants `acme` and `globex`). It shows the chain of denials when privileges are missing, privileges for future tables, an RLS policy by the value of the parameter `app.tenant` and the difference between a parameterized query and a concatenated string. All objects got the prefix `m13` and are removed at the end. The results were obtained on PostgreSQL 17.12:

`sec.sql`:

```sql
SET client_min_messages = warning;
CREATE SCHEMA m13;
CREATE ROLE m13_read NOLOGIN;
CREATE ROLE m13_alice LOGIN PASSWORD 'alice-pass';
GRANT m13_read TO m13_alice;

CREATE TABLE m13.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
INSERT INTO m13.orders VALUES (1, 'acme', 10), (2, 'globex', 20), (3, 'acme', 30);

-- 1. Privileges are checked level by level
SET ROLE m13_alice;
SELECT * FROM m13.orders;
RESET ROLE;

GRANT USAGE ON SCHEMA m13 TO m13_read;
SET ROLE m13_alice;
SELECT * FROM m13.orders;
RESET ROLE;

GRANT SELECT ON ALL TABLES IN SCHEMA m13 TO m13_read;
SET ROLE m13_alice;
SELECT count(*) FROM m13.orders;
DELETE FROM m13.orders;
RESET ROLE;

-- 2. A table created later is not covered
CREATE TABLE m13.later (id int);
SET ROLE m13_alice;
SELECT * FROM m13.later;
RESET ROLE;

ALTER DEFAULT PRIVILEGES IN SCHEMA m13 GRANT SELECT ON TABLES TO m13_read;
CREATE TABLE m13.later2 (id int);
SET ROLE m13_alice;
SELECT count(*) FROM m13.later2;
RESET ROLE;

-- 3. Row-level security: alice sees only her tenant
ALTER TABLE m13.orders ENABLE ROW LEVEL SECURITY;
CREATE POLICY by_tenant ON m13.orders FOR SELECT
    USING (tenant = current_setting('app.tenant', true));

SET ROLE m13_alice;
SELECT count(*) AS no_tenant_set FROM m13.orders;
SET app.tenant = 'acme';
SELECT id, tenant, total FROM m13.orders ORDER BY id;
RESET app.tenant;
RESET ROLE;

-- the owner (here a superuser) is not subject to the policy
SELECT count(*) AS superuser_sees FROM m13.orders;

-- 4. Parameters instead of string concatenation
PREPARE by_tenant_q (text) AS SELECT count(*) FROM m13.orders WHERE tenant = $1;
EXECUTE by_tenant_q('acme'' OR ''1''=''1');
SELECT count(*) AS concatenated FROM m13.orders WHERE tenant = 'acme' OR '1'='1';

DROP OWNED BY m13_read;
DROP SCHEMA m13 CASCADE;
DROP ROLE m13_alice;
DROP ROLE m13_read;
```

```text
SET client_min_messages = warning;
SET
CREATE SCHEMA m13;
CREATE SCHEMA
CREATE ROLE m13_read NOLOGIN;
CREATE ROLE
CREATE ROLE m13_alice LOGIN PASSWORD 'alice-pass';
CREATE ROLE
GRANT m13_read TO m13_alice;
GRANT ROLE
CREATE TABLE m13.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
CREATE TABLE
INSERT INTO m13.orders VALUES (1, 'acme', 10), (2, 'globex', 20), (3, 'acme', 30);
INSERT 0 3
-- 1. Privileges are checked level by level
SET ROLE m13_alice;
SET
SELECT * FROM m13.orders;
ERROR:  permission denied for schema m13
LINE 1: SELECT * FROM m13.orders;
                      ^
RESET ROLE;
RESET
GRANT USAGE ON SCHEMA m13 TO m13_read;
GRANT
SET ROLE m13_alice;
SET
SELECT * FROM m13.orders;
ERROR:  permission denied for table orders
RESET ROLE;
RESET
GRANT SELECT ON ALL TABLES IN SCHEMA m13 TO m13_read;
GRANT
SET ROLE m13_alice;
SET
SELECT count(*) FROM m13.orders;
 count 
-------
     3
(1 row)

DELETE FROM m13.orders;
ERROR:  permission denied for table orders
RESET ROLE;
RESET
-- 2. A table created later is not covered
CREATE TABLE m13.later (id int);
CREATE TABLE
SET ROLE m13_alice;
SET
SELECT * FROM m13.later;
ERROR:  permission denied for table later
RESET ROLE;
RESET
ALTER DEFAULT PRIVILEGES IN SCHEMA m13 GRANT SELECT ON TABLES TO m13_read;
ALTER DEFAULT PRIVILEGES
CREATE TABLE m13.later2 (id int);
CREATE TABLE
SET ROLE m13_alice;
SET
SELECT count(*) FROM m13.later2;
 count 
-------
     0
(1 row)

RESET ROLE;
RESET
-- 3. Row-level security: alice sees only her tenant
ALTER TABLE m13.orders ENABLE ROW LEVEL SECURITY;
ALTER TABLE
CREATE POLICY by_tenant ON m13.orders FOR SELECT
    USING (tenant = current_setting('app.tenant', true));
CREATE POLICY
SET ROLE m13_alice;
SET
SELECT count(*) AS no_tenant_set FROM m13.orders;
 no_tenant_set 
---------------
             0
(1 row)

SET app.tenant = 'acme';
SET
SELECT id, tenant, total FROM m13.orders ORDER BY id;
 id | tenant | total 
----+--------+-------
  1 | acme   |    10
  3 | acme   |    30
(2 rows)

RESET app.tenant;
RESET
RESET ROLE;
RESET
-- the owner (here a superuser) is not subject to the policy
SELECT count(*) AS superuser_sees FROM m13.orders;
 superuser_sees 
----------------
              3
(1 row)

-- 4. Parameters instead of string concatenation
PREPARE by_tenant_q (text) AS SELECT count(*) FROM m13.orders WHERE tenant = $1;
PREPARE
EXECUTE by_tenant_q('acme'' OR ''1''=''1');
 count 
-------
     0
(1 row)

SELECT count(*) AS concatenated FROM m13.orders WHERE tenant = 'acme' OR '1'='1';
 concatenated 
--------------
            3
(1 row)

DROP OWNED BY m13_read;
DROP OWNED
DROP SCHEMA m13 CASCADE;
DROP SCHEMA
DROP ROLE m13_alice;
DROP ROLE
DROP ROLE m13_read;
DROP ROLE
```

### Walkthrough

- Privileges are checked by level: first `permission denied for schema m13`, after `GRANT USAGE` — `permission denied for table orders`, after `GRANT SELECT` reading works (`count` is 3) while `DELETE` is still denied: only reading was granted.
- `GRANT … ON ALL TABLES` acts on existing tables: `later` is not available. After `ALTER DEFAULT PRIVILEGES` the new table `later2` can be read at once.
- With RLS enabled and the policy `by_tenant` the role `m13_alice` without `app.tenant` sees 0 rows (`current_setting(…, true)` returned `NULL`, the comparison is not true) and with `app.tenant = 'acme'` two rows of the tenant `acme`.
- A superuser bypasses the policy (`superuser_sees` is 3) as does the table owner until `FORCE ROW LEVEL SECURITY` is enabled for the table. An application must connect with a separate role.
- A parameterized query with the text `acme' OR '1'='1` looks for a tenant with such a name and finds 0 rows; a concatenated string turns the same value into part of the SQL and returns all 3 rows.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an application must read part of the tables | a separate role + `GRANT` on the needed objects | connecting as `postgres` |
| many users with identical privileges | a group role (`NOLOGIN`) and membership | privileges to each one by hand |
| tables are created often | `ALTER DEFAULT PRIVILEGES` | granting privileges after every `CREATE TABLE` |
| data of several customers in one table | RLS by the customer column | only a condition in the application query (a mistake is forgotten) |
| values come from a user | driver parameters | concatenating an SQL string |

Comparison with analogues: at the application level the same principle of least privilege is described in [application security](../../../application-security/overview.en.md) and user authentication in [infrastructure security](../../../infrastructure-security/overview.en.md). RLS replaces the tenant check in every query with one rule in the database but does not replace a separate application role.

## Try it yourself

1. Remove the second argument `true` from `current_setting('app.tenant', true)` and run a query as a role with no `app.tenant` set. What does the server return?
2. Grant `m13_read` `SELECT` on the table but not `USAGE` on the schema. Will `m13_alice` read the table?
3. Does `m13_alice` connect to the server if the role `m13_read` is declared `NOLOGIN`?

<details>
<summary>Answers</summary>

1. The error `unrecognized configuration parameter "app.tenant"` (checked by running): with `true` a missing parameter gives `NULL` and an empty result and without it a query error.
2. No: `permission denied for schema m13` as in the first step of the scenario. Privileges are needed on both levels.
3. Yes: `NOLOGIN` relates to the role `m13_read` itself and the login is determined by the `LOGIN` attribute of `m13_alice`. She gets the group privileges as its member.

</details>

## Beginner mistakes

- ❌ The application running as `postgres` → ✅ a dedicated role without extra rights.
- ❌ Granting directly to users → ✅ group roles.
- ❌ A password in code or the repository → ✅ environment variables, a secret store.

## Summary

- A role is both a user and a group; privileges are granted to group roles and users are included in groups.
- To read a table `USAGE` on the schema and `SELECT` on the table are needed; `SET ROLE` checks privileges without reconnecting.
- `GRANT … ON ALL TABLES` does not cover future tables: `ALTER DEFAULT PRIVILEGES` is set for them.
- RLS restricts rows by a policy but a superuser and the owner bypass it.
- Values are passed as parameters and not concatenated into SQL.

**Next:** security is part of operations: monitoring, maintenance and upgrades are covered in [module 14](../14-operations/basics.en.md).

## Related materials

- [Identity and security: system design](../../../system-design/modules/15-security-architecture/overview.en.md)
- [DDL](../03-data-modeling-ddl/overview.en.md)

## Sources

- [Database Roles](https://www.postgresql.org/docs/17/user-manag.html)
- [Privileges](https://www.postgresql.org/docs/17/ddl-priv.html)
