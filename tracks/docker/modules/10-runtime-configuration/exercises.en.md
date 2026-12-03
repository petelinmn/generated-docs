---
title: "Exercises: Runtime configuration"
lang: en
track: docker
kind: module
doc: exercises
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Exercises: Runtime configuration

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Variables

**Task:** create `app.env` with `A=1` and `B=two`, run a container with `--env-file` and `-e B=override` and print `A` and `B`.

**Expected result:** `1|override`.

<details><summary>Hint</summary>

`-e` overrides the file.

</details>

<details><summary>Solution</summary>

```bash
printf 'A=1\nB=two\n' > app.env
docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B"'   # 1|override
rm app.env
```

</details>

## 2. 🟢 Ulimit

**Task:** limit open files to 256 and check.

**Expected result:** `256`.

<details><summary>Hint</summary>

`ulimit -n` inside the container.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --ulimit nofile=256:256 alpine:3.20 sh -c 'ulimit -n'   # 256
```

</details>

## 3. 🟡 A limit on the fly

**Task:** start a container with 64m memory, raise it to 128m and check `HostConfig.Memory`.

**Expected result:** `134217728`.

<details><summary>Hint</summary>

`docker update --memory 128m --memory-swap 128m`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-u --memory 64m alpine:3.20 sleep 300
docker update --memory 128m --memory-swap 128m learn-u
docker inspect -f '{{.HostConfig.Memory}}' learn-u   # 134217728
docker rm -f learn-u
```

</details>

## 4. 🔴 Health

**Task:** start a container that creates `/ready` after 3 s with the check `test -f /ready`; wait for `healthy`.

**Expected result:** `healthy`.

<details><summary>Hint</summary>

Use `--health-start-period 5s` or poll the status after 7 s.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-h --health-cmd 'test -f /ready' --health-interval 1s \
  --health-retries 2 --health-start-period 5s alpine:3.20 sh -c 'sleep 3; touch /ready; sleep 300'
sleep 7
docker inspect -f '{{.State.Health.Status}}' learn-h   # healthy
docker rm -f learn-h
```

</details>
