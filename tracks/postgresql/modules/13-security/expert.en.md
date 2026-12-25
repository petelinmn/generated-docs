---
title: "Security: expert"
lang: en
track: postgresql
kind: module
doc: expert
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Checks run in order: a `pg_hba.conf` line → authentication → `CONNECT` on the database → `USAGE` on the schema → the object privilege → RLS policies. Object rights are an access control list (ACL): in `\dp`, `app_read=r/postgres` means "`app_read` got `r` from `postgres`".

## Reference

### Privileges

| ACL letter | Privilege | Objects |
|---|---|---|
| `r` / `a` / `w` / `d` | SELECT / INSERT / UPDATE / DELETE | tables |
| `D` / `x` / `t` / `m` | TRUNCATE / REFERENCES / TRIGGER / MAINTAIN (17) | tables |
| `U` / `C` | USAGE / CREATE | schemas and others |
| `c` / `T` | CONNECT / TEMPORARY | databases |
| `X` | EXECUTE | functions |

There are column privileges: `GRANT SELECT (id) ON t TO r`. `WITH GRANT OPTION` lets the grantee pass a right on.

### Role attributes

`LOGIN`, `SUPERUSER`, `CREATEDB`, `CREATEROLE`, `REPLICATION`, `BYPASSRLS`, `CONNECTION LIMIT`, `VALID UNTIL`.

### Predefined roles (17)

`pg_read_all_data`, `pg_write_all_data`, `pg_read_all_settings`, `pg_read_all_stats`, `pg_stat_scan_tables`, `pg_monitor`, `pg_database_owner`, `pg_signal_backend`, `pg_read_server_files`, `pg_write_server_files`, `pg_execute_server_program`, `pg_checkpoint`, `pg_maintain`, `pg_use_reserved_connections`, `pg_create_subscription`.

The server file and program roles are in effect as powerful as a superuser: grant them very carefully.

### Membership

`GRANT g TO u WITH INHERIT FALSE, SET TRUE`: the group's rights do not apply automatically, but `SET ROLE g` works. `ADMIN` manages membership.

### Policies

| | |
|---|---|
| `FOR` | `ALL`, `SELECT`, `INSERT`, `UPDATE`, `DELETE` |
| `TO` | roles, `PUBLIC` by default |
| `AS PERMISSIVE` (default) | combined with `OR` |
| `AS RESTRICTIVE` | combined with `AND` |

RLS does not filter `TRUNCATE` or `REFERENCES`; uniqueness and foreign key checks bypass policies and can reveal that rows exist.

### Other

- `pg_hba_file_rules` shows how the server parsed `pg_hba.conf`.
- Methods: `trust`, `reject`, `scram-sha-256`, `md5`, `password`, `peer`, `ident`, `cert`, `ldap`, `gss`, `sspi`, `radius`, `pam`, `bsd`.
- Line types: `local`, `host`, `hostssl`, `hostnossl`, `hostgssenc`, `hostnogssenc`.
- Core has no at-rest data encryption: use volume encryption, or `pgcrypto` for individual values.

```sql
CREATE POLICY big_only ON shop.orders AS RESTRICTIVE USING (total > 5);
SET ROLE alice; SELECT * FROM shop.orders ORDER BY id; RESET ROLE;
```

```text
 id | tenant | total
----+--------+-------
  1 | acme   |    10
```

## Checking pg_hba.conf and column privileges

`pg_hba_file_rules` parses the file before it is applied: for a `hostssl` line with SSL off, the `error` column says `hostssl record cannot match because SSL is disabled`. Column rights are checked with `has_column_privilege`.

```sql
CREATE TABLE people (id int, ssn text);
CREATE ROLE clerk NOLOGIN;
GRANT SELECT (id) ON people TO clerk;
SELECT has_table_privilege('clerk', 'people', 'SELECT')        AS whole_table,
       has_column_privilege('clerk', 'people', 'id', 'SELECT') AS id_column,
       has_column_privilege('clerk', 'people', 'ssn', 'SELECT') AS ssn_column;
```

```text
 whole_table | id_column | ssn_column
-------------+-----------+------------
 f           | t         | f
```

`ALTER ROLE ... SET` settings come only from the role you log in as: group membership does not pass them on, and `SET ROLE` does not apply them. Changing a password does not drop open connections.

## Gotchas

### row_security = off does not bypass policies

It turns silent filtering into an error, which is useful for backups:

```sql
SET row_security = off;
SET ROLE alice; SELECT * FROM shop.orders; RESET ROLE;
RESET row_security;
```

```text
ERROR:  query would be affected by row-level security policy for table "orders"
```

### pg_read_all_data does not remove RLS

```sql
GRANT pg_read_all_data TO alice;
SET ROLE alice;
SELECT count(*) FROM shop.secret;
SELECT count(*) FROM shop.orders;
RESET ROLE;
```

```text
 count
-------
     1

 count
-------
     1
```

`secret` is readable without an explicit `GRANT`, while `orders` is still filtered to one row.

### A role with privileges cannot be dropped

```sql
DROP ROLE app_read;
```

```text
ERROR:  role "app_read" cannot be dropped because some objects depend on it
DETAIL:  privileges for schema shop
...
```

Run `REASSIGN OWNED BY` and `DROP OWNED BY` in each database first.

### Local trust hides password problems

The official Docker image sets local and `127.0.0.1` connections to `trust` and remote ones to `scram-sha-256`. Checking a password with `docker exec ... psql` therefore proves nothing.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| RLS | isolation in the database, cannot be forgotten in a query | harder to debug, affects plans |
| Filtering in the application | simple | one missing `WHERE` leaks data |
| Schema per tenant | stronger isolation | migrations multiply |
| Database per tenant | strongest isolation | costly to operate |

## Interview questions

**1. A user versus a group?**

<details><summary>Answer</summary>

Both are roles; they differ in `LOGIN` and use.

</details>

**2. What is needed to read a table in a schema?**

<details><summary>Answer</summary>

`CONNECT` on the database, `USAGE` on the schema, `SELECT` on the table.

</details>

**3. Trick: does `GRANT ... ON ALL TABLES` cover new ones?**

<details><summary>Answer</summary>

No, you need default privileges.

</details>

**4. Who bypasses RLS?**

<details><summary>Answer</summary>

Superusers, `BYPASSRLS`, the owner without `FORCE`.

</details>

**5. Permissive versus restrictive?**

<details><summary>Answer</summary>

`OR` versus `AND`.

</details>

**6. Why is `SECURITY DEFINER` dangerous?**

<details><summary>Answer</summary>

It runs with the owner's rights; without a pinned `search_path` objects can be substituted.

</details>

**7. `require` versus `verify-full`?**

<details><summary>Answer</summary>

`require` encrypts but does not verify the server.

</details>

**8. Trick: a `pg_hba.conf` line fails the password; is the next one tried?**

<details><summary>Answer</summary>

No.

</details>

**9. How do you prevent SQL injection?**

<details><summary>Answer</summary>

Parameters; for identifiers `format('%I')` and allow lists; minimal rights.

</details>

**10. Can a view bypass RLS?**

<details><summary>Answer</summary>

Yes, if its owner bypasses policies and `security_invoker` is not set.

</details>

**11. Does a unique index leak anything under RLS?**

<details><summary>Answer</summary>

Yes: a duplicate error shows that a hidden row exists.

</details>

## Code review checklist

- The application does not connect as a superuser or the table owner.
- Values are passed as parameters, identifiers in dynamic SQL through `%I`.
- RLS policies are tested under an ordinary role, including views and `SECURITY DEFINER`.
- Privileges on new objects are granted explicitly, `PUBLIC` has nothing extra.
- `pg_hba.conf` has no `trust` for network connections, passwords are `scram-sha-256`, connections use TLS.

## Cheat sheet

- `GRANT USAGE` + `GRANT SELECT` + default privileges.
- `ENABLE` and if needed `FORCE ROW LEVEL SECURITY`.
- `security_invoker` for views.
- `scram-sha-256`, `hostssl`, `sslmode=verify-full`.

## Related materials

- [Security: system design](../../../system-design/modules/15-security-architecture/overview.en.md)

## Sources

- [GRANT](https://www.postgresql.org/docs/17/sql-grant.html)
- [Predefined Roles](https://www.postgresql.org/docs/17/predefined-roles.html)
- [Row Security Policies](https://www.postgresql.org/docs/17/ddl-rowsecurity.html)
- [Secure TCP/IP Connections with SSL](https://www.postgresql.org/docs/17/ssl-tcp.html)
