---
title: "Упражнения: Compose на практике"
lang: ru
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

# Упражнения: Compose на практике

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Профиль

**Задача:** добавьте сервис с профилем `debug` и убедитесь, что он появляется в `config --services` только с `--profile debug`.

**Ожидаемый результат:** `api client` и `api client debug`.

<details><summary>Подсказка</summary>

Используйте compose-файл из основ.

</details>

<details><summary>Решение</summary>

```bash
docker compose config --services
docker compose --profile debug config --services
```

</details>

## 2. 🟡 Здоровье

**Задача:** запустите `client` и убедитесь, что `api` в состоянии `healthy`.

**Ожидаемый результат:** `api running healthy`.

<details><summary>Подсказка</summary>

`docker compose ps -a --format '{{.Service}} {{.State}} {{.Health}}'`.

</details>

<details><summary>Решение</summary>

```bash
docker compose up -d client
sleep 3
docker compose ps -a --format '{{.Service}} {{.State}} {{.Health}}'
docker compose down -v
```

</details>

## 3. 🔴 Приоритет

**Задача:** покажите, что переменная оболочки перекрывает `.env`.

**Ожидаемый результат:** `GREETING=from-env-file`, затем `GREETING=shell`.

<details><summary>Подсказка</summary>

`GREETING=shell docker compose up -d --force-recreate client`.

</details>

<details><summary>Решение</summary>

```bash
docker compose up -d client && sleep 3
docker compose logs --no-log-prefix client | tail -1     # GREETING=from-env-file
GREETING=shell docker compose up -d --force-recreate client && sleep 3
docker compose logs --no-log-prefix client | tail -1     # GREETING=shell
docker compose down -v
```

</details>
