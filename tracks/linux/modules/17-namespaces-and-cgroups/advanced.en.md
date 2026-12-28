---
title: "Namespaces and cgroups: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-28
---

# Namespaces and cgroups: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). A privileged Ubuntu 26.04 container, cgroup v2.

## Mounts and entering a namespace

A mount inside a mount namespace is not visible outside:

```console
$ mkdir -p /lab/m
$ unshare --mount bash -c 'mount -t tmpfs none /lab/m && touch /lab/m/secret && ls /lab/m'
secret
$ ls /lab/m | wc -l
0
```

`nsenter` runs a command in another process's namespaces — this is how containers are debugged:

```console
$ unshare --uts bash -c 'hostname boxed; exec sleep 60' &
$ sleep 1
$ P=$(pgrep -n sleep)
$ readlink /proc/$P/ns/uts /proc/self/ns/uts | uniq | wc -l
2
$ nsenter -t $P --uts hostname
boxed
$ kill $P; echo stopped
stopped
```

## User namespaces

An ordinary user can become "root" inside their own user namespace; outside it is the same unprivileged UID. Rootless containers are built on this.

```console
$ useradd -m u1 2>/dev/null; su u1 -c 'unshare --user --map-root-user bash -c "id -u; cat /proc/self/uid_map"'
0
         0       1001          1
```

The `uid_map` line: UID inside, UID outside, range length.

> ⚠️ Check: availability of unprivileged user namespaces depends on kernel and AppArmor settings (Ubuntu restricts them); the result was obtained in a privileged container.

## Process and CPU limits

`pids.max` protects against a fork bomb:

```console
$ mkdir /sys/fs/cgroup/few
$ echo 5 > /sys/fs/cgroup/few/pids.max
$ bash -c 'echo $$ > /sys/fs/cgroup/few/cgroup.procs && for i in 1 2 3 4 5 6 7 8; do sleep 2 & done; wait' 2>&1 | grep -c 'fork'
3
$ cat /sys/fs/cgroup/few/pids.events | head -1
max 3
```

`cpu.max` is a quota and a period in microseconds: `20000 100000` is 20% of one core. The process is not killed but waits:

```console
$ mkdir /sys/fs/cgroup/slow
$ echo '20000 100000' > /sys/fs/cgroup/slow/cpu.max
$ bash -c 'echo $$ > /sys/fs/cgroup/slow/cgroup.procs && exec timeout 3 sh -c "while :; do :; done"'
$ grep -E '^(usage_usec|nr_throttled)' /sys/fs/cgroup/slow/cpu.stat
usage_usec 624515
nr_throttled 31
```

In 3 seconds about 0.6 seconds of CPU were used, and `nr_throttled` counts the throttling events.

## Through systemd and Docker

Writing to cgroups by hand is usually unnecessary:

| Where | Setting | cgroup file |
|---|---|---|
| systemd | `MemoryMax=512M` | `memory.max` |
| systemd | `CPUQuota=50%` | `cpu.max` |
| systemd | `TasksMax=100` | `pids.max` |
| Docker | `--memory 512m --cpus 0.5 --pids-limit 100` | the same |
| Kubernetes | `resources.limits.memory`, `.cpu` | the same |

A one-off run with a limit: `systemd-run --scope -p MemoryMax=200M <command>`. `systemd-cgls` and `systemd-cgtop` show the group tree.

> ⚠️ Check: the systemd commands and Docker options in the table were not run here.

## Related materials

- [Expert theory](expert.en.md)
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
