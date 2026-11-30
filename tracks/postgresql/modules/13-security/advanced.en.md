---
title: "Security: advanced"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

We continue in the `app` database from [basics](basics.en.md).

## Row-level security

Row-level security (RLS) filters rows with policies. Enabling it without policies denies everything:

```sql
ALTER TABLE shop.orders ENABLE ROW LEVEL SECURITY;
SET ROLE alice; SELECT count(*) FROM shop.orders; RESET ROLE;

CREATE POLICY tenant_isolation ON shop.orders
    USING (tenant = current_setting('app.tenant', true));
SET ROLE alice;
SET app.tenant = 'acme';
SELECT * FROM shop.orders;
RESET ROLE;
```

```text
 count
-------
     0

 id | tenant | total
----+--------+-------
  1 | acme   |    10
```

Here `app.tenant` is a custom setting that the application sets. Note that anyone able to run arbitrary SQL can change it, so this guards against query mistakes, not against a malicious client with direct access.

Superusers and roles with `BYPASSRLS` always bypass RLS. So does the table owner, unless `FORCE` is on:

```sql
CREATE ROLE owner1 LOGIN;
GRANT USAGE, CREATE ON SCHEMA shop TO owner1;
ALTER TABLE shop.orders OWNER TO owner1;
SET ROLE owner1; SELECT count(*) FROM shop.orders; RESET ROLE;

ALTER TABLE shop.orders FORCE ROW LEVEL SECURITY;
SET ROLE owner1; SELECT count(*) FROM shop.orders; RESET ROLE;
```

```text
 count
-------
     2

 count
-------
     1
```

`USING` decides which rows are visible and modifiable, `WITH CHECK` which may be written. With only `USING`, it also checks writes:

```sql
GRANT INSERT ON shop.orders TO app_read;
SET ROLE alice;
INSERT INTO shop.orders VALUES (3, 'globex', 1);
INSERT INTO shop.orders VALUES (4, 'acme', 1);
RESET ROLE;
```

```text
ERROR:  new row violates row-level security policy for table "orders"
INSERT 0 1
```

## Views bypass RLS

An ordinary view checks privileges and policies as **its owner**. If the owner bypasses RLS, so does the reader:

```sql
CREATE VIEW shop.v AS SELECT * FROM shop.orders;   -- owned by the superuser
GRANT SELECT ON shop.v TO app_read;
SET ROLE alice; SELECT count(*) FROM shop.v; RESET ROLE;

ALTER VIEW shop.v SET (security_invoker = true);
SET ROLE alice; SELECT count(*) FROM shop.v; RESET ROLE;
```

```text
 count
-------
     3

 count
-------
     2
```

## SECURITY DEFINER

Such a function runs with its owner's rights. Always pin `search_path` and restrict `EXECUTE`, which `PUBLIC` has by default:

```sql
CREATE TABLE shop.secret (v text);
INSERT INTO shop.secret VALUES ('s3cr3t');
CREATE FUNCTION shop.peek() RETURNS text LANGUAGE sql SECURITY DEFINER
    SET search_path = shop, pg_temp
    AS 'SELECT v FROM secret';

SET ROLE alice; SELECT shop.peek(); RESET ROLE;
REVOKE EXECUTE ON FUNCTION shop.peek() FROM PUBLIC;
SET ROLE alice; SELECT shop.peek(); RESET ROLE;
```

```text
  peek
--------
 s3cr3t
ERROR:  permission denied for function peek
```

More on functions: [module 07](../07-views-functions/advanced.en.md).

## Injection in dynamic SQL

```sql
CREATE FUNCTION bad(t text) RETURNS bigint LANGUAGE plpgsql AS $$
DECLARE n bigint;
BEGIN EXECUTE 'SELECT count(*) FROM shop.orders WHERE tenant = ''' || t || '''' INTO n; RETURN n; END $$;
CREATE FUNCTION good(t text) RETURNS bigint LANGUAGE plpgsql AS $$
DECLARE n bigint;
BEGIN EXECUTE 'SELECT count(*) FROM shop.orders WHERE tenant = $1' INTO n USING t; RETURN n; END $$;

SELECT bad($$x' OR '1'='1$$), good($$x' OR '1'='1$$);
SELECT format('SELECT * FROM %I WHERE c = %L', 'odd name', $$O'Hara$$);
```

```text
 bad | good
-----+------
   3 |    0

                    format
----------------------------------------------
 SELECT * FROM "odd name" WHERE c = 'O''Hara'
```

Pass values with `USING` and object names with `format('%I')`.

## Authentication and TLS

`pg_hba.conf` is read top to bottom; the **first** matching line applies, with no fall-through on failure. Use `scram-sha-256` for passwords (the default `password_encryption`). `trust` lets anyone in without a password.

```text
# TYPE     DATABASE  USER   ADDRESS        METHOD
hostssl    app       alice  10.0.0.0/8     scram-sha-256
host       all       all    0.0.0.0/0      reject
```

For TLS the server needs `ssl = on`, a certificate and a key (key mode `600`). The client chooses the verification with `sslmode`:

| `sslmode` | Encryption | Protection against a fake server |
|---|---|---|
| `disable` | no | no |
| `prefer` (default) | maybe | no |
| `require` | yes | no |
| `verify-ca` | yes | depends on the CA policy |
| `verify-full` | yes | yes, the host name is checked too |

Use `verify-full` in production. Check your own connection:

```sql
SELECT ssl, version FROM pg_stat_ssl WHERE pid = pg_backend_pid();
```

With `hostssl` in `pg_hba.conf`, a client using `sslmode=disable` gets `no pg_hba.conf entry for host ..., no encryption`.

## Best practices

- Separate roles: schema and migration owner, application role, read role.
- Revoke what `PUBLIC` does not need.
- Log connections and privilege changes.
- Apply minor updates: they carry security fixes.

## Common mistakes

- ❌ Enabling RLS and testing as a superuser → ✅ test with the application role.
- ❌ `SECURITY DEFINER` without `search_path` → ✅ always set it.
- ❌ Treating `sslmode=require` as safe → ✅ use `verify-full`.

## Comparison with other tracks

[Kubernetes RBAC](../../../kubernetes/overview.en.md) also grants rights to roles, and [system design](../../../system-design/modules/15-security-architecture/overview.en.md) covers authorization models in general.

## Related materials

- [Views and functions](../07-views-functions/overview.en.md)

## Sources

- [Row Security Policies](https://www.postgresql.org/docs/17/ddl-rowsecurity.html)
- [pg_hba.conf](https://www.postgresql.org/docs/17/auth-pg-hba-conf.html)
- [SSL Support in libpq](https://www.postgresql.org/docs/17/libpq-ssl.html)
