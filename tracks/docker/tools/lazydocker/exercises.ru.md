---
title: "Упражнения: lazydocker"
lang: ru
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

# Упражнения: lazydocker

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Последние логи

**Задача:** выведите две последние строки сервиса worker.

**Ожидаемый результат:** две строки `job N done`.

<details><summary>Подсказка</summary>

`--tail`.

</details>

<details><summary>Решение</summary>

```console
$ docker compose logs --no-log-prefix --tail 2 worker
job 3 done
job 4 done
```

</details>

## 2. Состояние проекта

**Задача:** покажите сервисы и их состояние таблицей.

**Ожидаемый результат:** два сервиса running.

<details><summary>Подсказка</summary>

`ps --format`.

</details>

<details><summary>Решение</summary>

```console
$ docker compose ps --format 'table {{.Service}}\t{{.State}}'
SERVICE   STATE
web       running
worker    running
```

</details>

## 3. Перезапуск сервиса

**Задача:** перезапустите web и проверьте процесс.

**Ожидаемый результат:** сервис снова работает.

<details><summary>Подсказка</summary>

`restart`.

</details>

<details><summary>Решение</summary>

```console
$ docker compose restart web 2>&1
 Container learn-lazy-web-1 Restarting 
 Container learn-lazy-web-1 Started 
$ docker compose ps web --format '{{.Service}} {{.State}}'
web running
```

</details>
