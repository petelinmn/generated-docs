---
title: "Volumes and data: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Volumes and data: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6.

## Reference

| Type | Flags | Key `--mount` parameters |
|---|---|---|
| Volume | `-v name:path[:ro]` | `type=volume,source=name,target=path,readonly` |
| Bind mount | `-v /host:path[:ro]` | `type=bind,source=/host,target=path,readonly` |
| tmpfs | `--tmpfs path` | `type=tmpfs,target=path,tmpfs-size=…` |

| Command | Purpose |
|---|---|
| `docker volume create/ls/inspect/rm/prune` | volume management |
| `docker run -v …`, `--mount …` | attaching |
| `docker rm -v` | remove anonymous volumes together with the container |
| `docker volume prune` | remove unused volumes |

An anonymous volume is created when `-v` has only a path (`-v /data`) or the image has `VOLUME`: it has a random name and piles up.

## Internals

- **The `local` driver:** volumes live in the Docker data directory on the host (in Docker Desktop — inside the Linux VM); Docker mounts them into the container as a bind mount from a shared area.
- **Other drivers:** volume plugins (NFS, cloud disks) are attached with `--driver`.
- **Mount order:** mounting is done over the container file system and hides whatever is at the same path in the image.
- **`VOLUME` in a Dockerfile:** marks a path as a mount point; if no volume is given explicitly, an anonymous one is created.

## Gotchas

### 1. Anonymous volumes pile up

`VOLUME` in an image and `-v /path` create anonymous volumes; `docker rm` without `-v` leaves them.

### 2. A name or a path

`-v data:/x` creates the volume `data`; `-v ./data:/x` — a folder. A typo without `./` will quietly create a volume.

### 3. Permissions and UID

Files are created under the UID of the process in the container; on the host (a bind mount) they may end up with a foreign owner.

### 4. Bind mounts on Windows and macOS

Speed and permissions depend on the file-system virtualization layer; heavy operations are faster on a volume.

### 5. `docker volume prune`

Removes volumes not used by any container, including needed data of stopped containers. Dangerous on a shared machine.

## Trade-offs and alternatives

- **A volume or a bind mount:** portability and speed against direct host access.
- **A volume or object storage/a database outside the container:** simplicity against scalability and reliability.
- **tmpfs or encryption on disk:** no traces on disk against the memory limit.

## Interview questions

<details><summary>1. How does a volume differ from a bind mount?</summary>

A volume is created and managed by Docker and does not depend on the host folder layout; a bind mount attaches a specific host folder by absolute path.

→ [Basics](basics.en.md#what-to-choose)

</details>

<details><summary>2. What happens to data on `docker rm`?</summary>

The writable layer is deleted; data in volumes and bind mounts stays.

→ [Basics](basics.en.md#a-named-volume)

</details>

<details><summary>3. How to tell a volume from a bind mount in `-v`?</summary>

If the source is a name without a slash (`data:/x`), it is a volume; if a path (`./data:/x`, `/abs:/x`) — a bind mount.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>4. What is tmpfs for?</summary>

For temporary in-memory data that must not reach the disk and vanishes when the container stops.

→ [Basics](basics.en.md#tmpfs)

</details>

<details><summary>5. What does `:ro` do?</summary>

Attaches a volume or folder read-only: writing gives `Read-only file system`.

→ [Basics](basics.en.md#bind-mount)

</details>

<details><summary>6. Gotcha: a bind mount hid the image's files. Why?</summary>

Mounting covers the image folder with the host content; unlike an empty volume, the image files are not copied.

→ [Advanced](advanced.en.md#a-shared-volume-and-permissions)

</details>

<details><summary>7. How to back up a volume?</summary>

Run a temporary container that mounts the volume (preferably `:ro`) and a host folder, and run `tar` inside.

→ [Advanced](advanced.en.md#backing-up-a-volume)

</details>

<details><summary>8. Why is `--mount` better than `-v`?</summary>

Explicit `key=value` pairs: easier to read and check, especially with many parameters.

→ [Advanced](advanced.en.md#the---mount-syntax)

</details>

<details><summary>9. Why can't a process write to a volume?</summary>

Often a UID/GID mismatch: the files belong to another user. Solutions: `--user`, `chown`, `USER` in a Dockerfile.

→ [Advanced](advanced.en.md#a-shared-volume-and-permissions)

</details>

<details><summary>10. Can one volume be attached to several containers?</summary>

Yes. But parallel writes to the same files need coordination at the application level.

→ [Advanced](advanced.en.md#a-shared-volume-and-permissions)

</details>

<details><summary>11. Where is volume data physically stored in Docker Desktop?</summary>

Inside the Docker Desktop Linux VM, not in an ordinary Windows folder; it is not copied directly.

→ [Advanced](advanced.en.md#backing-up-a-volume)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Storage](../../../kubernetes/modules/08-storage/overview.en.md)
- Linux file system: [Linux · 02](../../../linux/modules/02-filesystem/overview.en.md)

## Sources

- [Storage overview — Docker Docs](https://docs.docker.com/engine/storage/)
- [docker volume — Docker Docs](https://docs.docker.com/reference/cli/docker/volume/)
- [VOLUME — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#volume)
