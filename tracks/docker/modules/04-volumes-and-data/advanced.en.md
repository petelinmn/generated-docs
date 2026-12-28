---
title: "Volumes and data: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Volumes and data: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md).

## The `--mount` syntax

```console
$ docker run --rm --mount type=volume,source=learn-vol2,target=/d alpine:3.20 sh -c "echo ok > /d/f; cat /d/f"
ok
```

`--mount` sets parameters explicitly as `key=value`: `type=volume|bind|tmpfs`, `source` (or `src`), `target` (or `dst`), `readonly`. Behavior with a non-existent source folder depends on the environment: in our run on Docker Desktop (Windows) the folder was created silently, so check that the source exists yourself.

## Backing up a volume

A volume is copied through a temporary container that mounts both the volume and a host folder:

```bash
docker run --rm -v learn-vol:/data:ro -v "$PWD/backup:/backup" alpine:3.20 \
  tar czf /backup/data.tgz -C /data .
```

Restoring is the reverse (`tar xzf` into a new volume). Do not copy volume files directly from the host disk: the path depends on the environment (in Docker Desktop it is a Linux VM).

## A shared volume and permissions

- One volume can be attached to several containers (one service writes, another reads).
- File permissions are determined by numeric UID/GID: a process with a different UID inside the container may lack access to files created as root. Solutions: `--user`, `chown` at start, `USER` in a Dockerfile.
- When an empty named volume is mounted over a folder in which the image already has files, Docker copies those files into the volume on first mount. A bind mount does not do this: the image content in that folder is hidden.

## Best practices

- For production data — named volumes, not bind mounts.
- Explicit volume names and project prefixes; remove unneeded ones (`docker volume rm`).
- `:ro` for everything the container must not change.
- Do not put secrets into volumes without need; for temporary ones use tmpfs.

## Common mistakes

- ❌ A bind mount over an image folder expecting to see the image files → ✅ mounting hides the content.
- ❌ `docker volume prune` on a shared machine → ✅ remove volumes by name.
- ❌ A backup by "copying from /var/lib/docker" → ✅ a temporary container with `tar`.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Volumes — back up, restore — Docker Docs](https://docs.docker.com/engine/storage/volumes/#back-up-restore-or-migrate-data-volumes)
- [--mount flag — docker container run](https://docs.docker.com/reference/cli/docker/container/run/#mount)
