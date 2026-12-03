---
title: "Упражнения: Диагностика проблем Docker"
lang: ru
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

# Упражнения: Диагностика проблем Docker

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Найти причину падения

**Задача:** запустите контейнер, который пишет ошибку в stderr и выходит с кодом 2, и найдите причину по логам и коду.

**Ожидаемый результат:** `Exited (2)` и `fatal: config missing`.

<details><summary>Подсказка</summary>

`docker ps -a`, `docker logs`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-crash alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2'
sleep 1
docker ps -a --filter name=learn-crash --format '{{.Status}}'
docker logs learn-crash
docker rm learn-crash
```

</details>

## 2. 🟡 OOM

**Задача:** докажите OOM-убийство: ограничьте память 20m и выделите 200 МиБ.

**Ожидаемый результат:** `exit=137 oom=true`.

<details><summary>Подсказка</summary>

`--memory 20m --memory-swap 20m`; `State.OOMKilled`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-oom --memory 20m --memory-swap 20m python:3.12-alpine \
  python -c "x = bytearray(200*1024*1024); print(len(x))"
sleep 3
docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' learn-oom
docker rm -f learn-oom
```

</details>

## 3. 🟡 Конфликт порта

**Задача:** вызовите ошибку `port is already allocated` и уберите за собой.

**Ожидаемый результат:** сообщение об ошибке и контейнер `Created`.

<details><summary>Подсказка</summary>

Два контейнера на один порт хоста.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-p1 -p 18095:80 nginx:1.27-alpine
docker run -d --name learn-p2 -p 18095:80 nginx:1.27-alpine   # error: port is already allocated
docker ps -a --filter name=learn-p --format '{{.Names}} {{.Status}}'
docker rm -f learn-p1 learn-p2
```

</details>

## 4. 🔴 Заглянуть в образ

**Задача:** запустите образ `alpine:3.20` с оболочкой, прочитайте `/etc/os-release` и выйдите.

**Ожидаемый результат:** `NAME="Alpine Linux"`.

<details><summary>Подсказка</summary>

`--entrypoint sh -c`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --entrypoint sh alpine:3.20 -c 'head -1 /etc/os-release'
```

</details>
