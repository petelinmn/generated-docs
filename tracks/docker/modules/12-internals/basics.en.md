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
updated: 2026-12-03
---

# Docker internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-containers-and-docker/expert.en.md#internals). Output is from real runs (Docker Engine 29.6 on Docker Desktop, WSL2).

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

## Common beginner mistakes

- ❌ Treating Docker as a "virtual machine" → ✅ processes on a shared kernel.
- ❌ Mixing up `dockerd` and `containerd` → ✅ the first is the API and networks, the second execution and images.
- ❌ Expecting identical behavior on Windows/macOS and Linux → ✅ there containers run in a Linux VM.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/expert.en.md)

## Sources

- [Docker Engine overview — Docker Docs](https://docs.docker.com/engine/)
- [containerd documentation](https://containerd.io/docs/)
- [runc repository](https://github.com/opencontainers/runc)
