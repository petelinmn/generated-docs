---
title: "Redo and recovery: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Redo and recovery: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The path of one change

1. The server process locks the row and builds a change vector.
2. The vector goes into the redo log buffer, then undo and data blocks are changed in the cache.
3. `COMMIT` writes a commit record and waits until `LGWR` flushes the buffer.
4. Data blocks are written by `DBW0` later, but never before the matching redo (write-ahead).

A checkpoint (`CKPT`) records up to which change number blocks are already on disk.

```sql
SELECT group#, bytes / 1024 / 1024 AS mb, members, status FROM v$log ORDER BY group#;
SELECT log_mode, force_logging FROM v$database;
```

## `NOLOGGING`

Direct-path loading (`INSERT /*+ APPEND */`, `CREATE TABLE AS SELECT … NOLOGGING`) can write almost no redo; then those blocks cannot be recovered from the logs and a new backup is needed. Standby databases require `FORCE LOGGING`.

## Reference

| File | Contents | Loss |
|---|---|---|
| data | tables, indexes | restore from a backup and redo |
| control | structure and state of the database | critical without copies |
| online redo | fresh changes | transactions lost if a whole group is lost |
| archived redo | history of changes | no point-in-time recovery |
| undo | previous values | ORA errors, recovery |

| Wait | Cause |
|---|---|
| `log file sync` | waiting for the write at `COMMIT` |
| `log file parallel write` | the `LGWR` write itself |
| `log file switch (checkpoint incomplete)` | logs too small or too few |
| `log file switch (archiving needed)` | archiving falls behind |

| Command (DBA) | Action |
|---|---|
| `ALTER SYSTEM SWITCH LOGFILE` | switch the log |
| `ALTER SYSTEM CHECKPOINT` | checkpoint |
| `ALTER DATABASE ADD LOGFILE GROUP …` | add a group |

## Gotchas

### Gotcha 1. `COMMIT` is not "writing the data"

Only the redo is guaranteed on disk; data blocks can still be in memory.

### Gotcha 2. Asynchronous `COMMIT`

`COMMIT WRITE BATCH NOWAIT` is faster, but on a failure a confirmed transaction can be lost.

### Gotcha 3. Archives filled the disk

Changes stop (`archiver error`). Archives are removed with RMAN, not by hand.

## Code review checklist

- [ ] The production database is in `ARCHIVELOG`
- [ ] Redo and control files are multiplexed
- [ ] Log size gives rare switches
- [ ] No commit per row
- [ ] `NOLOGGING` is agreed with the backup plan
- [ ] Archive space is monitored

## Interview questions

**1. What is written when a row changes?**

<details><summary>Answer</summary>

Undo, redo (including redo for undo), then blocks in the cache.

</details>

**2. When is a transaction committed?**

<details><summary>Answer</summary>

When the commit record is written to redo on disk.

</details>

**3. What is a checkpoint?**

<details><summary>Answer</summary>

A mark up to which changed blocks are written to disk.

</details>

**4. Stages of instance recovery?**

<details><summary>Answer</summary>

Roll forward with redo, then rollback with undo.

</details>

**5. Why `ARCHIVELOG`?**

<details><summary>Answer</summary>

Point-in-time recovery and hot backups.

</details>

**6. Trick: can an uncommitted change reach a data file?**

<details><summary>Answer</summary>

Yes: `DBW0` may write a block before `COMMIT`; undo handles the rollback.

</details>

**7. Why are small logs dangerous?**

<details><summary>Answer</summary>

Frequent switches and waits.

</details>

**8. What is `log file sync`?**

<details><summary>Answer</summary>

Waiting for the redo write at commit.

</details>

**9. What does `NOLOGGING` do?**

<details><summary>Answer</summary>

Reduces redo for direct loads at the price of recoverability.

</details>

**10. Why is `COMMIT` in a loop bad?**

<details><summary>Answer</summary>

Many waits and extra redo, broken atomicity.

</details>

## Cheat sheet

```text
redo first (write-ahead), data blocks later
COMMIT = redo on disk
recovery: roll forward (redo), then roll back (undo)
ARCHIVELOG for point-in-time recovery
no commit per row
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Database Concepts: Physical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/physical-storage-structures.html)
- [Administrator's Guide: Managing the Redo Log](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/managing-the-redo-log.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
