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
status: draft
updated: 2026-12-25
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

## A foreign key without a long lock

Like `CHECK`, a foreign key is added in two steps. `NOT VALID` checks new rows at once and old ones later:

```sql
ALTER TABLE o ADD CONSTRAINT o_c_fk FOREIGN KEY (c_id) REFERENCES c NOT VALID;
INSERT INTO o VALUES (3, 98);            -- ERROR: Key (c_id)=(98) is not present
ALTER TABLE o VALIDATE CONSTRAINT o_c_fk; -- ERROR: Key (c_id)=(99) is not present
DELETE FROM o WHERE id = 2;               -- fix the old bad row
ALTER TABLE o VALIDATE CONSTRAINT o_c_fk; -- ALTER TABLE
```

A failed `VALIDATE` does not remove the constraint: new rows are still protected, and the check is repeated after the data is fixed.

## Retrying on lock_timeout

`lock_timeout` aborts a migration instead of waiting for a lock. Without a retry a deployment fails because of one long query:

```bash
for i in 1 2 3 4 5; do
  psql -X -q -v ON_ERROR_STOP=1 -f migration.sql && break
  sleep 0.5
done
```

```text
ERROR:  canceling statement due to lock timeout
ERROR:  canceling statement due to lock timeout
(the third attempt succeeded)
```

`migration.sql` starts with `SET lock_timeout = '200ms';`. Only a single-transaction or idempotent migration can be retried. After the last failed attempt the script must exit with an error.

## Common mistakes

- ❌ Renaming a column in one release → ✅ add a new one, write both, switch reads, drop the old.
- ❌ DDL without `lock_timeout` → ✅ a timeout and a retry.
- ❌ Editing an applied migration → ✅ write a new one.
- ❌ Treating rollback as free → ✅ it does not bring back dropped data.

## Sources

- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
