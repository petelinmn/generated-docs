---
title: "Docker internals: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-28
---

# Docker internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 01](../01-containers-and-docker/expert.en.md#internals). Output is from real runs (Docker Engine 29.6 on Docker Desktop, WSL2).

## What this module is about

In previous modules a container was a black box: `docker run` started it and Docker somehow limited and isolated it. To understand the behavior of the shop in production and to analyze failures it is necessary to know what parts Docker consists of and which kernel mechanisms stand behind isolation. By the end of the module the reader can:

- name the components `docker`, `dockerd`, `containerd`, `runc` and their roles;
- explain what namespaces and control groups (cgroups) are;
- see these objects from inside a container;
- explain why on Windows and macOS containers run in a Linux virtual machine.

## The model: a chain from a command to a process and two kernel mechanisms

The command `docker run` goes through a chain: the client `docker` sends a request over the API to the daemon **`dockerd`**; it manages images, networks and volumes and hands the start to **`containerd`**; `containerd` calls **`runc`** — a program that creates the isolation and starts the process. The isolation is given by the Linux kernel. A **namespace** limits what a process sees: processes (pid), network (net), mount points (mnt), the host name (uts) and others. A **control group (cgroup)** limits how many resources it uses: memory, processor. A container is an ordinary process with these settings applied.

An analogy: the client is the customer, `dockerd` is the manager, `containerd` is the foreman and `runc` is the worker who fences the site (namespaces) and hangs meters (cgroups).

```mermaid
flowchart TD
  CLI[docker CLI] -->|API| D[dockerd]
  D --> C[containerd]
  C --> R[runc]
  R --> NS[namespaces: what the process sees]
  R --> CG[cgroups: how much it can use]
  NS --> P[container process]
  CG --> P
  P --> K[shared Linux kernel]
```

## Components

| Component | Role |
|---|---|
| `docker` (CLI) | sends commands through the API |
| `dockerd` | the daemon: images, networks, volumes, the API |
| `containerd` | manages the container lifecycle and the image store |
| `runc` | creates namespaces and cgroups and starts the process (the reference OCI runtime) |

```console
$ docker info --format 'storage={{.Driver}} runtime={{.DefaultRuntime}} cgroup={{.CgroupVersion}} os={{.OSType}}'
storage=overlayfs runtime=runc cgroup=2 os=linux
$ docker run --rm alpine:3.20 ls /proc/self/ns   # namespaces of the container process
cgroup ipc mnt net pid pid_for_children time time_for_children user uts
$ docker run --rm alpine:3.20 cat /proc/self/cgroup
0::/
$ docker run --rm alpine:3.20 sh -c 'grep " / / " /proc/self/mountinfo | cut -d" " -f9'
overlay
```

- `runtime=runc` is the default runtime; `cgroup=2` is cgroups v2; `storage=overlayfs` — in our environment images are stored by containerd with the `overlayfs` snapshotter.
- Inside the container `/proc/self/ns` has ten links: `cgroup ipc mnt net pid pid_for_children time time_for_children user uts`.
- `/proc/self/cgroup` inside shows `0::/`: the container sees its own cgroup as the root.
- The container's root file system is `overlay`: the read-only image layers plus a writable layer.

## What it means in practice

- Isolation is a property of the kernel, not of a guest OS ([module 01](../01-containers-and-docker/basics.en.md#what-the-process-sees-inside)).
- Resource limits are cgroup files ([module 01](../01-containers-and-docker/advanced.en.md#resource-limits)).
- Image layers and the writable layer are overlayfs ([module 02](../02-images-and-registries/expert.en.md#internals)).

## A scenario: namespaces and limits from inside

Three containers: `learn-a` with memory and CPU limits, `learn-b` without limits and `learn-c` joined to the process namespace of container `a` with the flag `--pid container:learn-a`. The script compares namespaces and reads cgroup files inside the containers:

`ns.sh`:

```bash
#!/usr/bin/env bash
# Look at the kernel objects behind a container: namespaces and cgroup limits.
set -u
export MSYS_NO_PATHCONV=1
docker rm -f learn-a learn-b learn-c >/dev/null 2>&1
docker run -d --name learn-a --memory 64m --cpus 0.5 alpine:3.20 sleep 120 >/dev/null
docker run -d --name learn-b alpine:3.20 sleep 120 >/dev/null
docker run -d --name learn-c --pid container:learn-a alpine:3.20 sleep 120 >/dev/null
sleep 1
ns() { docker exec "$1" readlink /proc/self/ns/pid; }
[ "$(ns learn-a)" = "$(ns learn-b)" ] && echo "a and b share a pid namespace: yes" || echo "a and b share a pid namespace: no"
[ "$(ns learn-a)" = "$(ns learn-c)" ] && echo "a and c share a pid namespace: yes" || echo "a and c share a pid namespace: no"
echo "c sees processes: $(docker exec learn-c ps -o pid,args | grep -c 'sleep 120') x 'sleep 120' (its own and a's)"
echo "b sees processes: $(docker exec learn-b ps -o pid,args | grep -c 'sleep 120') x 'sleep 120'"
echo "a memory.max: $(docker exec learn-a cat /sys/fs/cgroup/memory.max)"
echo "a cpu.max:    $(docker exec learn-a cat /sys/fs/cgroup/cpu.max)"
echo "b memory.max: $(docker exec learn-b cat /sys/fs/cgroup/memory.max)"
docker rm -f learn-a learn-b learn-c >/dev/null
```

```text
a and b share a pid namespace: no
a and c share a pid namespace: yes
c sees processes: 2 x 'sleep 120' (its own and a's)
b sees processes: 1 x 'sleep 120'
a memory.max: 67108864
a cpu.max:    50000 100000
b memory.max: max
```

### Walkthrough

- `a` and `b` have different process namespaces: each sees only its own processes (`b` — one `sleep 120`).
- `c` is joined to the namespace of `a`: the identifier matches and `c` sees two `sleep 120` — its own and the process of `a`. A container is a set of namespaces that can be shared; this is how a shared network in a Kubernetes Pod works ([Kubernetes track](../../../kubernetes/overview.en.md)).
- `memory.max` of `a` is `67108864` (64 MiB), `cpu.max` is `50000 100000`: half of the processor time (a quota of 50 ms per 100 ms period). `b` has no limit (`max`).
- Limits are ordinary cgroup files: a process inside the container sees them and `runc` sets them at start.

## When to use what

| Question | Where to look | Does not suit, better |
|---|---|---|
| why a container cannot write a file | permissions and the file system of the container ([module 08](../08-image-optimization-and-security/basics.en.md)) | looking in `dockerd` |
| a container was killed for memory | cgroup and `OOMKilled` ([module 10](../10-runtime-configuration/basics.en.md)) | looking for a leak without checking the limit |
| strong isolation of untrusted code is needed | a virtual machine or a sandbox (gVisor, Kata) | an ordinary container: the kernel is shared |
| another run environment | another OCI-compatible runtime | changing images |

Comparison with analogues: Podman runs containers without a permanent daemon and Kubernetes works directly with `containerd` or CRI-O without `dockerd`. Images stay the same: their format is standardized (OCI). Kernel mechanisms are covered in more detail in the [Linux track](../../../linux/overview.en.md).

## Try it yourself

1. Start a container with `--net container:learn-a`. What does it share with `learn-a` in the network?
2. What will `memory.max` be with `--memory 1g`?
3. Why does `uname -s` in a container on Windows print `Linux`?

<details>
<summary>Answers</summary>

1. The whole network namespace: one host name and the same IP address (checked by running: both containers showed one address and name).
2. `1073741824` (1024 × 1024 × 1024 bytes).
3. Docker Desktop runs containers in a lightweight Linux virtual machine (WSL2) and the shared kernel is the kernel of that machine ([module 01](../01-containers-and-docker/basics.en.md)).

</details>

## Common beginner mistakes

- ❌ Treating Docker as a "virtual machine" → ✅ processes on a shared kernel.
- ❌ Mixing up `dockerd` and `containerd` → ✅ the first is the API and networks, the second execution and images.
- ❌ Expecting identical behavior on Windows/macOS and Linux → ✅ there containers run in a Linux VM.

## Summary

- The start chain: `docker` → `dockerd` → `containerd` → `runc`; the last one creates the isolation.
- Namespaces determine what a process sees; containers can share them (`--pid container:…`, `--net container:…`).
- Control groups limit resources: limits are visible as the files `memory.max` and `cpu.max`.
- A container is a process on a shared kernel; on Windows and macOS the kernel belongs to a Linux virtual machine.
- The OCI standardizes the image format and the run environment so components are replaceable.

**Next:** which threats remain with a shared kernel and how to reduce them — in [module 13](../13-security-deep-dive/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/expert.en.md)

## Sources

- [Docker Engine overview — Docker Docs](https://docs.docker.com/engine/)
- [containerd documentation](https://containerd.io/docs/)
- [runc repository](https://github.com/opencontainers/runc)
