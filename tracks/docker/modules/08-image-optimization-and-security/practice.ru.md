---
title: "Практикум: размер и безопасность образа"
lang: ru
track: docker
kind: module
doc: practice
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Практикум: размер и безопасность образа

🌐 **Русский** · [English](practice.en.md)

Размер базовых образов, запуск не от root, снятие capabilities и файловая система только для чтения. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

```bash
docker pull -q alpine:3.20
docker pull -q python:3.12-alpine
docker pull -q python:3.12-slim
mkdir -p /tmp/docker08 && cd /tmp/docker08
```

```text
docker.io/library/alpine:3.20
docker.io/library/python:3.12-alpine
docker.io/library/python:3.12-slim
```

## Часть 1. Размер начинается с базового образа

```bash
for i in alpine:3.20 python:3.12-alpine python:3.12-slim; do echo "$i: $(( $(docker image inspect $i --format '{{.Size}}') / 1048576 )) MiB"; done
```

```text
alpine:3.20: 3 MiB
python:3.12-alpine: 17 MiB
python:3.12-slim: 41 MiB
```

## Часть 2. Не root

```bash
printf 'FROM alpine:3.20\nRUN adduser -D -u 10001 appuser\nUSER 10001\nCMD ["id"]\n' > Dockerfile
docker build -q -t learn/nonroot:1 .
docker run --rm alpine:3.20 id -u                  # default: 0, root
docker run --rm learn/nonroot:1 id                 # the user from USER
MSYS_NO_PATHCONV=1 docker run --rm learn/nonroot:1 sh -c 'echo x > /etc/f'     # expect: Permission denied
```

```text
sha256:<id>
0
uid=10001(appuser) gid=10001(appuser) groups=10001(appuser)
sh: can't create /etc/f: Permission denied
```

## Часть 3. Capabilities

```bash
docker run --rm alpine:3.20 sh -c 'touch f && chown 1:1 f && echo "chown ok"'
docker run --rm --cap-drop ALL alpine:3.20 sh -c 'touch f && chown 1:1 f && echo "chown ok"'          # expect: Operation not permitted
docker run --rm --cap-drop ALL --cap-add CHOWN alpine:3.20 sh -c 'touch f && chown 1:1 f && echo "chown ok"'
docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs proc/self/status
```

```text
chown ok
chown: f: Operation not permitted
chown ok
NoNewPrivs:	1
```

## Часть 4. Только чтение

```bash
MSYS_NO_PATHCONV=1 docker run --rm --read-only alpine:3.20 sh -c 'echo x > /f'                       # expect: Read-only file system
MSYS_NO_PATHCONV=1 docker run --rm --read-only --tmpfs /tmp alpine:3.20 sh -c 'echo x > /tmp/f && echo ok'
```

```text
sh: can't create /f: Read-only file system
ok
```

**Проверка:** запись в `/` запрещена, а в `tmpfs` разрешена.

## Убрать за собой

```bash
docker rmi learn/nonroot:1 >/dev/null && echo removed
cd ~ && rm -rf /tmp/docker08
```

```text
removed
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
