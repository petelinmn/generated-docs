---
title: "Backups: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Backups: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Backups are linked by log sequence numbers (LSN). A full backup does not break the log chain, switching to `SIMPLE` does: after returning to `FULL` you need a new full or differential backup.

## Reference

| Option | Purpose |
|---|---|
| `INIT` | overwrite backup sets in the file |
| `CHECKSUM` | check and write checksums |
| `COMPRESSION` | compression |
| `COPY_ONLY` | an out-of-band backup not changing the differential base |
| `STATS = 10` | progress |
| `NORECOVERY`, `RECOVERY`, `STANDBY` | state after restore |
| `MOVE`, `REPLACE` | file paths, overwrite |

| Command | What it shows |
|---|---|
| `RESTORE HEADERONLY` | backup sets in a file |
| `RESTORE FILELISTONLY` | database files |
| `RESTORE VERIFYONLY` | readability |
| `msdb.dbo.backupset` | history |

```sql
SELECT type, COUNT(*) FROM msdb.dbo.backupset WHERE database_name = 'lab' GROUP BY type;
-- D = full, I = differential, L = log
SELECT log_reuse_wait_desc FROM sys.databases WHERE name = 'lab';
```

`log_reuse_wait_desc` explains why the log is not reused: `LOG_BACKUP`, `ACTIVE_TRANSACTION` and so on.

## Gotchas

- Shrinking the log does not fix why it grows.
- An unplanned backup without `COPY_ONLY` changes the base of differentials.
- An encrypted backup or a TDE database cannot be restored without the certificate.
- Logins and jobs are not part of a user database backup.

## Trade-offs

Frequent log backups reduce loss; frequent differentials reduce restore time. Compression saves space at CPU cost.

## Interview questions

**1. Which recovery models exist?**

<details><summary>Answer</summary>

`SIMPLE`, `FULL`, `BULK_LOGGED`.

</details>

**2. What does point-in-time restore need?**

<details><summary>Answer</summary>

The `FULL` model, a full backup and unbroken log backups.

</details>

**3. Changes since when does a differential hold?**

<details><summary>Answer</summary>

Since the last full backup.

</details>

**4. Why does the log grow?**

<details><summary>Answer</summary>

No log backups, a long transaction, a lagging replica.

</details>

**5. Why `NORECOVERY`?**

<details><summary>Answer</summary>

To apply further backups.

</details>

**6. What is the tail of the log?**

<details><summary>Answer</summary>

Records after the last log backup.

</details>

**7. Why `COPY_ONLY`?**

<details><summary>Answer</summary>

Not to disturb the differential scheme.

</details>

**8. Trick: does `VERIFYONLY` prove the database will restore?**

<details><summary>Answer</summary>

No, do a trial restore and check.

</details>

**9. What does a TDE database need?**

<details><summary>Answer</summary>

The certificate with its private key.

</details>

**10. What is not in a database backup?**

<details><summary>Answer</summary>

Instance-level objects.

</details>

## Cheat sheet

- Full → differential → logs.
- Store off the server.
- Restore on a test bed regularly.

## Sources

- [BACKUP](https://learn.microsoft.com/sql/t-sql/statements/backup-transact-sql?view=sql-server-ver16)
- [Copy-only backups](https://learn.microsoft.com/sql/relational-databases/backup-restore/copy-only-backups-sql-server?view=sql-server-ver16)
- [Transaction log architecture](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-log-architecture-and-management-guide?view=sql-server-ver16)

## Related materials

- [Security: TDE](../13-security/overview.en.md)
