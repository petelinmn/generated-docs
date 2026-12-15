---
title: "WAL and recovery: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 04-wal-and-recovery
part: 1
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# WAL and recovery: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**A WAL record.** The PostgreSQL log is a continuous stream of records; a position in it is the LSN (a 64-bit number, written `0/880D7FB0`). A record consists of a header (`xl_tot_len`, `xl_xid`, `xl_prev` — a link to the previous record, `xl_info`, `xl_rmid` — the resource manager: `Heap`, `Btree`, `Transaction` and others, `xl_crc`), block data (including page images) and main data. The log is divided into segments (16 MB by default); at the end of the log a record is cut off — on start PostgreSQL reads up to the first record with an invalid length or checksum and treats it as the end of the log (in the log, `invalid record length ... expected at least 24, got 0` appears exactly like that).

**The WAL rule and pages.** A page stores the LSN of the last record that changed it. Before flushing a page to disk the buffer manager flushes the log up to that LSN. Redo applies a record to a page only if the page's LSN is less than the record's LSN; a full-page image overwrites it whole.

**`wal_level` levels.** `minimal` (the log only for crash recovery), `replica` (the default: adds what archives and physical replication need), `logical` (also the data to decode rows).

**What is logged.** Changes of table and index pages, transactions (`COMMIT`, `ABORT`), checkpoints, file creation and deletion, updates of free space and visibility maps, `VACUUM`. Ordinary tables are logged; `UNLOGGED` tables are not: they are faster but are cleared after a crash.

**Page checksums and hints.** With checksums enabled (`data_checksums`) or `wal_log_hints`, changes of hint bits also go into the log so that a page image does not diverge from its content.

**fsync reliability.** `fsync` returns when the OS believes the data is written, but a disk or a controller with a cache without power protection can lie. In PostgreSQL 12+ an `fsync` error causes a crash (`data_sync_retry = off` by default), because a retry of `fsync` after a failure may falsely report success — "fsyncgate".

> ⚠️ Verify: the record format and the `fsyncgate` details come from PostgreSQL documentation and community discussions; in this environment only the records visible through `pg_walinspect` and recovery after an `immediate` stop were verified.

## Reference

| Parameter | Default (verified) | Purpose |
|---|---|---|
| `wal_level` | `replica` | how much information the log holds |
| `fsync` | `on` | flush the log to disk |
| `synchronous_commit` | `on` | wait for `fsync` on `COMMIT` |
| `full_page_writes` | `on` | a page image after a checkpoint |
| `wal_segment_size` | 16 MB | segment file size |
| `checkpoint_timeout` | 300 s | checkpoint interval |
| `max_wal_size` | 1024 MB | WAL threshold for a checkpoint |
| `wal_buffers` | 512 pages (4 MB) | the in-memory log buffer |

## Gotchas

### Gotcha 1. `COMMIT` returned — is the data on disk?

Only in the log and only if `fsync` and `synchronous_commit` are on; data pages may be written later (verified: row 3 after the checkpoint was restored from the log).

### Gotcha 2. The first change after a checkpoint is expensive

600 bytes against 112 for the second (verified): frequent checkpoints inflate the log.

### Gotcha 3. Uncommitted rows vanish without a rollback

In PostgreSQL their versions remain but are invisible; recovery only replays the log (verified: `never committed` vanished).

### Gotcha 4. Without `fsync` — fast and dangerous

In the run without `fsync` — hundreds of thousands of writes per second against ~1100 with `fsync`, but the commit is unprotected.

### Gotcha 5. `synchronous_commit = off` is not a corruption risk

The last confirmed transactions can be lost, but not consistency.

### Gotcha 6. The log does not grow forever

Old segments are removed after a checkpoint unless held by an archive or a replication slot; a forgotten slot can fill the disk.

## Code review checklist

- [ ] `fsync` and `full_page_writes` are on in production.
- [ ] The disk or controller with a write cache is protected against power loss.
- [ ] The log lives on a device with enough spare space, and archives and replication slots are monitored.
- [ ] `synchronous_commit = off` is enabled deliberately and only for non-critical data.
- [ ] The checkpoint interval is agreed with `max_wal_size` and the acceptable recovery time.
- [ ] Recovery is verified: backups and PITR really restore.

## Interview questions

**1. What does "write-ahead log" mean?**

<details><summary>Answer</summary>

A record of a change reaches the log on disk before the changed data page.

</details>

**2. Why does `COMMIT` not write data pages?**

<details><summary>Answer</summary>

The no-force policy: it is enough to flush the log (a sequential write), pages are written later and restored by replay after a crash.

</details>

**3. What is steal and why is undo needed?**

<details><summary>Answer</summary>

Steal — a dirty page may go to disk before `COMMIT`; then after a crash the changes of unfinished transactions must be rolled back (verified on the model: `C` returned to 0).

</details>

**4. (Trick) (Trick) Does recovery survive a crash during recovery?**

<details><summary>Answer</summary>

Yes: it is idempotent, `page_lsn` prevents applying a record twice (the second pass did nothing).

</details>

**5. What are checkpoints for?**

<details><summary>Answer</summary>

They limit the volume of log to replay: everything before the checkpoint is already on disk.

</details>

**6. What is a full-page image and why is it needed?**

<details><summary>Answer</summary>

An image of the whole page in the log on the first change after a checkpoint: protection against a torn page on a crash in the middle of a write.

</details>

**7. (Trick) (Trick) Why is undo not needed in PostgreSQL recovery?**

<details><summary>Answer</summary>

Updates create new row versions, and a transaction without `COMMIT` is treated as aborted: its versions are invisible, `VACUUM` will remove them.

</details>

**8. What does `synchronous_commit = off` do?**

<details><summary>Answer</summary>

`COMMIT` does not wait for `fsync`: the last confirmed transactions can be lost, but not consistency.

</details>

**9. How are commits grouped?**

<details><summary>Answer</summary>

Parallel transactions share one log `fsync`: measured 1,128 against 26,230 commits per second.

</details>

**10. (Trick) (Trick) What does `invalid record length ... got 0` in the log after a crash mean?**

<details><summary>Answer</summary>

This is the normal end of the log: a record is cut off, and PostgreSQL treats the last whole record as the end.

</details>

**11. What else is WAL used for besides recovery?**

<details><summary>Answer</summary>

Archiving and PITR, physical and logical replication.

</details>

**12. How do `UNLOGGED` tables differ?**

<details><summary>Answer</summary>

They are not logged: writes are faster, but after a crash the table is cleared and is not replicated.

</details>

## Cheat sheet

```text
WAL: log before data; COMMIT = fsync of the commit record
steal → undo; no-force → redo; page_lsn → idempotence
checkpoint: redo_lsn; the first change after it — a page image
PostgreSQL: redo-only; synchronous_commit=off: tail loss, not corruption
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Reliability and the Write-Ahead Log](https://www.postgresql.org/docs/17/wal.html)
- [PostgreSQL 17: WAL Configuration](https://www.postgresql.org/docs/17/wal-configuration.html)
- [PostgreSQL 17: pg_walinspect](https://www.postgresql.org/docs/17/pgwalinspect.html)
- [PostgreSQL 17: Asynchronous Commit](https://www.postgresql.org/docs/17/wal-async-commit.html)
- [PostgreSQL 17: Write Ahead Log settings (full_page_writes, wal_level)](https://www.postgresql.org/docs/17/runtime-config-wal.html)
- Mohan et al. ARIES: A Transaction Recovery Method Supporting Fine-Granularity Locking, TODS, 1992
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
