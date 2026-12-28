---
title: "Namespaces and cgroups"
lang: en
track: linux
kind: module
doc: overview
slug: 17-namespaces-and-cgroups
part: 3
levels: [1, 2, 3, 4]
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-28
---

# Namespaces and cgroups

🌐 [Русский](overview.ru.md) · **English**

> Module: the two kernel mechanisms containers are built on — isolation (namespaces) and resource limits (cgroups).

## In short

**A container is an ordinary process** shown a restricted picture of the system. **Namespaces** answer "what the process sees": its own PIDs, network, mounts, host name, users. **Cgroups** answer "how much it may use": memory, CPU, number of processes, I/O. Docker and Kubernetes set these up for you; `resources.limits` in Kubernetes become cgroup values.

## Key ideas

- A namespace isolates one kind of resource; there are eight.
- `unshare` creates a namespace, `nsenter` enters an existing one.
- cgroup v2 is a single directory tree in `/sys/fs/cgroup`.
- Exceeding `memory.max` leads to OOM inside the group.
- `cpu.max` throttles rather than kills.
- Isolation is not a virtual machine: the kernel is shared.

## Minimal example

```console
$ unshare --pid --fork --mount-proc ps -o pid,comm
    PID COMMAND
      1 ps
```

## When to use and when not

| Task | Means |
|---|---|
| Limit a service's memory | `MemoryMax=` in systemd |
| Run an application isolated | Docker, Podman |
| Debug a container's network | `nsenter --net` |
| Kernel isolation needed | a virtual machine |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | what namespaces isolate and cgroups limit |
| [2. Advanced theory](advanced.en.md) | unshare, nsenter, cgroup v2 limits, user namespaces |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 17-namespaces-and-cgroups level 5` |
| 6. Tests | not created yet — `/learn linux 17-namespaces-and-cgroups level 6` |

## Related materials

- [06 · Processes and signals](../../modules/06-processes/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [Kubernetes: resources and QoS](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Docker: containers](../../../docker/modules/01-containers-and-docker/overview.en.md)
