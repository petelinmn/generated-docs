---
title: "Volumes and data"
lang: en
track: docker
kind: module
doc: overview
slug: 04-volumes-and-data
part: 1
levels: [1, 2, 3, 4]
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Volumes and data

🌐 [Русский](overview.ru.md) · **English**

> A container's data disappears with it — whatever must be kept is stored in a volume, a bind mount or in memory (tmpfs).

## In short

A container's writable layer is deleted on `docker rm`. For data to outlive the container, it is placed outside: in a **volume** — storage managed by Docker, in a **bind mount** — a host folder attached to the container, or in **tmpfs** — RAM (the data vanishes when the container stops).

## Key ideas

- **Volume:** created and managed by Docker, outlives containers, can be shared by several containers.
- **Bind mount:** a specific host folder or file; handy for development.
- **tmpfs:** temporary data in memory that never reaches the disk.
- **`-v` and `--mount`:** two notations for the same thing; `--mount` is more explicit.
- **The `:ro` mode:** a read-only mount.
- **Volumes are not part of the image** and are not removed by `docker rm` (without `-v`).

## Minimal example

```console
$ docker volume create learn-vol
learn-vol
$ docker run --rm -v learn-vol:/data alpine:3.20 sh -c "echo saved > /data/note.txt"
$ docker run --rm -v learn-vol:/data alpine:3.20 cat /data/note.txt   # a new container, same data
saved
```

The data outlived both containers. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to use |
|---|---|
| A database, user uploads | a volume |
| Source code during development | a bind mount |
| Temporary files, secrets in memory | tmpfs |
| Configuration that is only read | a bind mount with `:ro` |

- ❌ Do not keep data in the container's writable layer.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | volumes, bind mount, tmpfs, `:ro` |
| [2. Advanced theory](advanced.en.md) | `--mount`, backups, permissions, sharing between containers |
| [3. Expert theory](expert.en.md) | drivers, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 04-volumes-and-data level 5` |
| 6. Tests | not created yet — `/learn docker 04-volumes-and-data level 6` |

## Related materials

- Before: [01 · Containers and Docker](../01-containers-and-docker/overview.en.md), [03 · Dockerfile](../03-dockerfile/overview.en.md)
- Next: [05 · Networking](../05-networking/overview.en.md)
- In Kubernetes: [Storage](../../../kubernetes/modules/08-storage/overview.en.md)
- Foundation: [Linux: storage and disks](../../../linux/modules/13-storage-and-disks/overview.en.md)
- [An application with a database in Compose](../../recipes/compose-app-with-db/overview.en.md) — recipe: volume, healthcheck, start order
- [Development with hot reload](../../recipes/hot-reload-dev/overview.en.md)
