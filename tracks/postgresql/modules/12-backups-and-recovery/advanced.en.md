---
title: "Backups: advanced"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Backups: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

We continue with the `shop` database from [basics](basics.en.md).

## Selective restore

An archive has a table of contents you can list, and you can restore part of it:

```bash
pg_restore -l /tmp/shop.dump
createdb -U postgres only_c
pg_restore -U postgres -d only_c -t c /tmp/shop.dump
psql -U postgres -d only_c -c '\d c'
```

```text
                 Table "public.c"
 Column |  Type   | Collation | Nullable | Default
--------+---------+-----------+----------+---------
 id     | integer |           | not null |
 name   | text    |           |          |
```

There is no primary key: `-t` does not pull indexes, constraints or dependencies. For a chosen set of objects edit the list (`-l` into a file, then `-L file`).

Restoring again over existing objects gives `relation "c" already exists` errors. To replace objects:

```bash
pg_restore -U postgres -d restored --clean --if-exists /tmp/shop.dump
```

## Parallelism

Only the directory format supports a parallel dump:

```bash
pg_dump -U postgres -Fd -j 2 -d shop -f /tmp/shopdir
pg_dump -U postgres -Fc -j 2 -d shop -f /tmp/x
```

```text
pg_dump: error: parallel backup only supported by the directory format
```

`pg_restore -j` works with both custom and directory.

## A physical backup

```bash
pg_basebackup -U postgres -D /tmp/base -X stream -c fast
pg_verifybackup /tmp/base
```

```text
backup successfully verified
```

`-X stream` includes the WAL needed for consistency; `-c fast` does not wait for a scheduled checkpoint. `pg_verifybackup` checks files against the manifest but does not replace a trial start.

## WAL archiving

Without an archive a physical backup only returns you to the moment it was taken.

```bash
mkdir /tmp/arch
psql -U postgres -c "ALTER SYSTEM SET archive_mode = on"
psql -U postgres -c "ALTER SYSTEM SET archive_command = 'test ! -f /tmp/arch/%f && cp %p /tmp/arch/%f'"
# restart the server (docker restart learn-postgres): archive_mode needs it
```

`archive_command` must return zero **only** on success and must not overwrite an existing file. `/tmp` is for the lab only: a real archive lives in separate storage. Check it:

```sql
SELECT archived_count > 0 AS ok, failed_count FROM pg_stat_archiver;
```

## Point-in-time recovery

PITR takes a physical backup and replays the archive up to a chosen point. Stage an "accident":

```bash
rm -rf /tmp/base
pg_basebackup -U postgres -D /tmp/base -X stream -c fast
psql -U postgres -d shop -c "INSERT INTO c VALUES (3,'before')"
psql -U postgres -d shop -c "SELECT pg_create_restore_point('before_drop')"
psql -U postgres -d shop -c "DROP TABLE o"
psql -U postgres -d shop -c "SELECT pg_switch_wal()"

cp -r /tmp/base /tmp/restore && chmod 700 /tmp/restore
cat >> /tmp/restore/postgresql.auto.conf <<'EOF'
restore_command = 'cp /tmp/arch/%f %p'
recovery_target_name = 'before_drop'
recovery_target_action = 'promote'
archive_mode = off
port = 5433
EOF
touch /tmp/restore/recovery.signal
pg_ctl -D /tmp/restore -l /tmp/restore.log -w start
psql -U postgres -p 5433 -d shop -c "SELECT * FROM c ORDER BY id" -c "SELECT count(*) FROM o"
```

Run these as the `postgres` user (`docker exec -it -u postgres learn-postgres sh`).

```text
 id |  name
----+--------
  1 | a
  2 | b
  3 | before

 count
-------
     1
```

Table `o` is back and the row added before the restore point is there. The log says `recovery stopping at restore point "before_drop"`. `archive_mode = off` keeps the copy from writing into the same archive.

## Best practices

- Set an RPO (how much data may be lost) and an RTO (how long recovery may take) and measure them.
- Keep copies elsewhere, encrypt them and control retention.
- Watch `pg_stat_archiver`: a failing archive makes WAL pile up on the server until the disk is full.
- Automate trial restores.

## Common mistakes

- ❌ An `archive_command` that always succeeds → ✅ it breaks the WAL chain silently.
- ❌ Restoring without roles → ✅ load `globals.sql` first.
- ❌ Skipping `ANALYZE` → ✅ plans will be poor.

## Related materials

- [Replication and WAL](../11-replication/overview.en.md)
- [Data storage](../../../system-design/modules/04-data-storage/overview.en.md)

## Sources

- [Continuous Archiving and PITR](https://www.postgresql.org/docs/17/continuous-archiving.html)
- [pg_restore](https://www.postgresql.org/docs/17/app-pgrestore.html)
- [pg_verifybackup](https://www.postgresql.org/docs/17/app-pgverifybackup.html)
