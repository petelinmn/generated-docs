---
title: "Exercises: Docker networking"
lang: en
track: docker
kind: module
doc: exercises
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Exercises: Docker networking

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 DNS by name

**Task:** create the network `learn-n`, run nginx `learn-s` in it and reach it by name from another container.

**Expected result:** the first line of the HTML answer `<!DOCTYPE html>`.

<details><summary>Hint</summary>

`--network learn-n` on both containers; give nginx a couple of seconds to start.

</details>

<details><summary>Solution</summary>

```bash
docker network create learn-n
docker run -d --name learn-s --network learn-n nginx:1.27-alpine
sleep 2
docker run --rm --network learn-n alpine:3.20 wget -qO- http://learn-s | head -1   # <!DOCTYPE html>
docker rm -f learn-s; docker network rm learn-n
```

</details>

## 2. 🟢 The default network

**Task:** check that in the default network a neighbor container's name is not resolved.

**Expected result:** `bad address`.

<details><summary>Hint</summary>

Run nginx without `--network`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-s nginx:1.27-alpine
sleep 2
docker run --rm alpine:3.20 wget -qO- -T 3 http://learn-s   # wget: bad address 'learn-s'
docker rm -f learn-s
```

</details>

## 3. 🟡 An alias

**Task:** give nginx the alias `site` and reach `http://site`.

**Expected result:** `<!DOCTYPE html>`.

<details><summary>Hint</summary>

`--network-alias`.

</details>

<details><summary>Solution</summary>

```bash
docker network create learn-n
docker run -d --name learn-s --network learn-n --network-alias site nginx:1.27-alpine
sleep 2
docker run --rm --network learn-n alpine:3.20 wget -qO- http://site | head -1
docker rm -f learn-s; docker network rm learn-n
```

</details>

## 4. 🔴 Isolation

**Task:** show that in `--network none` there is nothing but `lo`.

**Expected result:** `lo 127.0.0.1/8` and `lo ::1/128`.

<details><summary>Hint</summary>

`ip -o addr`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --network none alpine:3.20 ip -o addr | awk '{print $2, $4}'
# lo 127.0.0.1/8
# lo ::1/128
```

</details>
