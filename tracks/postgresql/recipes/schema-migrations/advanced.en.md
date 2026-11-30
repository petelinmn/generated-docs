---
title: "Schema migrations: production"
lang: en
track: postgresql
kind: recipe
doc: advanced
slug: schema-migrations
part: 2
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Schema migrations: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

We continue [the minimal solution](basics.en.md).

## Expand, migrate, contract

During a deployment old and new application versions run together, so split a change into steps: add the new (expand), move data, remove the old (contract), in separate releases.

## Backfill in batches

One huge `UPDATE` holds row locks and bloats the table. Update in batches, each its own transaction, until `UPDATE 0`:

```sql
UPDATE users SET email = name || '@example.com'
WHERE id IN (SELECT id FROM users WHERE email IS NULL ORDER BY id LIMIT 400);
```

```text
UPDATE 400
UPDATE 400
UPDATE 200
UPDATE 0
```

## NOT NULL without a long lock

```sql
UPDATE users SET email = name || '@example.com' WHERE email IS NULL;
ALTER TABLE users ADD CONSTRAINT users_email_nn CHECK (email IS NOT NULL) NOT VALID;
ALTER TABLE users VALIDATE CONSTRAINT users_email_nn;
ALTER TABLE users ALTER COLUMN email SET NOT NULL;
ALTER TABLE users DROP CONSTRAINT users_email_nn;
```

`NOT VALID` is added quickly and checks new rows at once; `VALIDATE` checks old rows under a weak lock; a valid `CHECK` lets `SET NOT NULL` skip the scan.

## Uniqueness without blocking writes

```sql
CREATE UNIQUE INDEX CONCURRENTLY users_email_key ON users (email);
ALTER TABLE users ADD CONSTRAINT users_email_key UNIQUE USING INDEX users_email_key;
```

`CONCURRENTLY` cannot run inside a transaction: mark such a migration as non-transactional in your tool.

## Common mistakes

- ❌ Renaming a column in one release → ✅ add a new one, write both, switch reads, drop the old.
- ❌ DDL without `lock_timeout` → ✅ a timeout and a retry.
- ❌ Editing an applied migration → ✅ write a new one.
- ❌ Treating rollback as free → ✅ it does not bring back dropped data.

## Sources

- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
