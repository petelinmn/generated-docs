---
title: "Namespaces and cgroups: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-07
---

# Namespaces and cgroups: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run in a privileged disposable Ubuntu 26.04 container: `unshare` and writing to cgroups need root. Do not repeat the cgroup experiments on a working machine.

## Kinds of namespaces

| Namespace | Isolates |
|---|---|
| `mnt` | mount points |
| `pid` | process numbers |
| `net` | interfaces, ports, routes |
| `uts` | the host name |
| `ipc` | queues and shared memory |
| `user` | users and their privileges |
| `cgroup` | the view of the cgroup tree |
| `time` | monotonic clocks |

Every process belongs to one namespace of each kind:

```console
$ ls -l /proc/self/ns | awk 'NR>1 {print $9, $11}'
cgroup cgroup:[4026535780]
ipc ipc:[4026535651]
mnt mnt:[4026535649]
net net:[4026535781]
pid pid:[4026535779]
pid_for_children pid:[4026535779]
time time:[4026535851]
time_for_children time:[4026535851]
user user:[4026531837]
uts uts:[4026535650]
```

## unshare

A host name inside a new UTS namespace does not affect the outer one:

```console
$ hostname outer
$ unshare --uts bash -c 'hostname inner; echo "inside: $(hostname)"'
inside: inner
$ echo "outside: $(hostname)"
outside: outer
```

In a new PID namespace the command sees only itself and gets PID 1:

```console
$ unshare --pid --fork --mount-proc ps -o pid,comm
    PID COMMAND
      1 ps
```

A new network namespace contains only a down loopback:

```console
$ unshare --net ip -br link
lo               DOWN           00:00:00:00:00:00 <LOOPBACK> 
```

## Cgroups

A group is a directory; controllers and membership are read from files:

```console
$ cat /sys/fs/cgroup/cgroup.controllers
cpuset cpu io memory hugetlb pids rdma
$ cat /proc/self/cgroup
0::/init
```

A memory limit: a process exceeding it is killed (code 137 = 128 + SIGKILL).

```console
$ mkdir /sys/fs/cgroup/demo
$ echo 20M > /sys/fs/cgroup/demo/memory.max
$ echo 0 > /sys/fs/cgroup/demo/memory.swap.max
$ cat /sys/fs/cgroup/demo/memory.max
20971520
$ bash -c 'echo $$ > /sys/fs/cgroup/demo/cgroup.procs && head -c 100M /dev/zero | tail > /dev/null'; echo "exit=$?"
bash: line 1:   521 Broken pipe                head -c 100M /dev/zero
       522 Killed                     | tail > /dev/null
exit=137
$ grep oom_kill /sys/fs/cgroup/demo/memory.events
oom_kill 1
```

## Related materials

- [Advanced theory](advanced.en.md)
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
