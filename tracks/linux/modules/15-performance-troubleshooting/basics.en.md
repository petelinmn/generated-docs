---
title: "Performance and troubleshooting: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-28
---

# Performance and troubleshooting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

The output was obtained in an Ubuntu 26.04 container. Inside a container `nproc`, `free` and load average reflect the host (or its VM), not the container's limits.

## What this module is about

"The server is slow" is not a diagnosis: the cause may be the processor, memory or the disk, and they are cured differently. The module gives a method: first determine which resource is exhausted, then find the process that occupies it. It builds on [processes](../06-processes/basics.en.md) and [disks](../13-storage-and-disks/basics.en.md): the notions of a process, its state and free space are applied here in practice.

By the end of the module the reader can:

- read the load average and the `vmstat` columns (`r`, `b`, `us`, `sy`, `id`, `wa`);
- tell a lack of processor, memory and disk I/O apart;
- find the culprit process through `ps` and `top`;
- understand that `free` and `available` are not the same thing.

## Load and CPU

```console
$ nproc
12
$ cat /proc/loadavg | awk '{print "load:", $1, $2, $3}'
load: 1.69 1.10 0.92
$ uptime | sed 's/.*load average/load average/'
load average: 1.69, 1.10, 0.92
```

Compare load average with the number of cores: a value above the core count means a queue. On Linux it also includes tasks in uninterruptible sleep (usually disk), so high load with an idle CPU is a reason to look at I/O. Who eats the CPU:

```console
$ yes > /dev/null & yes > /dev/null &
$ sleep 3
$ ps -eo pid,stat,%cpu,comm --sort=-%cpu | head -3
    PID STAT %CPU COMMAND
    650 R    99.3 yes
    651 R    99.0 yes
$ top -b -n 1 | sed -n '/PID USER/,+2p' | awk '{print $1, $8, $9, $12}'
PID S %CPU COMMAND
650 R 100.0 yes
651 R 100.0 yes
$ pkill yes; echo stopped
stopped
```

## Memory

```console
$ free -h
               total        used        free      shared  buff/cache   available
Mem:            31Gi       3.7Gi        21Gi        85Mi       6.2Gi        27Gi
Swap:          8.0Gi       268Ki       8.0Gi
$ grep -E '^(MemTotal|MemAvailable|Cached|SwapTotal):' /proc/meminfo
MemTotal:       32736452 kB
MemAvailable:   28835988 kB
Cached:          5455832 kB
SwapTotal:       8388608 kB
```

`buff/cache` is the file cache; the kernel gives it back when memory is short. Look at `available`.

## Disk

```console
$ df -h / | awk '{print $2, $3, $4, $5, $6}'
Size Used Avail Use% Mounted
1007G 48G 909G 5% /
$ df -i / | awk '{print $2, $3, $4, $5, $6}'
Inodes IUsed IFree IUse% Mounted
67108864 582446 66526418 1% /
$ mkdir -p /lab/data && head -c 30M /dev/zero > /lab/data/big.bin
$ du -sh /lab/data
31M	/lab/data
$ du -ah /lab | sort -rh | head -3
31M	/lab/data
31M	/lab
30M	/lab/data/big.bin
```

`df` shows file system usage, `du` the size of directories. `df -i` checks inodes: thousands of small files may exhaust them while gigabytes are free.

## An analogy: a restaurant kitchen

Dishes are served slowly. There are three causes: there are not enough cooks (processor), there is not enough table space for prep (memory), or everyone waits for products to arrive from the warehouse (disk). It is useless to hire cooks if they stand waiting for the warehouse. So first you look at what the cooks are doing: working, waiting or idle, and only then look for which dish holds the kitchen up.

```mermaid
flowchart TD
    S["it is slow"] --> V["vmstat 1"]
    V -->|"r high, id low"| C["CPU: ps/top by %CPU"]
    V -->|"b > 0, wa high"| D["disk: processes in state D"]
    V -->|"si/so non-zero"| M["memory: free, ps by RSS"]
```

## A scenario: three different causes of "it is slow"

Each cause gets its own load, and after each one the same "snapshot" is taken: a `vmstat` line (after 3 seconds of observation) and the two most active processes from `ps`. The function `snap` prints `r` (processes queued for the processor), `b` (processes in uninterruptible wait, usually disk), free memory, swap traffic (`si/so`) and processor percentages: `us` — user code, `sy` — kernel, `id` — idle, `wa` — I/O wait. The scenario runs in an Ubuntu 26.04 container with `procps` and `python3-minimal` installed (`apt-get install -y procps python3-minimal`); the numbers on another machine will differ:

```bash
mkdir -p /lab; cd /lab
snap() { vmstat 1 3 | tail -1 | awk '{print "r="$1, "b="$2, "free="$4, "si/so="$7"/"$8, "us="$13, "sy="$14, "id="$15, "wa="$16}'; ps -eo stat,%cpu,%mem,comm --sort=-%cpu | sed -n '2,3p'; }
echo "=== idle"; snap
echo "=== CPU hog"
yes > /dev/null & P1=$!; yes > /dev/null & P2=$!
snap; kill $P1 $P2; wait 2>/dev/null
echo "=== disk hog"
(while :; do dd if=/dev/zero of=/lab/io.bin bs=1M count=200 oflag=dsync status=none; done) & P3=$!
sleep 1; snap; kill $P3; pkill dd; wait 2>/dev/null
echo "=== memory hog"
python3 -c "
import time
a = bytearray(1500*1024*1024)
for i in range(0, len(a), 4096): a[i] = 1
time.sleep(5)" 2>/dev/null &
sleep 3; free -m | awk 'NR==2{print "used="$3"M available="$7"M"}'; ps -eo rss,comm --sort=-rss | sed -n '2p'; wait 2>/dev/null
free -m | awk 'NR==2{print "after: used="$3"M available="$7"M"}'
```

```text
=== idle
r=0 b=0 free=23953620 si/so=0/0 us=4 sy=3 id=93 wa=0
Ss    0.1  0.0 bash
R     0.0  0.0 ps
=== CPU hog
r=2 b=0 free=23950212 si/so=0/0 us=2 sy=12 id=85 wa=0
R    99.5  0.0 yes
R    99.5  0.0 yes
=== disk hog
r=0 b=1 free=23767840 si/so=0/0 us=4 sy=4 id=89 wa=4
Dl   22.9  0.0 dd
Ss    0.1  0.0 bash
=== memory hog
used=4168M available=27762M
1545120 python3
after: used=2681M available=29249M
```

### Walkthrough

- At idle `id=93`, `r=0`, `b=0`: there is no queue, nobody's process occupies resources. This is the point of comparison.
- Two `yes` loops gave `r=2`: two processes are ready to work, and both show `99.5%` CPU in state `R` (running). The machine is still 85% idle because it has 12 cores and two are busy, about a sixth. So `r` is compared with the number of cores from `nproc`, not with an abstract "a lot". The high `sy` is explained by the fact that `yes > /dev/null` spends almost all its time on write system calls.
- A disk write with `oflag=dsync` shows a different picture: `b=1`, `wa=4`, and `dd` has state `Dl`, where `D` means uninterruptible I/O wait. The CPU is free (`id=89`), `dd` uses only 22.9%, and the "load" grows because of the queue to the disk. When load average is high while the processor idles, look for processes in `D`.
- The `python3` process took 1.5 GB (`RSS` 1545120 KB) and raised `used` by about as much; after it finished, `used` returned to 2681M. `available` is an estimate of memory that can be handed out without swapping (counting the file cache), so it is `available` that is watched, not `free`. A worrying sign of a memory shortage is a non-zero `so` (writing to swap) and a growing `si`.
- In a container these figures belong to the host (or the Docker virtual machine), not to the container's limits: limits are visible in [cgroups](../17-namespaces-and-cgroups/basics.en.md).

## How to read load average and top

The three numbers of load average are the mean number of processes in the queue over the last 1, 5 and 15 minutes. The value depends on the number of cores: on a 12-core machine a load of 12 means full utilisation, while on one core the same figure is a queue of twelve. Comparing the three numbers shows the trend: `5.0 2.0 1.0` — the load is growing, `1.0 2.0 5.0` — it is falling. In Linux this value includes not only processes ready to run but also those waiting for I/O (state `D`), so load average alone does not say that the processor is to blame.

The `top` command shows the same data live. The header has the load and a summary of the processor (`us`, `sy`, `id`, `wa`, as in `vmstat`) and memory, below are processes sorted by `%CPU`. The `M` key sorts by memory, `1` shows each core separately, `q` quits. For scripts and writing to a file, batch mode `top -b -n 1` fits, as does `ps -eo ... --sort=...`.

## What to do after the diagnosis

The diagnosis determines the action. With a processor shortage, first look for unjustified work: a looping process, an excess request, an inefficient database query. Only then add cores or limit the process (`nice`, `renice`, cgroups). With disk wait, check whether someone writes too much (verbose logs, temporary files), and only then change the disk or cache. With a memory shortage, look for a leak by the growth of one process's `RSS` over time: if it grows without a plateau it is a leak, and a restart only postpones the problem. When memory does run out, the kernel turns on the OOM killer and terminates the most "expensive" process; a line `Out of memory: Killed process` remains in the kernel log ([advanced theory](advanced.en.md)). One change at a time and a repeated measurement after it show whether it helped.

## When to use what

| Symptom | Where to look | What to do |
|---|---|---|
| `r` above the number of cores, `id` near 0 | `ps --sort=-%cpu`, `top` | optimise or limit the process |
| load high, `id` high, `b > 0` | processes in state `D`, `wa` | look for a slow disk or network |
| `so` non-zero, `available` low | `ps --sort=-rss`, `free` | a leak or a memory shortage |
| `df` 100% | `du -ah \| sort -h` ([disks](../13-storage-and-disks/basics.en.md)) | remove the excess |
| `df` shows free space but writes fail | `df -i` | inodes exhausted |
| unclear what a process does | `strace -p`, `lsof -p` | ([advanced theory](advanced.en.md)) |

Comparison: the console tools `vmstat`, `top` and `ps` are everywhere and suit a quick look. For history and graphs, observability systems are taken: metrics and alerts in [Prometheus and Grafana](../../../observability/overview.en.md), in Kubernetes `kubectl top` ([troubleshooting](../../../kubernetes/modules/21-troubleshooting/basics.en.md)). The console answers "what is happening now", monitoring answers "what happened yesterday at three in the night".

## Try it yourself

1. With which combination of `r`, `b` and `id` is the problem the disk, not the processor?
2. Why did two processes at 99% CPU occupy only about 15% of the machine?
3. Why should `free` not be taken as "free memory" when deciding about a shortage?

<details>
<summary>Answers</summary>

1. When `b` is above zero, `wa` is noticeable and `id` is high, and the processes are in state `D`: they wait for I/O while the cores are free. Adding processor will not help.
2. The percentage in `ps` is per core: 99% is one whole core. On 12 cores two processes give about `2/12`, that is roughly 17% of the machine, and `id=85`.
3. Part of memory is taken by the file cache, which the kernel gives back when needed. The real reserve is shown by `available` (27762M in the scenario against a `free` of about 23 GB).

</details>

## Summary

- Diagnosis starts with the question of which resource is exhausted: processor, memory or disk.
- `vmstat 1` gives a summary: `r` — the CPU queue, `b` — I/O wait, `id` and `wa` — idle and wait, `si/so` — swap.
- Load average is compared with the number of cores (`nproc`); a high load with a free CPU points to processes in state `D`.
- For memory, `available` is watched, not `free`; for disk, `df`, `du` and `df -i`.
- The culprit is found through `ps --sort=-%cpu` or `--sort=-rss` and `top`.

**Next:** the server runs fast, and it remains to protect it. [Module 16](../16-security/basics.en.md) covers basic security: users, permissions, firewall and updates.

## Related materials

- [Advanced theory](advanced.en.md)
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
