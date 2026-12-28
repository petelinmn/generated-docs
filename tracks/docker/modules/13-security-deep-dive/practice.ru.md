---
title: "Практикум: безопасность контейнера в деталях"
lang: ru
track: docker
kind: module
doc: practice
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Практикум: безопасность контейнера в деталях

🌐 **Русский** · [English](practice.en.md)

`no-new-privileges`, seccomp, лимит процессов, непривилегированные порты и секреты в образе. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

```bash
docker pull -q alpine:3.20
```

```text
docker.io/library/alpine:3.20
```

## Часть 1. no-new-privileges и seccomp

```bash
docker run --rm alpine:3.20 grep NoNewPrivs proc/self/status
docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs proc/self/status
docker run --rm alpine:3.20 grep Seccomp: proc/self/status                                        # 2 = filtering is on
```

```text
NoNewPrivs:	0
NoNewPrivs:	1
Seccomp:	2
```

## Часть 2. Лимит процессов

```bash
docker run --rm --pids-limit 20 alpine:3.20 sh -c 'for i in $(seq 1 40); do sleep 2 & done; wait' 2>&1 | grep -c -i "resource temporarily"   # forks are refused
```

```text
1
```

## Часть 3. Не root и порты ниже 1024

```bash
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 cat /proc/sys/net/ipv4/ip_unprivileged_port_start   # 0: any port is allowed
docker run --rm --user 10001 alpine:3.20 sh -c 'timeout 1 nc -l -p 80; echo "exit $?"'             # listening works
docker run --rm --user 10001 --sysctl net.ipv4.ip_unprivileged_port_start=1024 alpine:3.20 sh -c 'timeout 1 nc -l -p 80; echo "exit $?"'
```

```text
0
exit 143
punt!
Terminated
nc: bind: Permission denied
exit 1
```

**Проверка:** `exit 143` — `nc` слушал порт, пока его не остановил `timeout`; `Permission denied` — порт ниже 1024 запрещён без capability.

## Часть 4. Что отключает защиту

⚠️ Проверить: эти команды снимают защиту хоста и здесь не выполнялись. Они приведены, чтобы узнавать такие параметры на ревью; запускайте только в одноразовой виртуальной машине.

```bash
docker run --rm --security-opt seccomp=unconfined alpine:3.20 grep Seccomp: proc/self/status     # no system call filter
docker run --rm --privileged alpine:3.20 grep CapEff proc/self/status                            # every capability
docker run --rm -v /var/run/docker.sock:/var/run/docker.sock:ro alpine:3.20 true                 # :ro does not protect the API
```

## Часть 5. Секреты в образе

```bash
mkdir -p /tmp/docker13 && cd /tmp/docker13
printf 'FROM alpine:3.20\nENV TOKEN=abc123\nRUN echo secret > s && rm s\n' > Dockerfile
docker build -q -t learn/leak:1 .
docker history --no-trunc --format '{{.CreatedBy}}' learn/leak:1 | grep -E 'TOKEN|secret'         # visible to anyone with the image
```

```text
sha256:<id>
RUN /bin/sh -c echo secret > s && rm s # buildkit
ENV TOKEN=abc123
```

**Проверка:** и значение `ENV`, и команда с секретом читаются из истории образа.

## Убрать за собой

```bash
docker rmi learn/leak:1 > /dev/null && echo removed
cd ~ && rm -rf /tmp/docker13
```

```text
removed
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
