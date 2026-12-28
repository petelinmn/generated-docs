---
title: "Docker internals"
lang: en
track: docker
kind: module
doc: overview
slug: 12-internals
part: 3
levels: [1, 2, 3, 4]
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-28
---

# Docker internals

🌐 [Русский](overview.ru.md) · **English**

> A container is a process with a set of namespaces, a cgroup and a layered file system; Docker merely puts it all together.

## In short

Docker is a client, the `dockerd` daemon, the `containerd` manager and the low-level runtime `runc`. A container is built from four Linux kernel bricks: **namespaces** (what a process sees), **cgroups** (how many resources it gets), **overlayfs** (a layered file system) and **capabilities/seccomp** (what is allowed). The image and runtime formats are standardized by OCI.

## Key ideas

- **Architecture:** `docker` (CLI) → `dockerd` → `containerd` → `runc`.
- **Namespaces:** a container process has its own `pid`, `net`, `mnt`, `uts`, `ipc`, `user`, `cgroup`, `time`.
- **cgroups v2:** a single hierarchy; from inside the container the process sees the root (`0::/`).
- **overlayfs:** the container's root FS is an `overlay` of the image layers and a writable layer.
- **Sharing a namespace:** `--network container:name` — a shared `net`.
- **OCI:** the image, runtime and distribution specifications.

## Minimal example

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

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | Why to know the internals |
|---|---|
| Debugging "strange" container behavior | understand what is isolated and what is shared |
| Security | isolation boundaries and their weak points |
| Choosing between Docker, Podman, containerd | understanding the shared components |

- ❌ Do not rely on internals details in application code: they depend on the version.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | components, namespaces, cgroups, overlayfs in practice |
| [2. Advanced theory](advanced.en.md) | shared namespaces, `unshare`, the start-up lifecycle |
| [3. Expert theory](expert.en.md) | reference, OCI, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 12-internals level 5` |
| 6. Tests | not created yet — `/learn docker 12-internals level 6` |

## Related materials

- Before: [01 · Containers and Docker](../01-containers-and-docker/overview.en.md), [08 · Image optimization and security](../08-image-optimization-and-security/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)
- In Kubernetes: [Containers](../../../kubernetes/modules/01-containers/overview.en.md)
- [dive](../../tools/dive/overview.en.md)
