---
title: "Performance and troubleshooting"
lang: en
track: linux
kind: module
doc: overview
slug: 15-performance-troubleshooting
part: 3
levels: [1, 2, 3, 4]
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-28
---

# Performance and troubleshooting

🌐 [Русский](overview.ru.md) · **English**

> Module: how to find out why a server is slow — load, memory, disk, system calls and open files.

## In short

Troubleshooting starts with four resources: **CPU, memory, disk, network**. For a first look use `uptime` (load average), `top`, `free`, `df`. For dynamics use `vmstat`, `iostat`, `pidstat` from the sysstat package. To see what a particular process does, use `strace` (system calls) and `lsof` (open files and sockets). A useful scheme is the USE method: for every resource check utilisation, saturation (queues) and errors.

## Key ideas

- Load average is the average number of tasks running or waiting (including uninterruptible sleep) over 1, 5 and 15 minutes.
- Free memory means `available`, not `free`: the cache can be reclaimed.
- A disk can run out of bytes and of inodes.
- `vmstat`: the `r`, `b`, `si`, `so`, `wa` columns show saturation.
- `strace` shows what a program asks the kernel and what it gets back.
- A deleted but open file still occupies space.

## Minimal example

```console
$ sleep 300 > /lab/held.log &
$ lsof /lab/held.log | awk '{print $1, $4, $9}'
COMMAND FD NAME
sleep 1w /lab/held.log
$ rm /lab/held.log
$ lsof +L1 | awk '{print $1, $4, $8, $10, $11}'
COMMAND FD NLINK NAME 
sleep 1w 0 /lab/held.log (deleted)
$ ls -l /proc/$(pgrep -n sleep)/fd | awk '/held/ {print $9, $10, $11, $12}'
1 -> /lab/held.log (deleted)
$ kill $(pgrep -n sleep); echo stopped
stopped
```

## When to use and when not

| Symptom | Where to start |
|---|---|
| Everything is slow | `uptime`, `vmstat 1`, `top` |
| A process was killed | `journalctl -k` (OOM) |
| "No space left" | `df -h`, `df -i`, `lsof +L1` |
| A program fails silently | `strace -f` |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | load average, CPU, memory, disk |
| [2. Advanced theory](advanced.en.md) | vmstat, iostat, strace, lsof, a method for finding the cause |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 15-performance-troubleshooting level 5` |
| 6. Tests | not created yet — `/learn linux 15-performance-troubleshooting level 6` |

## Related materials

- [06 · Processes](../../modules/06-processes/overview.en.md)
- module 17 of the roadmap (Namespaces and cgroups)
- [Kubernetes: troubleshooting](../../../kubernetes/modules/21-troubleshooting/overview.en.md)
- [Recipe: log analysis](../../recipes/log-analysis/overview.en.md)
- [Recipe: the disk is full](../../recipes/disk-full-troubleshooting/overview.en.md)
