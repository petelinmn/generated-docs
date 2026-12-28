---
title: "Практикум: диагностика"
lang: ru
track: docker
kind: module
doc: practice
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Практикум: диагностика

🌐 **Русский** · [English](practice.en.md)

Упавший контейнер, нехватка памяти, конфликты портов и имён, события и место на диске. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

```bash
docker pull -q alpine:3.20
docker pull -q nginx:1.27-alpine
```

```text
docker.io/library/alpine:3.20
docker.io/library/nginx:1.27-alpine
```

## Часть 1. Контейнер сразу завершается

```bash
docker run -d --name learn-crash alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2'
sleep 1
docker ps -a --filter name=learn-crash --format '{{.Status}}'          # the exit code
docker logs learn-crash                                                # the reason is in the logs
docker exec learn-crash true                                           # exec needs a running container
```

```text
<id>
Exited (2) 1 second ago
fatal: config missing
starting
Error response from daemon: container <id> is not running
```

Чтобы заглянуть внутрь упавшего контейнера, скопируйте из него файлы или сделайте из него образ.

```bash
docker commit learn-crash learn/crash-debug:1
MSYS_NO_PATHCONV=1 docker run --rm learn/crash-debug:1 cat /etc/alpine-release
```

```text
sha256:<id>
3.20.10
```

## Часть 2. Нехватка памяти

```bash
docker run --name learn-oom --memory 16m --memory-swap 16m alpine:3.20 sh -c 'x=a; while true; do x=$x$x; done'
docker inspect -f 'exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' learn-oom
```

```text
exit=137 oom=true
```

**Проверка:** код 137 и `oom=true`; код 137 без `oom=true` означает SIGKILL по другой причине.

## Часть 3. Конфликт порта и имени

```bash
docker run -d --name learn-p1 -p 18087:80 nginx:1.27-alpine
docker run -d --name learn-p2 -p 18087:80 nginx:1.27-alpine           # port is already allocated
docker run -d --name learn-p1 nginx:1.27-alpine                       # name is already in use
docker ps -a --filter name=learn-p1 --filter name=learn-p2 --format '{{.Names}} {{.State}}'
```

```text
<id>
<id>
docker: Error response from daemon: failed to set up container networking: driver failed programming external connectivity on endpoint learn-p2 (<id>): Bind ...

Run 'docker run --help' for more information
docker: Error response from daemon: Conflict. The container name "/learn-p1" is already in use by container "<id>". You have to remove (or rename) that conta...

Run 'docker run --help' for more information
learn-p2 created
learn-p1 running
```

## Часть 4. События и место на диске

```bash
docker events --since 2m --until 0s --filter container=learn-oom --format '{{.Action}} {{index .Actor.Attributes "exitCode"}}'
```

```text
create
attach
start
oom
die 137
destroy
create
attach
start
oom
die 137
```

```bash
docker system df          # images, containers, volumes and build cache: what takes space
```

## Убрать за собой

```bash
docker rm -f learn-crash learn-oom learn-p1 learn-p2
docker rmi learn/crash-debug:1 > /dev/null && echo removed
```

```text
learn-crash
learn-oom
learn-p1
learn-p2
removed
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
