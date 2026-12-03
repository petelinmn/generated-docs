---
title: "Контейнеры и Docker: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Контейнеры и Docker: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Все команды выполнялись на Docker Engine 29.6 (Docker Desktop, WSL2). Контейнеры в примерах называются с префиксом `learn-`.

## Первый запуск

```console
$ docker run --rm alpine:3.20 echo "hello from a container"
hello from a container
$ docker run --rm alpine:3.20 sh -c 'exit 3'; echo "exit code: $?"
exit code: 3
$ docker run --rm -e GREETING=hi alpine:3.20 sh -c 'echo $GREETING'
hi
```

- Образ (`alpine:3.20`) — шаблон; после него идёт команда, которая заменяет команду по умолчанию.
- Код выхода команды становится кодом выхода `docker run`.
- `-e ИМЯ=значение` передаёт переменную окружения; `--rm` удаляет контейнер после выхода.

## Что видит процесс внутри

```console
$ docker run --rm alpine:3.20 ps
PID USER TIME COMMAND
 1 root 0:00 ps
$ docker run --rm alpine:3.20 cat /etc/os-release | head -2
NAME="Alpine Linux"
ID=alpine
$ docker run --rm --hostname demo alpine:3.20 hostname
demo
# kernel is shared with the host:
Linux
```

Внутри виден только свой процесс (PID 1), своя файловая система (Alpine, а не ваша ОС) и своё имя хоста. Ядро при этом общее: `uname -s` печатает `Linux`, даже если Docker Desktop запущен на Windows (контейнеры работают в лёгкой Linux-VM на WSL2).

## Фоновые контейнеры и жизненный цикл

```console
$ docker run -d --name learn-sleep alpine:3.20 sleep 300
<container id>
$ docker ps --filter name=learn-sleep --format '{{.Names}} {{.Image}}'
learn-sleep alpine:3.20
$ docker exec learn-sleep echo "inside"
inside
$ docker inspect -f '{{.State.Status}}' learn-sleep
running
$ docker stop -t 1 learn-sleep
learn-sleep
$ docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-sleep
exited exit=137
$ docker rm learn-sleep
learn-sleep
$ docker ps -a --filter name=learn-sleep --format '{{.Names}}'   # empty
```

| Команда | Что делает |
|---|---|
| `docker run` | создаёт и запускает контейнер |
| `-d` | в фоне (detached) |
| `--name` | своё имя вместо случайного |
| `docker ps` / `ps -a` | работающие / все контейнеры |
| `docker exec` | запускает ещё одну команду в работающем контейнере |
| `docker logs` | выводит stdout и stderr главного процесса |
| `docker stop` | SIGTERM, через таймаут (по умолчанию 10 с) SIGKILL |
| `docker rm` | удаляет остановленный контейнер |

Код `137` = 128 + 9: процесс убит сигналом SIGKILL. `sleep` как PID 1 не обрабатывает SIGTERM, поэтому Docker дождался таймаута (здесь `-t 1`) и убил его. Подробнее — в [модуле 03](../03-dockerfile/advanced.ru.md).

## Публикация портов

```console
$ docker run -d --name learn-web -p 18081:80 nginx:1.27-alpine
<container id>
$ curl -s -o /dev/null -w '%{http_code}\n' http://localhost:18081
200
$ docker logs learn-web | tail -1  # last line, request log
<ip> - - [<time>] "GET / HTTP/1.1" 200 615 "-" "curl/8.19.0" "-"
```

`-p 18081:80` связывает порт 18081 хоста с портом 80 контейнера. Без `-p` порт доступен только изнутри сети Docker. Выбирайте свободные порты хоста.

## Типичные ошибки новичков

- ❌ Считать контейнер маленькой виртуальной машиной → ✅ это процесс на общем ядре.
- ❌ Сохранять данные внутри контейнера → ✅ тома (модуль 04).
- ❌ Забывать `--rm` в экспериментах → ✅ иначе остаются остановленные контейнеры (`docker ps -a`).
- ❌ Запускать `docker run -d` с командой, которая сразу завершается → ✅ контейнер живёт, пока жив главный процесс.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [02 · Образы и реестры](../02-images-and-registries/overview.ru.md)
- Раньше: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [docker container run — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/)
- [What is a container? — Docker Docs](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-a-container/)
- [docker container stop — Docker Docs](https://docs.docker.com/reference/cli/docker/container/stop/)
