---
title: "Backups: expert"
lang: en
track: postgresql
kind: module
doc: expert
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Backups: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A physical copy of a running server is inconsistent on its own: files are read at different times. Consistency comes from replaying the WAL written during the copy (`full_page_writes = on` protects whole pages).

```mermaid
flowchart LR
  B["base backup"] --> R["recovery.signal"]
  A["WAL archive"] --> R
  R --> T["target: time / LSN / xid / name"]
  T --> N["new timeline"]
```

Each completed archive recovery starts a new timeline, so the WAL of the abandoned history is not overwritten.

## Reference

### pg_dump formats

| `-F` | Format | Restore with | `-j` dump | Compression |
|---|---|---|---|---|
| `p` (default) | SQL | `psql` | no | no |
| `c` | custom | `pg_restore`, selective | no | yes |
| `d` | directory | `pg_restore`, selective | yes | yes |
| `t` | tar | `pg_restore` | no | no |

### Options

| Option | Effect |
|---|---|
| `-s` / `--schema-only`, `-a` / `--data-only` | structure only or data only |
| `-n`, `-N` / `-t`, `-T` | include or exclude schemas / tables |
| `--clean --if-exists` | drop objects before creating |
| `-C` | database creation commands |
| `--no-owner`, `--no-privileges` | without ownership and grants |
| `--lock-wait-timeout` | do not wait for a lock forever |

`pg_dump` reads servers back to 9.2 but none newer than its own major version. Loading into an older server is not guaranteed. Create the restore target from `template0`.

### Recovery targets

| Setting | Meaning |
|---|---|
| `recovery_target_time` / `_lsn` / `_xid` / `_name` | at most one of them |
| `recovery_target = 'immediate'` | stop as soon as consistency is reached |
| `recovery_target_inclusive` | `on` by default |
| `recovery_target_action` | `pause` by default; `promote`, `shutdown` |
| `recovery_target_timeline` | `latest` by default |
| `restore_command` | required; non-zero exit when the file is absent |

### Incremental backups (17)

```bash
psql -U postgres -c "ALTER SYSTEM SET summarize_wal = on" -c "SELECT pg_reload_conf()"
pg_basebackup -U postgres -D /tmp/full -c fast
psql -U postgres -d shop -c "INSERT INTO c VALUES (4,'inc')"
pg_basebackup -U postgres -D /tmp/inc --incremental=/tmp/full/backup_manifest -c fast
pg_combinebackup /tmp/full /tmp/inc -o /tmp/combined
du -sh /tmp/full /tmp/inc /tmp/combined
```

```text
67.8M   /tmp/full
28.8M   /tmp/inc
67.8M   /tmp/combined
```

Your sizes will differ. `summarize_wal` is `off` by default; WAL summaries are kept for 10 days by default (`wal_summary_keep_time`). A restore needs the whole chain, and PostgreSQL does not track it for you.

### Also worth knowing

- `archive_timeout` (default `0`) forces a segment switch, bounding the loss when writes are rare.
- `archive_library` is an alternative to `archive_command`; you cannot set both.
- A file system level copy without `pg_basebackup` is usable only with the server stopped or from an atomic snapshot of all volumes at once.
- Ready-made tools on top of these mechanisms: pgBackRest, Barman, WAL-G.

## Gotchas

### -t restores a table without its keys

Shown in [advanced theory](advanced.en.md): `\d c` after `pg_restore -t c` has no primary key.

### Restoring twice leaves a half database

Without `--single-transaction`, `pg_restore` carries on after errors and ends with `errors ignored on restore: 9`.

### A dump without roles

The dump's `GRANT SELECT ... TO app` fails on a new server until the `app` role exists.

### recovery_target_action defaults to pause

Without `promote` the server stops at the target in read-only mode and waits for `pg_wal_replay_resume()`.

## Trade-offs and alternatives

| | Logical | Physical + WAL |
|---|---|---|
| RPO | the moment of the dump | seconds or minutes |
| Restore | slow for large databases (indexes are rebuilt) | faster |
| Selectivity | table, schema | whole cluster only |
| Cross-version | yes | no |

## Interview questions

**1. Logical versus physical backup?**

<details><summary>Answer</summary>

Objects and data of one database versus the files of the whole cluster.

</details>

**2. Is `pg_dump` consistent while writes go on?**

<details><summary>Answer</summary>

Yes, it is a snapshot taken at start.

</details>

**3. Trick: does `pg_dump` include roles?**

<details><summary>Answer</summary>

No, use `pg_dumpall --globals-only`.

</details>

**4. What does PITR need?**

<details><summary>Answer</summary>

A physical backup, a continuous WAL archive from that point, `restore_command` and `recovery.signal`.

</details>

**5. Does replication replace backups?**

<details><summary>Answer</summary>

No: mistakes are replicated.

</details>

**6. What are RPO and RTO?**

<details><summary>Answer</summary>

Tolerable data loss and tolerable recovery time.

</details>

**7. Why a new timeline?**

<details><summary>Answer</summary>

So that WAL written after recovery does not overwrite the old history and you can recover again.

</details>

**8. Requirements for `archive_command`?**

<details><summary>Answer</summary>

Zero only on success, never overwrite an existing file.

</details>

**9. What if archiving breaks?**

<details><summary>Answer</summary>

WAL piles up in `pg_wal`; when the disk fills, the server stops.

</details>

**10. What do you do after a logical restore?**

<details><summary>Answer</summary>

`ANALYZE`, check roles and sequences, compare the data.

</details>

**11. What does an incremental backup give and risk?**

<details><summary>Answer</summary>

Less volume; lose any link of the chain and you cannot restore.

</details>

## Code review checklist

- Restoring from a backup is tested regularly, not only creating it.
- The backup includes roles and tablespaces (`pg_dumpall --globals-only`), not only the database.
- Backups are stored apart from the database server and protected from deletion by the same account.
- The acceptable data loss and recovery time are defined, and the backup method meets them.
- The restore script stops at the first error and writes into an empty database.

## Cheat sheet

- `pg_dump -Fc`, `pg_restore -d`.
- `pg_dumpall --globals-only`.
- `pg_basebackup -X stream`, `pg_verifybackup`.
- PITR: `restore_command`, a target, `recovery.signal`.

## Related materials

- [Replication](../11-replication/overview.en.md)
- [Multi-region and recovery](../../../system-design/modules/16-multi-region-and-dr/overview.en.md)

## Sources

- [Backup and Restore](https://www.postgresql.org/docs/17/backup.html)
- [Recovery Target settings](https://www.postgresql.org/docs/17/runtime-config-wal.html)
- [File System Level Backup](https://www.postgresql.org/docs/17/backup-file.html)
- [pg_combinebackup](https://www.postgresql.org/docs/17/app-pgcombinebackup.html)
