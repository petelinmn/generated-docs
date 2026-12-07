---
title: "Exercises: lazydocker"
lang: en
track: docker
kind: library
doc: exercises
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# Exercises: lazydocker

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Recent logs

**Task:** print the last two lines of the worker service.

**Expected result:** two `job N done` lines.

<details><summary>Hint</summary>

`--tail`.

</details>

<details><summary>Solution</summary>

```console
$ docker compose logs --no-log-prefix --tail 2 worker
job 3 done
job 4 done
```

</details>

## 2. Project state

**Task:** show services and their state as a table.

**Expected result:** two running services.

<details><summary>Hint</summary>

`ps --format`.

</details>

<details><summary>Solution</summary>

```console
$ docker compose ps --format 'table {{.Service}}\t{{.State}}'
SERVICE   STATE
web       running
worker    running
```

</details>

## 3. Restart a service

**Task:** restart web and check the process.

**Expected result:** the service runs again.

<details><summary>Hint</summary>

`restart`.

</details>

<details><summary>Solution</summary>

```console
$ docker compose restart web 2>&1
 Container learn-lazy-web-1 Restarting 
 Container learn-lazy-web-1 Started 
$ docker compose ps web --format '{{.Service}} {{.State}}'
web running
```

</details>
