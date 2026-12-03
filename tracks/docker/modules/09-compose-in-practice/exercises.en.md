---
title: "Exercises: Compose in practice"
lang: en
track: docker
kind: module
doc: exercises
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Exercises: Compose in practice

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 A profile

**Task:** add a service with the `debug` profile and check that it appears in `config --services` only with `--profile debug`.

**Expected result:** `api client` and `api client debug`.

<details><summary>Hint</summary>

Use the compose file from the basics.

</details>

<details><summary>Solution</summary>

```bash
docker compose config --services
docker compose --profile debug config --services
```

</details>

## 2. 🟡 Health

**Task:** start `client` and check that `api` is `healthy`.

**Expected result:** `api running healthy`.

<details><summary>Hint</summary>

`docker compose ps -a --format '{{.Service}} {{.State}} {{.Health}}'`.

</details>

<details><summary>Solution</summary>

```bash
docker compose up -d client
sleep 3
docker compose ps -a --format '{{.Service}} {{.State}} {{.Health}}'
docker compose down -v
```

</details>

## 3. 🔴 Precedence

**Task:** show that a shell variable overrides `.env`.

**Expected result:** `GREETING=from-env-file`, then `GREETING=shell`.

<details><summary>Hint</summary>

`GREETING=shell docker compose up -d --force-recreate client`.

</details>

<details><summary>Solution</summary>

```bash
docker compose up -d client && sleep 3
docker compose logs --no-log-prefix client | tail -1     # GREETING=from-env-file
GREETING=shell docker compose up -d --force-recreate client && sleep 3
docker compose logs --no-log-prefix client | tail -1     # GREETING=shell
docker compose down -v
```

</details>
