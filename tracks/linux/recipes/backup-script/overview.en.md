---
title: "A backup script"
lang: en
track: linux
kind: recipe
doc: overview
slug: backup-script
part: 2
levels: [1, 2, 3, 4]
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# A backup script

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a directory backup you can rely on — atomic, verified, rotated, scheduled and restorable.

## In short

The minimal backup is `tar -czf` into another directory. A reliable one adds: stop on the first error, a lock against parallel runs, writing to a temporary file and renaming, checking the archive and a checksum, removing old copies, a timer and, above all, **testing the restore**. A copy on the same machine does not survive losing the machine: send it elsewhere.

## Key ideas

- A backup with an untested restore is an assumption.
- `set -euo pipefail`: an error must not pass unnoticed.
- Temporary file + `mv`: the directory never holds half-written archives.
- Rotation by count or age.
- The 3-2-1 rule: three copies, two media, one off site.
- For databases use their dump tools, not file copies.

## Minimal example

```console
$ mkdir -p /var/backups/app
$ tar -C /srv -czf /var/backups/app/data-manual.tar.gz data
$ tar -tzf /var/backups/app/data-manual.tar.gz | sort
data/
data/a.txt
data/sub/
data/sub/b.txt
$ rm /var/backups/app/data-manual.tar.gz
```

## When to use and when not

| Task | Solution |
|---|---|
| A small directory of configs and files | this script |
| Large data, deduplication, encryption | restic, BorgBackup |
| A database | `pg_dump`, the DBMS's native backup |
| A whole VM | platform snapshots |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a checked and rotated directory archive |
| [2. Advanced theory](advanced.en.md) | locking, atomicity, scheduling, restore, off-site copy |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux backup-script level 5` |
| 6. Tests | not created yet — `/learn linux backup-script level 6` |

## Related materials

- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)
- [14 · Scheduling tasks](../../modules/14-scheduling-tasks/overview.en.md)
- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [Kubernetes: backups with a CronJob](../../../kubernetes/recipes/cronjob-backup/overview.en.md)
