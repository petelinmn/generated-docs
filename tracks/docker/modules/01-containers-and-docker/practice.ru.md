---
title: "Практикум: контейнеры и Docker"
lang: ru
track: docker
kind: module
doc: practice
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Практикум: контейнеры и Docker

🌐 **Русский** · [English](practice.en.md)

Здесь собраны все команды модуля по порядку: от проверки Docker до удаления созданного. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны запущенный Docker (на Windows и macOS — Docker Desktop) и `curl`. Контейнеры называются с префиксом `learn-`, порт 18081 должен быть свободен.

```bash
docker version --format 'client {{.Client.Version}}, server {{.Server.Version}}'   # both lines must have a version
docker pull -q alpine:3.20                                                       # the images of the module
docker pull -q nginx:1.27-alpine
```

```text
client 29.1.2, server 29.1.2
docker.io/library/alpine:3.20
docker.io/library/nginx:1.27-alpine
```

**Проверка:** сервер отвечает номером версии. Ошибка `failed to connect` означает, что Docker не запущен.

## Часть 1. Первый запуск

`docker run` создаёт контейнер из образа, выполняет команду и возвращает её код выхода.

```bash
docker run --rm alpine:3.20 echo "hello from a container"           # --rm removes the container afterwards
docker run --rm alpine:3.20 sh -c 'exit 3'; echo "exit code: $?"    # the exit code of the process
docker run --rm -e GREETING=hi alpine:3.20 sh -c 'echo $GREETING'    # -e passes an environment variable
```

```text
hello from a container
exit code: 3
hi
```

## Часть 2. Что видно изнутри

```bash
docker run --rm alpine:3.20 ps                                                  # only its own processes
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 head -2 /etc/os-release          # its own file system
docker run --rm --hostname demo alpine:3.20 hostname                            # its own host name
docker run --rm alpine:3.20 uname -s                                            # the kernel is shared: Linux
```

```text
PID   USER     TIME  COMMAND
    1 root      0:00 ps
NAME="Alpine Linux"
ID=alpine
demo
Linux
```

**Проверка:** внутри один процесс с PID 1, дистрибутив Alpine, а ядро — Linux на любой ОС хоста.

## Часть 3. Фоновый контейнер и жизненный цикл

```bash
docker run -d --name learn-sleep alpine:3.20 sleep 300                  # -d: in the background
docker ps --filter name=learn-sleep --format '{{.Names}} {{.Image}}'
docker exec learn-sleep echo inside                                     # one more command in the running container
docker stop -t 1 learn-sleep                                            # SIGTERM, then SIGKILL after 1 s
docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-sleep
docker rm learn-sleep
```

```text
<id>
learn-sleep alpine:3.20
inside
learn-sleep
exited exit=137
learn-sleep
```

**Проверка:** код 137 = 128 + 9: `sleep` с PID 1 не обработал SIGTERM, и Docker послал SIGKILL.

## Часть 4. Публикация порта и логи

```bash
docker run -d --name learn-web -p 18081:80 nginx:1.27-alpine            # host port 18081 -> container port 80
sleep 2
curl -s -o /dev/null -w '%{http_code}\n' http://localhost:18081         # expect 200
docker port learn-web                                                   # where the port is published
docker logs --tail 1 learn-web                                          # the request is in the log
docker stop learn-web
docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-web # nginx handles SIGTERM: 0
```

```text
<id>
200
80/tcp -> 0.0.0.0:18081
80/tcp -> [::]:18081
172.17.0.1 - - [28/Dec/2026:16:18:31 +0000] "GET / HTTP/1.1" 200 615 "-" "curl/8.14.1" "-"
learn-web
exited exit=0
```

**Проверка:** ответ 200. Ошибка `port is already allocated` означает, что порт занят: возьмите другой.

## Убрать за собой

```bash
docker rm -f learn-web learn-sleep 2>/dev/null
docker ps -a --filter name=learn- --format '{{.Names}}' | grep -E 'learn-(web|sleep)' || echo "nothing left"
```

```text
learn-web
nothing left
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
