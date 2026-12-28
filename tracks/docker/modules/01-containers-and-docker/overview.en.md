---
title: "Containers and Docker"
lang: en
track: docker
kind: module
doc: overview
slug: 01-containers-and-docker
part: 1
levels: [1, 2, 3, 4]
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Containers and Docker

🌐 [Русский](overview.ru.md) · **English**

> A container is an ordinary Linux process to which the kernel shows its own isolation: its own processes, network, file system and limits.

## In short

A **container** runs an application together with its environment (files, libraries) as an isolated process on the **shared** kernel of the host. It is not a virtual machine: there is no guest kernel, so it starts in a fraction of a second. Docker is the tool that builds images, runs containers from them and manages their lifecycle. The isolation comes from the Linux kernel: namespaces and control groups (cgroups).

## Key ideas

- **Image and container:** an image is an immutable template, a container is a running instance.
- **One process, one job:** a container lives as long as its main process (PID 1) lives.
- **Shared kernel:** `uname -s` inside a container shows `Linux` and the host kernel.
- **Isolation:** namespaces limit what a process *sees*; cgroups limit how much it *consumes*.
- **Ephemerality:** what is written into a container disappears with it; data is kept in volumes (module 04).
- **Lifecycle:** `create` → `start` → `stop` → `rm`; `docker run` does create and start.
- **Ports:** published explicitly with `-p host:container`.

## Minimal example

```console
$ docker run --rm alpine:3.20 echo "hello from a container"
hello from a container
```

Docker pulled the image (if it was missing), created a container, ran the command and, because of `--rm`, removed the container. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| The same environment for a developer and in production | containers |
| Many isolated services on one host | containers |
| A different kernel or full OS isolation is needed | a virtual machine |
| A desktop GUI application | usually not a container |

- ❌ A container is not a VM-grade security boundary: the kernel is shared.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | `run`, `ps`, `exec`, `logs`, ports, lifecycle |
| [2. Advanced theory](advanced.en.md) | resource limits, restart policies, exit codes, cleanup |
| [3. Expert theory](expert.en.md) | namespaces and cgroups, flag reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 01-containers-and-docker level 5` |
| 6. Tests | not created yet — `/learn docker 01-containers-and-docker level 6` |

## Related materials

- Foundation: the [Linux track](../../../linux/overview.en.md) (processes, file system)
- Next: [02 · Images and registries](../02-images-and-registries/overview.en.md), [03 · Dockerfile](../03-dockerfile/overview.en.md)
- Orchestration: [Kubernetes · Containers](../../../kubernetes/modules/01-containers/overview.en.md)
- Deeper: [12 · Internals](../12-internals/overview.en.md)
- Foundation: [Linux: processes and signals](../../../linux/modules/06-processes/overview.en.md)
- [Cloud: Azure fundamentals](../../../cloud/modules/01-cloud-fundamentals/overview.en.md)
