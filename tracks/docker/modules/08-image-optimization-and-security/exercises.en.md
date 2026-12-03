---
title: "Exercises: Image optimization and security"
lang: en
track: docker
kind: module
doc: exercises
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Exercises: Image optimization and security

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Not root

**Task:** build an image with `USER` 10001 and print `id`.

**Expected result:** `uid=10001(appuser) …`.

<details><summary>Hint</summary>

`adduser -D -u 10001 appuser`.

</details>

<details><summary>Solution</summary>

```bash
mkdir learn-s && cd learn-s
printf 'FROM alpine:3.20\nRUN adduser -D -u 10001 appuser\nUSER appuser\nCMD ["id"]\n' > Dockerfile
docker build -q -t learn/nonroot:1 . >/dev/null
docker run --rm learn/nonroot:1
cd .. && rm -rf learn-s; docker rmi learn/nonroot:1
```

</details>

## 2. 🟢 Read-only

**Task:** show that `--read-only` forbids writing to `/f` while `--tmpfs /tmp` allows writing to `/tmp`.

**Expected result:** `Read-only file system` and `ok`.

<details><summary>Hint</summary>

Two `docker run` commands.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --read-only alpine:3.20 sh -c 'echo x > /f'
docker run --rm --read-only --tmpfs /tmp alpine:3.20 sh -c 'echo x > /tmp/f && echo ok'
```

</details>

## 3. 🟡 Capabilities

**Task:** compare `CapEff` with and without `--cap-drop ALL`.

**Expected result:** a non-zero and a zero value.

<details><summary>Hint</summary>

`grep CapEff /proc/self/status`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm alpine:3.20 grep CapEff /proc/self/status
docker run --rm --cap-drop ALL alpine:3.20 grep CapEff /proc/self/status
```

</details>

## 4. 🔴 Minimum rights

**Task:** run `id` with `--user 10001`, `--read-only`, `--cap-drop ALL` and `--security-opt no-new-privileges`.

**Expected result:** `uid=10001 gid=0(root)…` or similar.

<details><summary>Hint</summary>

All flags in one command.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --user 10001 --read-only --cap-drop ALL \
  --security-opt no-new-privileges alpine:3.20 id
```

</details>
