---
title: "Backup and RMAN"
lang: en
track: oracle
kind: module
doc: overview
slug: 11-backup-and-rman
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Backup and RMAN

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**RMAN** copies database files, understands blocks and logs, and can restore a file, a tablespace or the whole database and roll changes forward from archived logs. **Data Pump** (`expdp`, `impdp`) moves objects and data logically and does not replace a physical backup. **Flashback** quickly undoes human errors. A backup never restored from does not count as a backup.

## Key ideas

- RMAN makes physical backups
- `ARCHIVELOG` is a must
- `RESTORE`, then `RECOVER`
- Data Pump moves logically
- Flashback against human errors
- Rehearse recovery

## Minimal example

```text
LIST BACKUP SUMMARY;
```

```text
RMAN> LIST BACKUP SUMMARY;
using target database control file instead of recovery catalog

List of Backups
===============
Key     TY LV S Device Type Completion Time     #Pieces #Copies Compressed Tag
------- -- -- - ----------- ------------------- ------- ------- ---------- ---
1       B  A  A DISK        2026-12-16 14:30:09 1       1       NO         TAG20261216T143009
2       B  F  A DISK        2026-12-16 14:30:11 1       1       NO         TAG20261216T143010
3       B  A  A DISK        2026-12-16 14:30:13 1       1       NO         TAG20261216T143013
4       B  F  A DISK        2026-12-16 14:30:15 1       1       NO         TAG20261216T143014
```

## When you need this

- **Needed:** for any database whose data matters.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a PDB backup and the list |
| [2. Advanced](advanced.en.md) | losing a file and recovery, validation |
| [3. Expert](expert.en.md) | Data Pump, Flashback, point-in-time recovery |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: diagnostics](../10-performance-diagnostics/overview.en.md)
- [Next module: Data Guard](../12-data-guard/overview.en.md)
- [PostgreSQL: administration](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)
- [Database internals: WAL and recovery](../../../databases-internals/modules/04-wal-and-recovery/overview.en.md)
- [Track glossary](../../glossary.en.md)
