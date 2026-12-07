---
title: "The disk is full"
lang: en
track: linux
kind: recipe
doc: overview
slug: disk-full-troubleshooting
part: 2
levels: [1, 2, 3, 4]
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# The disk is full

🌐 [Русский](overview.ru.md) · **English**

> Recipe: what to do on "No space left on device" — find the cause, free space safely and prevent a repeat.

## In short

The order: `df -h` (which file system is full) → `df -i` (are inodes exhausted) → `du` (which directory) → `lsof +L1` (deleted but open files). Start freeing with what is certainly safe: caches, old logs, compressed archives. A live log is **truncated**, not deleted. After the fire set up rotation and fill alerts.

## Key ideas

- `df` counts the file system, `du` counts files; a mismatch is a clue.
- A deleted file's space is freed when all processes close it.
- "No space" also happens with free gigabytes: inodes.
- Do not delete what you do not understand (especially in database directories).
- Rotation and limits prevent repeats.

## Minimal example

```console
$ du -xh --max-depth=1 /mnt/data | sort -rh
43M	/mnt/data
30M	/mnt/data/logs
12M	/mnt/data/cache
1.0M	/mnt/data/app
$ find /mnt/data -xdev -type f -size +5M -printf '%s %p\n' | sort -rn
31457280 /mnt/data/logs/app.log
12582912 /mnt/data/cache/blob.bin
```

## When to use and when not

| Situation | First action |
|---|---|
| A growing log | truncate and set up rotation |
| Package or image caches | `apt-get clean`, `docker system df` |
| A large systemd journal | `journalctl --vacuum-size=500M` |
| The data really grew | extend the volume |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | find what takes the space and free it |
| [2. Advanced theory](advanced.en.md) | inodes, deleted open files, rotation, prevention |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux disk-full-troubleshooting level 5` |
| 6. Tests | not created yet — `/learn linux disk-full-troubleshooting level 6` |

## Related materials

- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [15 · Performance and troubleshooting](../../modules/15-performance-troubleshooting/overview.en.md)
- [Log analysis](../../recipes/log-analysis/overview.en.md)
