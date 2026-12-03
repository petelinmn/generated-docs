---
title: "Volumes and data: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Volumes and data: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-containers-and-docker/advanced.en.md#ephemerality-and-cleanup). Output is from real runs. `$PWD/work4` in the examples is a folder on the host; on Windows in Git Bash a path like `C:/…` was used.

## A named volume

```console
$ docker volume create learn-vol
learn-vol
$ docker run --rm -v learn-vol:/data alpine:3.20 sh -c "echo saved > /data/note.txt"
$ docker run --rm -v learn-vol:/data alpine:3.20 cat /data/note.txt   # a new container, same data
saved
$ docker volume ls --filter name=learn- --format '{{.Name}} {{.Driver}}'
learn-vol local
$ docker volume rm learn-vol
learn-vol
```

`-v name:/path` attaches the volume `name` at `/path`. If the volume does not exist, Docker creates it. The `local` driver keeps data on the host disk (in Docker Desktop — inside the Linux VM). The containers were removed (`--rm`), the data stayed.

## Bind mount

```console
$ docker run --rm -v "$PWD/work4:/data" alpine:3.20 cat /data/host.txt   # bind mount
from host
$ docker run --rm -v "$PWD/work4:/data" alpine:3.20 sh -c "echo from container > /data/c.txt"; cat work4/c.txt
from container
$ docker run --rm -v "$PWD/work4:/data:ro" alpine:3.20 sh -c "echo x > /data/n.txt"   # read-only
sh: can't create /data/n.txt: Read-only file system
```

A bind mount attaches a specific host folder: changes are visible on both sides at once. The `:ro` suffix makes the mount read-only. A path source differs from a volume name by a slash: `./work4` or `/abs/path` is a folder, `work4` is a volume.

## tmpfs

```console
$ docker run --rm --tmpfs /scratch alpine:3.20 sh -c "mount | grep /scratch | cut -d" " -f1,3,5"
tmpfs /scratch tmpfs
```

`--tmpfs` mounts an in-memory file system: data never reaches the disk and vanishes when the container stops.

## What to choose

| Type | Where the data is | Outlives the container | Typical use |
|---|---|---|---|
| Volume | managed by Docker | yes | databases, uploads |
| Bind mount | a host folder | yes (they are host files) | code in development, configuration |
| tmpfs | memory | no | temporary data |

## Common beginner mistakes

- ❌ Writing data into the container layer → ✅ a volume.
- ❌ Mixing up a volume name and a path: `-v data:/x` is a volume, `-v ./data:/x` or `-v $PWD/data:/x` is a folder → ✅ watch the format.
- ❌ Mounting code without `:ro` when writing is not needed → ✅ `:ro`.

## Related materials

- Next: [advanced theory](advanced.en.md), [05 · Networking](../05-networking/overview.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/advanced.en.md#ephemerality-and-cleanup)

## Sources

- [Volumes — Docker Docs](https://docs.docker.com/engine/storage/volumes/)
- [Bind mounts — Docker Docs](https://docs.docker.com/engine/storage/bind-mounts/)
- [tmpfs mounts — Docker Docs](https://docs.docker.com/engine/storage/tmpfs/)
