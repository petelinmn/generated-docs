---
title: "Практикум: тома и данные"
lang: ru
track: docker
kind: module
doc: practice
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Практикум: тома и данные

🌐 **Русский** · [English](practice.en.md)

Где остаются данные после удаления контейнера: слой контейнера, том, bind mount, tmpfs и резервная копия тома. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

В Git Bash перед командами с путями внутри контейнера стоит `MSYS_NO_PATHCONV=1`, а путь папки хоста берётся из `pwd -W`.

```bash
docker pull -q alpine:3.20
mkdir -p /tmp/docker04/work && cd /tmp/docker04
HOST=$(pwd -W 2>/dev/null || pwd)/work          # the host folder in a form Docker understands
```

```text
docker.io/library/alpine:3.20
```

## Часть 1. Слой контейнера исчезает вместе с ним

```bash
docker run --name learn-layer alpine:3.20 sh -c 'echo order-1 > orders.txt'
docker rm learn-layer
docker run --rm alpine:3.20 sh -c 'cat orders.txt || echo "the file is gone"'
```

```text
learn-layer
cat: can't open 'orders.txt': No such file or directory
the file is gone
```

## Часть 2. Именованный том

```bash
docker volume create learn-vol
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol:/data alpine:3.20 sh -c 'echo saved > /data/note.txt'
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol:/data alpine:3.20 cat /data/note.txt     # a new container, same data
docker volume ls --filter name=learn-vol --format '{{.Name}} {{.Driver}}'
```

```text
learn-vol
saved
learn-vol local
```

**Проверка:** второй контейнер прочитал `saved`.

## Часть 3. Bind mount: папка хоста

```bash
echo "from host" > work/host.txt
MSYS_NO_PATHCONV=1 docker run --rm -v "$HOST:/data" alpine:3.20 cat /data/host.txt
MSYS_NO_PATHCONV=1 docker run --rm -v "$HOST:/data" alpine:3.20 sh -c 'echo "from container" > /data/c.txt'
cat work/c.txt                                                                          # visible on the host
MSYS_NO_PATHCONV=1 docker run --rm -v "$HOST:/data:ro" alpine:3.20 sh -c 'echo x > /data/n.txt'   # read-only
```

```text
from host
from container
sh: can't create /data/n.txt: Read-only file system
```

**Проверка:** последняя команда завершается ошибкой `Read-only file system`.

## Часть 4. Синтаксис --mount и tmpfs

```bash
MSYS_NO_PATHCONV=1 docker run --rm --mount type=volume,src=learn-vol,dst=/data,readonly alpine:3.20 ls /data
MSYS_NO_PATHCONV=1 docker run --rm --tmpfs /scratch alpine:3.20 sh -c 'mount | grep /scratch | cut -d" " -f1,3,5'   # lives in memory
```

```text
note.txt
tmpfs /scratch tmpfs
```

## Часть 5. Резервная копия тома

```bash
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol:/data:ro -v "$HOST:/backup" alpine:3.20 tar czf /backup/vol.tar.gz -C /data .
docker volume create learn-vol-copy
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol-copy:/data -v "$HOST:/backup:ro" alpine:3.20 tar xzf /backup/vol.tar.gz -C /data
MSYS_NO_PATHCONV=1 docker run --rm -v learn-vol-copy:/data alpine:3.20 cat /data/note.txt
```

```text
learn-vol-copy
saved
```

**Проверка:** в новом томе лежит тот же файл.

## Убрать за собой

```bash
docker volume rm learn-vol learn-vol-copy
cd ~ && rm -rf /tmp/docker04
```

```text
learn-vol
learn-vol-copy
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
