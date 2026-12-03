---
title: "Exercises: Docker Compose"
lang: en
track: docker
kind: module
doc: exercises
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Exercises: Docker Compose

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 The first project

**Task:** create a `compose.yaml` with one nginx service on port 18083, bring the project up and check the `200` response.

**Expected result:** `200`.

<details><summary>Hint</summary>

`name: learn-ex`, `ports: ["18083:80"]`.

</details>

<details><summary>Solution</summary>

```bash
mkdir learn-c && cd learn-c
cat > compose.yaml <<'E'
name: learn-ex
services:
  web:
    image: nginx:1.27-alpine
    ports: ["18083:80"]
E
docker compose up -d
sleep 2
curl -s -o /dev/null -w '%{http_code}\n' http://localhost:18083   # 200
docker compose down
cd .. && rm -rf learn-c
```

</details>

## 2. 🟢 Project services

**Task:** print the project's services with `docker compose config --services`.

**Expected result:** the service names.

<details><summary>Hint</summary>

Run it in the folder with `compose.yaml`.

</details>

<details><summary>Solution</summary>

```bash
docker compose config --services
# web
```

</details>

## 3. 🟡 A shared volume

**Task:** make two services with a shared volume: one writes a page, nginx serves it.

**Expected result:** the answer `hello from compose`.

<details><summary>Hint</summary>

Use the compose file from the basics; do not forget `down -v`.

</details>

<details><summary>Solution</summary>

```bash
# compose.yaml from the basics (port 18082)
docker compose up -d
sleep 3
curl -s http://localhost:18082    # hello from compose
docker compose down -v
```

</details>

## 4. 🔴 A port through a variable

**Task:** make the port configurable through `${WEB_PORT:-18084}` and run the project with `WEB_PORT=18085`.

**Expected result:** a `200` answer on port 18085.

<details><summary>Hint</summary>

In `ports` use `"${WEB_PORT:-18084}:80"`.

</details>

<details><summary>Solution</summary>

```bash
mkdir learn-c && cd learn-c
cat > compose.yaml <<'E'
name: learn-ex
services:
  web:
    image: nginx:1.27-alpine
    ports: ["${WEB_PORT:-18084}:80"]
E
WEB_PORT=18085 docker compose up -d
sleep 2
curl -s -o /dev/null -w '%{http_code}\n' http://localhost:18085   # 200
docker compose down
cd .. && rm -rf learn-c
```

</details>
