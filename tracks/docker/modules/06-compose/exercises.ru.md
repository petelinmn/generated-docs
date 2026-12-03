---
title: "Упражнения: Docker Compose"
lang: ru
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

# Упражнения: Docker Compose

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Первый проект

**Задача:** создайте `compose.yaml` с одним сервисом nginx на порту 18083, поднимите проект и проверьте ответ `200`.

**Ожидаемый результат:** `200`.

<details><summary>Подсказка</summary>

`name: learn-ex`, `ports: ["18083:80"]`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟢 Сервисы проекта

**Задача:** выведите список сервисов проекта командой `docker compose config --services`.

**Ожидаемый результат:** имена сервисов.

<details><summary>Подсказка</summary>

Выполняйте в папке с `compose.yaml`.

</details>

<details><summary>Решение</summary>

```bash
docker compose config --services
# web
```

</details>

## 3. 🟡 Общий том

**Задача:** сделайте два сервиса с общим томом: один пишет страницу, nginx отдаёт её.

**Ожидаемый результат:** ответ `hello from compose`.

<details><summary>Подсказка</summary>

Возьмите compose-файл из основ; не забудьте `down -v`.

</details>

<details><summary>Решение</summary>

```bash
# compose.yaml from the basics (port 18082)
docker compose up -d
sleep 3
curl -s http://localhost:18082    # hello from compose
docker compose down -v
```

</details>

## 4. 🔴 Порт через переменную

**Задача:** сделайте порт настраиваемым через `${WEB_PORT:-18084}` и запустите проект с `WEB_PORT=18085`.

**Ожидаемый результат:** ответ `200` на порту 18085.

<details><summary>Подсказка</summary>

В `ports` используйте `"${WEB_PORT:-18084}:80"`.

</details>

<details><summary>Решение</summary>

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
