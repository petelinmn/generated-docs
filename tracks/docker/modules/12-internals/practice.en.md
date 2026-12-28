---
title: "Practicum: how a container works"
lang: en
track: docker
kind: module
doc: practice
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-28
---

# Practicum: how a container works

🌐 [Русский](practice.ru.md) · **English**

Namespaces, cgroups, the overlay file system, shared namespaces and the start-up lifecycle. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

```bash
docker pull -q alpine:3.20
docker info --format 'storage={{.Driver}} runtime={{.DefaultRuntime}} cgroup={{.CgroupVersion}} os={{.OSType}}'
```

```text
docker.io/library/alpine:3.20
storage=overlayfs runtime=runc cgroup=2 os=linux
```

## Part 1. Namespaces and cgroups from inside

```bash
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 ls /proc/self/ns
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 cat /proc/self/cgroup
MSYS_NO_PATHCONV=1 docker run --rm --memory 64m alpine:3.20 cat /sys/fs/cgroup/memory.max
MSYS_NO_PATHCONV=1 docker run --rm --cpus 0.5 alpine:3.20 cat /sys/fs/cgroup/cpu.max        # quota and period, us
```

```text
cgroup
ipc
mnt
net
pid
pid_for_children
time
time_for_children
user
uts
0::/
67108864
50000 100000
```

**Check:** the limits of `docker run` are values of cgroup files.

## Part 2. A file system made of layers

```bash
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 sh -c 'grep " / / " /proc/self/mountinfo | cut -d" " -f9'
docker run --name learn-fs alpine:3.20 sh -c 'echo x > new.txt; rm etc/motd'
docker diff learn-fs                                 # A added, C changed, D deleted: the writable layer
docker rm learn-fs
```

```text
overlay
C /etc
D /etc/motd
A /new.txt
learn-fs
```

## Part 3. Shared namespaces

```bash
docker run -d --name learn-main alpine:3.20 sleep 300
docker run --rm --pid container:learn-main --network container:learn-main alpine:3.20 ps    # sees the other container
```

```text
<id>
PID   USER     TIME  COMMAND
    1 root      0:00 sleep 300
    7 root      0:00 ps
```

## Part 4. A namespace by hand

⚠️ Проверить: the command starts a privileged container and was not run here. Use it in a disposable environment only.

```bash
docker run --rm --privileged alpine:3.20 unshare --pid --fork --mount-proc ps     # a new PID namespace: ps is PID 1
```

## Part 5. The start-up lifecycle

```bash
docker create --name learn-life alpine:3.20 echo done
docker inspect -f '{{.State.Status}}' learn-life
docker start -a learn-life
docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-life
docker events --since 1m --until 0s --filter container=learn-life --format '{{.Action}}'
```

```text
<id>
created
done
exited exit=0
create
attach
start
die
```

**Check:** the events come in the order `create`, `attach`, `start`, `die`.

## Cleaning up

```bash
docker rm -f learn-main learn-life
```

```text
learn-main
learn-life
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
