---
title: "Exercises: backups"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: backups

🌐 [Русский](exercises.ru.md) · **English**

> Work in the `shop` database from [basics](basics.en.md), inside the container.

## 1. 🟢 Structure only

**Task:** export the structure of table `o` without data.

<details><summary>Hint</summary>

`--schema-only` and `-t`.

</details>

<details><summary>Solution</summary>

```bash
pg_dump -U postgres --schema-only -t o shop
```

The output has `CREATE TABLE`, the keys and the foreign key to `c`, but not `c` itself.

</details>

## 2. 🟡 All or nothing

**Task:** restore `shop.dump` into a new database so that any error cancels everything.

<details><summary>Hint</summary>

`--single-transaction`.

</details>

<details><summary>Solution</summary>

```bash
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump
createdb -U postgres -T template0 atomic
pg_restore -U postgres -d atomic --single-transaction /tmp/shop.dump
```

`--single-transaction` cannot be combined with `-j`.

</details>

## 3. 🟡 Verify a backup

**Task:** take a physical backup and verify it, then damage one file and verify again.

<details><summary>Hint</summary>

Append a byte to the copy's `PG_VERSION`.

</details>

<details><summary>Solution</summary>

```bash
pg_basebackup -U postgres -D /tmp/check -c fast
pg_verifybackup /tmp/check
echo x >> /tmp/check/PG_VERSION
pg_verifybackup /tmp/check
```

The second check reports a file size mismatch and exits with an error.

</details>

## 4. 🔴 PITR by time

**Task:** repeat the scenario from [advanced theory](advanced.en.md), but with a time target instead of a restore point.

<details><summary>Hint</summary>

Note `SELECT now()` before the "accident".

</details>

<details><summary>Solution</summary>

Replace the target line with `recovery_target_time = '<the now() value>'` including the time zone offset. The other steps are the same; copy into `/tmp/restore` a `base` taken **before** that time. The archive must contain at least one committed transaction after the noted time, or the target is never reached.

</details>
