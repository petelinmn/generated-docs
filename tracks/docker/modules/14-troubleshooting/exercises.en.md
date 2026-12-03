---
title: "Exercises: Docker troubleshooting"
lang: en
track: docker
kind: module
doc: exercises
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Exercises: Docker troubleshooting

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Find the cause of a crash

**Task:** run a container that writes an error to stderr and exits with code 2, and find the cause from the logs and the code.

**Expected result:** `Exited (2)` and `fatal: config missing`.

<details><summary>Hint</summary>

`docker ps -a`, `docker logs`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-crash alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2'
sleep 1
docker ps -a --filter name=learn-crash --format '{{.Status}}'
docker logs learn-crash
docker rm learn-crash
```

</details>

## 2. 🟡 OOM

**Task:** prove an OOM kill: limit memory to 20m and allocate 200 MiB.

**Expected result:** `exit=137 oom=true`.

<details><summary>Hint</summary>

`--memory 20m --memory-swap 20m`; `State.OOMKilled`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-oom --memory 20m --memory-swap 20m python:3.12-alpine \
  python -c "x = bytearray(200*1024*1024); print(len(x))"
sleep 3
docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' learn-oom
docker rm -f learn-oom
```

</details>

## 3. 🟡 A port conflict

**Task:** trigger the `port is already allocated` error and clean up after yourself.

**Expected result:** an error message and a `Created` container.

<details><summary>Hint</summary>

Two containers on one host port.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-p1 -p 18095:80 nginx:1.27-alpine
docker run -d --name learn-p2 -p 18095:80 nginx:1.27-alpine   # error: port is already allocated
docker ps -a --filter name=learn-p --format '{{.Names}} {{.Status}}'
docker rm -f learn-p1 learn-p2
```

</details>

## 4. 🔴 Look into an image

**Task:** run the `alpine:3.20` image with a shell, read `/etc/os-release` and exit.

**Expected result:** `NAME="Alpine Linux"`.

<details><summary>Hint</summary>

`--entrypoint sh -c`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --entrypoint sh alpine:3.20 -c 'head -1 /etc/os-release'
```

</details>
