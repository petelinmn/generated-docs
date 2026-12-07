---
title: "Namespaces and cgroups: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-07
---

# Namespaces and cgroups: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## cgroup v2 file reference

| File | Purpose |
|---|---|
| `cgroup.procs` | the group's processes; writing a PID moves a process |
| `cgroup.controllers`, `cgroup.subtree_control` | controllers available and enabled for children |
| `memory.current`, `memory.max`, `memory.high` | usage, hard and soft limit |
| `memory.min`, `memory.low` | protection from reclaim |
| `memory.events` | counters `high`, `max`, `oom`, `oom_kill` |
| `cpu.max`, `cpu.weight` | quota and relative weight (100 by default) |
| `cpu.stat` | `usage_usec`, `nr_throttled`, `throttled_usec` |
| `pids.max`, `pids.current` | limit and number of tasks |
| `io.max`, `io.weight` | I/O limits |
| `*.pressure` | PSI: how long tasks waited for the resource |

System calls: `clone`, `unshare`, `setns`.

## Internals

A container runtime essentially does this: creates new namespaces (`clone` with flags), puts the process into a cgroup with limits, switches the root file system (`pivot_root`) to the image layers, sets up networking (a `veth` pair), drops capabilities, enables seccomp and `exec`s the application. The kernel has no separate "container" object.

## Gotchas

- **`unshare --pid` without `--fork`** does not work as expected: only children get the new namespace.
- **Without `--mount-proc`** `ps` reads the old `/proc` and shows all processes.
- **PID 1** gets no default signal actions: without a handler `SIGTERM` is ignored.
- **`free` and `nproc` in a container** show the host, not the limits.
- **A group with processes cannot enable controllers for children** (except the root).
- **A cgroup directory is removed with `rmdir`** only when it has no processes.
- **CPU throttling** raises latency even at low average load.

## Trade-offs

- **Containers** are lighter than virtual machines but share the kernel: a kernel vulnerability affects all.
- **gVisor, Kata** strengthen isolation at a performance cost.
- **A hard CPU limit** gives predictability, **a weight** uses idle cores.
- **cgroup v1** is obsolete; new systems use v2.

## Interview questions

<details><summary>1. How do namespaces differ from cgroups?</summary>

The former restrict visibility, the latter resource usage.

→ [basics](basics.en.md#kinds-of-namespaces)

</details>

<details><summary>2. Which namespace gives separate ports?</summary>

`net`.

→ [basics](basics.en.md#kinds-of-namespaces)

</details>

<details><summary>3. What is visible in a new PID namespace?</summary>

Only its processes; the first gets PID 1.

→ [basics](basics.en.md#unshare)

</details>

<details><summary>4. What does exit code 137 mean?</summary>

The process was killed by `SIGKILL`, often due to OOM.

→ [basics](basics.en.md#cgroups)

</details>

<details><summary>5. What is `nsenter` for?</summary>

Running a command in another process's namespaces.

→ [advanced](advanced.en.md#mounts-and-entering-a-namespace)

</details>

<details><summary>6. What are rootless containers based on?</summary>

User namespaces.

→ [advanced](advanced.en.md#user-namespaces)

</details>

<details><summary>7. What does `cpu.max` = `50000 100000` mean?</summary>

At most half a core per 100 ms period.

→ [advanced](advanced.en.md#process-and-cpu-limits)

</details>

<details><summary>8. Does the kernel have a "container" object?</summary>

No: it is a combination of namespaces, cgroups and more.

→ [expert](expert.en.md#internals)

</details>

<details><summary>9. Why does an app with PID 1 ignore `SIGTERM`?</summary>

Default actions do not apply to PID 1.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why `--mount-proc`?</summary>

So `ps` sees the new `/proc`.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. The main difference between a container and a VM?</summary>

A shared kernel.

→ [expert](expert.en.md#trade-offs)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [06 · Processes and signals](../../modules/06-processes/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [Kubernetes: resources and QoS](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Docker: containers](../../../docker/modules/01-containers-and-docker/overview.en.md)

## Sources

- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [cgroups(7)](https://man7.org/linux/man-pages/man7/cgroups.7.html)
- [unshare(1)](https://man7.org/linux/man-pages/man1/unshare.1.html)
- [nsenter(1)](https://man7.org/linux/man-pages/man1/nsenter.1.html)
- [Control Group v2](https://docs.kernel.org/admin-guide/cgroup-v2.html)
- [user_namespaces(7)](https://man7.org/linux/man-pages/man7/user_namespaces.7.html)
