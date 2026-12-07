---
title: "Performance and troubleshooting: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-07
---

# Performance and troubleshooting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Ubuntu 26.04, the sysstat, strace and lsof packages.

## vmstat

```console
$ vmstat 1 3
procs -----------memory---------- ---swap-- -----io---- -system-- -------cpu-------
 r  b   swpd   free   buff  cache   si   so    bi    bo   in   cs us sy id wa st gu
 2  0    268 22736620 508616 6009884    0    0  2062  1232 21120   31  3  4 93  0  0  0
 0  0    268 22728252 508636 6009980    0    0     0   328 19246 34089  3  3 94  0  0  0
 0  0    268 22730288 508660 6009984    0    0     0   196 21909 39247  3  4 93  0  0  0
```

The first line is the average since boot, skip it. `r` is tasks queued for CPU, `b` tasks in uninterruptible sleep, `si`/`so` swapping, `us`/`sy`/`id`/`wa` shares of CPU time.

## iostat, mpstat, pidstat

```console
$ iostat -c | sed -n '/avg-cpu/,+1p'
avg-cpu:  %user   %nice %system %iowait  %steal   %idle
           3.09    0.00    3.52    0.47    0.00   92.92
$ mpstat 1 1 | tail -2
06:35:37     all    2.34    0.00    1.92    0.08    0.00    0.75    0.00    0.00    0.00   94.90
Average:     all    2.34    0.00    1.92    0.08    0.00    0.75    0.00    0.00    0.00   94.90
```

`iostat -x 1` adds per-disk latencies (`r_await`, `w_await`), queue length (`aqu-sz`) and `%util`. `pidstat` breaks it down per process:

```console
$ yes > /dev/null &
$ pidstat -u 1 2 | grep -E 'UID|yes' | tail -2
Average:      UID       PID    %usr %system  %guest   %wait    %CPU   CPU  Command
Average:        0       721    2.00   97.50    0.00    0.00   99.50     -  yes
$ pkill yes; echo stopped
stopped
```

> ⚠️ Check: on SSDs and arrays 100% `%util` does not mean saturation; look at latencies (man iostat). Disk statistics inside a Docker Desktop container belong to the virtual machine.

## strace

`strace` intercepts system calls. A filter by file keeps only what matters:

```console
$ echo hello > /lab/greeting.txt
$ strace -e trace=openat,read,write -P /lab/greeting.txt cat /lab/greeting.txt
openat(AT_FDCWD, "/lab/greeting.txt", O_RDONLY|O_CLOEXEC) = 3
hello
+++ exited with 0 +++
```

A typical case: a program fails and prints nothing.

```console
$ printf '%s\n' '#!/bin/sh' 'exec cat /etc/myapp/config.yaml > /dev/null 2>&1' > /lab/app.sh && chmod +x /lab/app.sh
$ /lab/app.sh; echo "exit=$?"
exit=1
$ strace -f -e trace=%file /lab/app.sh 2>&1 | grep config.yaml | grep -v execve | sed 's/^\[pid *[0-9]*\] //'
statx(AT_FDCWD, "/etc/myapp/config.yaml", AT_STATX_SYNC_AS_STAT, STATX_ALL, 0x7fff4da8caf0) = -1 ENOENT (No such file or directory)
```

`ENOENT` names the missing file. `-f` follows child processes, `-p <pid>` attaches to a running one. A summary of calls:

```console
$ strace -c -f dd if=/dev/zero of=/dev/null bs=1 count=2000 2>&1 | grep -E 'calls|read|write|total' | head -6
% time     seconds  usecs/call     calls    errors syscall
 16.43    0.022992          11      2019           read
 16.38    0.022921          11      2006           write
  0.00    0.000000           0         2           pread64
  0.00    0.000000           0         1           readlink
100.00    0.139911          33      4213        10 total
```

> ⚠️ Check: `strace` slows a process down considerably, and ptrace may be forbidden in containers and hardened systems. Use it carefully in production; alternatives are `perf` and eBPF tools.

## lsof

`lsof` shows who holds a file. A deleted open file (`+L1`) occupies space until the process closes the descriptor:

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

Also: `lsof -i :8000` shows who listens on a port, `lsof -p <pid>` everything a process has open.

## A method for finding the cause

1. What exactly is slow and since when; what changed.
2. `journalctl -p err -b`, `dmesg -T` for errors and OOM.
3. `uptime`, `vmstat 1`, `free`, `df`: which resource is saturated.
4. `pidstat`, `top`: which process.
5. `strace`, `lsof`, application logs: why.
6. One change at a time, then measure again.

## Related materials

- [Expert theory](expert.en.md)
- module 07 of the roadmap (Processes and signals)
- module 17 of the roadmap (Namespaces and cgroups)
- [Kubernetes: troubleshooting](../../../kubernetes/modules/21-troubleshooting/overview.en.md)

## Sources

- [proc_loadavg(5)](https://man7.org/linux/man-pages/man5/proc_loadavg.5.html)
- [free(1)](https://man7.org/linux/man-pages/man1/free.1.html)
- [vmstat(8)](https://man7.org/linux/man-pages/man8/vmstat.8.html)
- [iostat(1)](https://man7.org/linux/man-pages/man1/iostat.1.html)
- [strace(1)](https://man7.org/linux/man-pages/man1/strace.1.html)
- [lsof(8)](https://man7.org/linux/man-pages/man8/lsof.8.html)
- [The USE method](https://www.brendangregg.com/usemethod.html)
