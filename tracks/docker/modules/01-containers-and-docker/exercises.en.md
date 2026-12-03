---
title: "Exercises: Containers and Docker"
lang: en
track: docker
kind: module
doc: exercises
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Exercises: Containers and Docker

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Exit code

**Task:** run a container that exits with code 7 and print that code.

**Expected result:** `exit code: 7`.

<details><summary>Hint</summary>

`sh -c 'exit 7'`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm alpine:3.20 sh -c 'exit 7'; echo "exit code: $?"
# exit code: 7
```

</details>

## 2. 🟢 A background container

**Task:** run `sleep 300` in the background named `learn-ex`, run `echo inside` in it, stop it (`-t 1`) and remove it.

**Expected result:** `inside`, then `exited exit=137`.

<details><summary>Hint</summary>

`run -d`, `exec`, `stop -t 1`, `inspect`, `rm`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-ex alpine:3.20 sleep 300
docker exec learn-ex echo inside
docker stop -t 1 learn-ex
docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-ex
docker rm learn-ex
```

</details>

## 3. 🟡 A memory limit

**Task:** check that `--memory=32m` becomes the right number in the cgroup.

**Expected result:** `33554432`.

<details><summary>Hint</summary>

File `/sys/fs/cgroup/memory.max`; 32 × 1024 × 1024.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --memory=32m alpine:3.20 cat /sys/fs/cgroup/memory.max
# 33554432
```

</details>

## 4. 🔴 Ephemerality

**Task:** prove that a file from one container is not visible in another and show the change with `docker diff`.

**Expected result:** `A /note.txt` and a `No such file` error in the second container.

<details><summary>Hint</summary>

Do not use `--rm` for the first container so you can run `diff`.

</details>

<details><summary>Solution</summary>

```bash
docker run --name learn-ex2 alpine:3.20 sh -c 'echo data > /note.txt'
docker diff learn-ex2          # A /note.txt
docker run --rm alpine:3.20 cat /note.txt   # No such file or directory
docker rm learn-ex2
```

</details>
