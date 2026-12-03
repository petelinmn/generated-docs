---
title: "Exercises: Volumes and data"
lang: en
track: docker
kind: module
doc: exercises
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Exercises: Volumes and data

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 A volume outlives a container

**Task:** write a file into the volume `learn-v` with one container and read it with another.

**Expected result:** `saved`.

<details><summary>Hint</summary>

`-v learn-v:/data`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm -v learn-v:/data alpine:3.20 sh -c 'echo saved > /data/n.txt'
docker run --rm -v learn-v:/data alpine:3.20 cat /data/n.txt   # saved
docker volume rm learn-v
```

</details>

## 2. 🟢 Read-only

**Task:** mount a host folder with `:ro` and check that writing is impossible.

**Expected result:** `Read-only file system`.

<details><summary>Hint</summary>

Use `$(pwd -W)` in Git Bash on Windows or `$PWD` on Linux/macOS.

</details>

<details><summary>Solution</summary>

```bash
mkdir learn-d && echo hi > learn-d/f.txt
docker run --rm -v "$PWD/learn-d:/data:ro" alpine:3.20 sh -c 'echo x > /data/n.txt'
# sh: can't create /data/n.txt: Read-only file system
rm -rf learn-d
```

</details>

## 3. 🟡 tmpfs

**Task:** show that `/scratch` is a file system of type `tmpfs`.

**Expected result:** `tmpfs /scratch tmpfs`.

<details><summary>Hint</summary>

`mount | grep /scratch`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --tmpfs /scratch alpine:3.20 sh -c 'mount | grep /scratch | cut -d" " -f1,3,5'
# tmpfs /scratch tmpfs
```

</details>

## 4. 🔴 A backup

**Task:** create a volume with a file and archive it into `backup.tgz` on the host through a temporary container.

**Expected result:** a `backup.tgz` file on the host; the listing contains `n.txt`.

<details><summary>Hint</summary>

Mount the volume with `:ro` and a host folder; `tar czf`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm -v learn-v:/data alpine:3.20 sh -c 'echo saved > /data/n.txt'
mkdir learn-b
docker run --rm -v learn-v:/data:ro -v "$PWD/learn-b:/backup" alpine:3.20 tar czf /backup/backup.tgz -C /data .
tar tzf learn-b/backup.tgz        # ./  ./n.txt
rm -rf learn-b; docker volume rm learn-v
```

</details>
