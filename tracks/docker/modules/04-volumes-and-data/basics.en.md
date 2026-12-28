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
updated: 2026-12-28
---

# Volumes and data: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 01](../01-containers-and-docker/advanced.en.md#ephemerality-and-cleanup). Output is from real runs. `$PWD/work4` in the examples is a folder on the host; on Windows in Git Bash a path like `C:/…` was used.

## What this module is about

[Module 01](../01-containers-and-docker/basics.en.md) showed that a container lives as long as its process and [module 03](../03-dockerfile/basics.en.md) that an image consists of immutable layers. A shop, however, must keep orders longer than the life of a container. By the end of the module the reader can:

- explain where a container writes by default and why that data disappears;
- save data in a named volume and attach it to another container;
- attach a host folder (a bind mount) and make it read-only;
- choose between a volume, a bind mount and tmpfs.

## The model: a container writes on top of an image

An image is immutable so Docker adds a thin **writable layer** to a container: everything a process writes goes there and is deleted together with the container. For data to outlive the container it is written to a place outside this layer. There are three options. A **volume** is storage managed by Docker with its own name and life. A **bind mount** is a host folder attached inside a container. **tmpfs** is a file system in main memory.

An analogy: the writable layer is a napkin on a café table and it is cleared with the table. A volume is a safe at the administrator's desk: any table can be connected to it by name. A bind mount is your own folder that was brought to the table.

```mermaid
flowchart TD
  C[container process] -->|default| W[writable layer: removed with the container]
  C -->|-v name:/path| V[(volume managed by Docker)]
  C -->|-v /host/path:/path| B[(host folder: bind mount)]
  C -->|--tmpfs /path| M[(memory: gone on stop)]
```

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

## A scenario: where orders live

The script writes an order from a container three times: to the writable layer, to a named volume and to a host folder. After the container is removed it checks whether the data is left. On Windows in Git Bash the host path is obtained with `pwd -W` and `MSYS_NO_PATHCONV=1` disables the conversion of paths inside the container:

`data.sh`:

```bash
#!/usr/bin/env bash
# Where do the shop's orders survive? Container layer, named volume, bind mount.
set -u
export MSYS_NO_PATHCONV=1
HOST=$(pwd -W 2>/dev/null || pwd)/work
rm -rf work && mkdir work
docker volume rm learn-orders >/dev/null 2>&1

echo "--- container layer"
docker run --name learn-layer alpine:3.20 sh -c 'echo "order-1" > /orders.txt'
docker rm learn-layer >/dev/null
docker run --rm alpine:3.20 sh -c 'cat /orders.txt 2>&1 || true'

echo "--- named volume"
docker run --rm -v learn-orders:/data alpine:3.20 sh -c 'echo "order-1" > /data/orders.txt'
docker run --rm -v learn-orders:/data alpine:3.20 cat /data/orders.txt

echo "--- bind mount"
echo "price-list" > work/prices.txt
docker run --rm -v "$HOST:/data" alpine:3.20 sh -c 'cat /data/prices.txt; echo "order-2" > /data/c.txt'
echo "on the host: $(cat work/c.txt)"
docker run --rm -v "$HOST:/data:ro" alpine:3.20 sh -c 'echo x > /data/n.txt' 2>&1 || true

docker volume rm learn-orders >/dev/null
rm -rf work
```

```text
--- container layer
cat: can't open '/orders.txt': No such file or directory
--- named volume
order-1
--- bind mount
price-list
on the host: order-2
sh: can't create /data/n.txt: Read-only file system
```

### Walkthrough

- The block `container layer`: after `docker rm` the file `/orders.txt` is absent in a new container (`No such file or directory`): the write went to the writable layer and the layer was removed together with the container.
- The block `named volume`: the second container reads `order-1`: the volume outlived the first container. A volume is attached by name and not by path.
- The block `bind mount`: the container read `price-list` from the host folder and wrote `order-2` which the host sees at once (`on the host: order-2`).
- With the suffix `:ro` writing is refused: `Read-only file system`. This is how code and configuration that a container must not change are attached.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a database, user uploads | a volume | the writable layer: the data is lost |
| code in development, configuration from the host | a bind mount (`:ro` if writing is not needed) | a volume: files are not visible from the host |
| temporary data, secrets in memory | tmpfs | a volume: the data stays on disk |
| data is needed on several servers | network storage or a managed database | a local volume: it is tied to one host |

Comparison with analogues: in Kubernetes the same task is solved by `PersistentVolume` and `PersistentVolumeClaim` ([Kubernetes track](../../../kubernetes/overview.en.md)); for databases a managed service is often chosen instead of a volume.

## Try it yourself

1. Run `docker run --rm -v learn-auto:/d alpine:3.20 true` for a nonexistent volume. Does Docker create it itself?
2. Attach one volume to a running container and to a second one. Does the first see a file written by the second?
3. Write a file into `--tmpfs /s` and look at `ls /s` in the same container and in a new one.

<details>
<summary>Answers</summary>

1. Yes: `docker volume ls` shows `learn-auto`. The volume must be removed manually: `docker volume rm learn-auto`.
2. Yes: checked by running, the first container read `shared`. A volume can be attached to several containers but they must coordinate simultaneous writes to one file themselves.
3. In the same container the file `a` is visible and a new container gets an empty `/s`: tmpfs lives in memory and disappears on stop.

</details>

## Common beginner mistakes

- ❌ Writing data into the container layer → ✅ a volume.
- ❌ Mixing up a volume name and a path: `-v data:/x` is a volume, `-v ./data:/x` or `-v $PWD/data:/x` is a folder → ✅ watch the format.
- ❌ Mounting code without `:ro` when writing is not needed → ✅ `:ro`.

## Summary

- By default a container writes into the writable layer which is removed together with it.
- A volume is storage managed by Docker: it outlives containers and is attached by name.
- A bind mount attaches a host folder; changes are visible on both sides and `:ro` forbids writing.
- tmpfs keeps data in memory only.
- The source differs by format: `name:/path` is a volume, `/abs/path:/path` or `./dir:/path` is a folder.

**Next:** containers in one system must find each other and communicate — in [module 05](../05-networking/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md), [05 · Networking](../05-networking/overview.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/advanced.en.md#ephemerality-and-cleanup)

## Sources

- [Volumes — Docker Docs](https://docs.docker.com/engine/storage/volumes/)
- [Bind mounts — Docker Docs](https://docs.docker.com/engine/storage/bind-mounts/)
- [tmpfs mounts — Docker Docs](https://docs.docker.com/engine/storage/tmpfs/)
