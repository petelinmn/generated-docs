---
title: "Practicum: volumes and data"
lang: en
track: docker
kind: module
doc: practice
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Practicum: volumes and data

🌐 [Русский](practice.ru.md) · **English**

Where data stays after a container is removed: the container layer, a volume, a bind mount, tmpfs and a volume backup. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

In Git Bash commands with paths inside a container start with `MSYS_NO_PATHCONV=1` and the host folder path comes from `pwd -W`.

```bash
docker pull -q alpine:3.20
mkdir -p /tmp/docker04/work && cd /tmp/docker04
HOST=$(pwd -W 2>/dev/null || pwd)/work          # the host folder in a form Docker understands
```

```text
docker.io/library/alpine:3.20
```

## Part 1. The container layer disappears with it

```bash
docker run --name learn-layer alpine:3.20 sh -c 'echo order-1 > orders.txt'
docker rm learn-layer
docker run --rm alpine:3.20 sh -c 'cat orders.txt || echo "the file is gone"'
```

```text
learn-layer
cat: can't open 'orders.txt': No such file or directory
the file is gone
```

## Part 2. A named volume

```bash
docker volume create learn-vol
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol:/data alpine:3.20 sh -c 'echo saved > /data/note.txt'
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol:/data alpine:3.20 cat /data/note.txt     # a new container, same data
docker volume ls --filter name=learn-vol --format '{{.Name}} {{.Driver}}'
```

```text
learn-vol
saved
learn-vol local
```

**Check:** the second container read `saved`.

## Part 3. A bind mount: a host folder

```bash
echo "from host" > work/host.txt
MSYS_NO_PATHCONV=1 docker run --rm -v "$HOST:/data" alpine:3.20 cat /data/host.txt
MSYS_NO_PATHCONV=1 docker run --rm -v "$HOST:/data" alpine:3.20 sh -c 'echo "from container" > /data/c.txt'
cat work/c.txt                                                                          # visible on the host
MSYS_NO_PATHCONV=1 docker run --rm -v "$HOST:/data:ro" alpine:3.20 sh -c 'echo x > /data/n.txt'   # read-only
```

```text
from host
from container
sh: can't create /data/n.txt: Read-only file system
```

**Check:** the last command fails with `Read-only file system`.

## Part 4. The --mount syntax and tmpfs

```bash
MSYS_NO_PATHCONV=1 docker run --rm --mount type=volume,src=learn-vol,dst=/data,readonly alpine:3.20 ls /data
MSYS_NO_PATHCONV=1 docker run --rm --tmpfs /scratch alpine:3.20 sh -c 'mount | grep /scratch | cut -d" " -f1,3,5'   # lives in memory
```

```text
note.txt
tmpfs /scratch tmpfs
```

## Part 5. Backing up a volume

```bash
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol:/data:ro -v "$HOST:/backup" alpine:3.20 tar czf /backup/vol.tar.gz -C /data .
docker volume create learn-vol-copy
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol-copy:/data -v "$HOST:/backup:ro" alpine:3.20 tar xzf /backup/vol.tar.gz -C /data
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol-copy:/data alpine:3.20 cat /data/note.txt
```

```text
learn-vol-copy
saved
```

**Check:** the new volume contains the same file.

## Cleaning up

```bash
docker volume rm learn-vol learn-vol-copy
cd ~ && rm -rf /tmp/docker04
```

```text
learn-vol
learn-vol-copy
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
