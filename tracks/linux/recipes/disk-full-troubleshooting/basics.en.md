---
title: "The disk is full: basics"
lang: en
track: linux
kind: recipe
doc: basics
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# The disk is full: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The experiments use a small tmpfs `/mnt/data` (50 MB, 2000 inodes) in a privileged Ubuntu 26.04 container. Do not repeat deletions on a working system without understanding them.

## Confirm the problem

```console
$ df -h /mnt/data | awk '{print $2, $3, $4, $5, $6}'
Size Used Avail Use% Mounted
50M 43M 7.0M 86% /mnt/data
$ head -c 20M /dev/zero > /mnt/data/new.bin; echo "exit=$?"
head: error writing 'standard output': No space left on device
exit=1
$ rm /mnt/data/new.bin
```

## Find the big items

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

`-x` stays within one file system, which matters when searching from `/`. Descend directory by directory starting with the largest.

## A deleted but open file

The log is deleted but the space is not freed:

```console
$ tail -f /mnt/data/logs/app.log > /dev/null &
$ sleep 1
$ rm /mnt/data/logs/app.log
$ df -h /mnt/data | awk 'NR==2 {print $3, "used"}'
43M used
$ du -sh /mnt/data | awk '{print $1, "visible"}'
13M visible
$ lsof +L1 | awk 'NR==1 || /app.log/ {print $1, $4, $7, $10, $11}'
COMMAND FD SIZE/OFF NAME 
tail 6r 31457280 /mnt/data/logs/app.log (deleted)
$ pkill tail; sleep 1
$ df -h /mnt/data | awk 'NR==2 {print $3, "used"}'
13M used
```

`du` no longer sees the file while `df` still counts it. Restarting or closing the descriptor frees the space.

## Truncate instead of delete

```console
$ head -c 25M /dev/zero > /mnt/data/logs/app.log
$ sleep 100 >> /mnt/data/logs/app.log &
$ : > /mnt/data/logs/app.log
$ ls -l /mnt/data/logs/app.log | awk '{print $5}'
0
$ df -h /mnt/data | awk 'NR==2 {print $3, "used"}'
13M used
$ pkill sleep; echo stopped
stopped
```

`: > file` or `truncate -s 0 file` frees the space at once even while a program holds the file open.

## Related materials

- [Advanced theory](advanced.en.md)
- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [15 · Performance and troubleshooting](../../modules/15-performance-troubleshooting/overview.en.md)
- [Log analysis](../../recipes/log-analysis/overview.en.md)

## Sources

- [df invocation](https://www.gnu.org/software/coreutils/manual/html_node/df-invocation.html)
- [du invocation](https://www.gnu.org/software/coreutils/manual/html_node/du-invocation.html)
- [lsof(8)](https://man7.org/linux/man-pages/man8/lsof.8.html)
- [logrotate(8)](https://man7.org/linux/man-pages/man8/logrotate.8.html)
- [journald.conf(5)](https://www.freedesktop.org/software/systemd/man/latest/journald.conf.html)
- [tune2fs(8)](https://man7.org/linux/man-pages/man8/tune2fs.8.html)
