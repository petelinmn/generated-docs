---
title: "Performance and troubleshooting: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-07
---

# Performance and troubleshooting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Tool reference

| Area | Tools |
|---|---|
| CPU | `uptime`, `top`, `mpstat -P ALL`, `pidstat -u`, `perf` |
| Memory | `free`, `vmstat`, `pidstat -r`, `slabtop`, `/proc/<pid>/status` |
| Disk | `df`, `du`, `iostat -x`, `iotop`, `pidstat -d` |
| Network | `ss -s`, `ss -tlnp`, `sar -n DEV`, `tcpdump` |
| Process | `strace`, `ltrace`, `lsof`, `/proc/<pid>/{fd,limits,stack}` |
| History | `sar` (if sysstat collection is enabled), the journal |
| Resource pressure | `/proc/pressure/{cpu,memory,io}` (PSI) |

Process states: `R` running, `S` sleeping, `D` uninterruptible sleep, `T` stopped, `Z` zombie, `I` idle kernel thread.

> ⚠️ Check: `perf`, `iotop`, `slabtop`, `sar`, `tcpdump` and PSI were not run here; their purpose is taken from the documentation.

## Internals

These utilities read `/proc` and `/sys`: counters accumulate since boot, and the tools compute differences between two samples, which is why "the first line is the average since boot". Load average is an exponentially damped average, so it reacts with a delay. When memory is short the kernel first drops the cache and swaps pages out, and if that is not enough the OOM killer picks a process and kills it with `SIGKILL`.

## Gotchas

A **zombie** cannot be killed: it has already exited and waits for its parent to collect the status.

```console
$ (sleep 1 & exec sleep 20) &
$ sleep 3
$ ps -o stat,comm --ppid $!
STAT COMMAND
Z    sleep
```

- **Little `free`** is normal: memory is used by the cache.
- **Load 8** on 16 cores and on 2 cores are different situations.
- **A process in `D`** does not react even to `SIGKILL` until it returns from the wait.
- **`%CPU` in `ps`** is the average over the process's life, in `top` over the interval.
- **Measurements inside a container** show host resources; limits are in the cgroup.

## Trade-offs

- **`strace`** is simple and detailed but expensive; **eBPF** (`bpftrace`, BCC) is cheaper but needs privileges and a recent kernel.
- **One-off troubleshooting** does not replace monitoring with history (Prometheus + node_exporter).
- **Adding resources** is faster than finding the cause, but only postpones a leak.

## Interview questions

<details><summary>1. What is load average?</summary>

The average number of tasks running, runnable or in uninterruptible sleep over 1/5/15 minutes.

→ [basics](basics.en.md#load-and-cpu)

</details>

<details><summary>2. Load is high, the CPU idle. Where to look?</summary>

At I/O: tasks in the `D` state.

→ [basics](basics.en.md#load-and-cpu)

</details>

<details><summary>3. Why does `free` show little free memory?</summary>

Memory is used by the cache; `available` matters.

→ [basics](basics.en.md#memory)

</details>

<details><summary>4. "No space left" but `df -h` shows free space. Why?</summary>

Inodes may be exhausted: `df -i`.

→ [basics](basics.en.md#disk)

</details>

<details><summary>5. What do `si` and `so` mean in vmstat?</summary>

Swapping in and out.

→ [advanced](advanced.en.md#vmstat)

</details>

<details><summary>6. What is `strace -f` for?</summary>

To follow child processes too.

→ [advanced](advanced.en.md#strace)

</details>

<details><summary>7. A file was deleted but space was not freed. Why?</summary>

A process holds it open; `lsof +L1`.

→ [advanced](advanced.en.md#lsof)

</details>

<details><summary>8. What does state `D` mean?</summary>

Uninterruptible sleep, usually I/O.

→ [expert](expert.en.md#tool-reference)

</details>

<details><summary>9. How to remove a zombie?</summary>

The parent must call `wait`; or terminate the parent.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Who kills processes when memory runs out?</summary>

The kernel's OOM killer, with `SIGKILL`.

→ [expert](expert.en.md#internals)

</details>

<details><summary>11. Why is eBPF better than strace in production?</summary>

Far lower overhead.

→ [expert](expert.en.md#trade-offs)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [06 · Processes](../../modules/06-processes/overview.en.md)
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
