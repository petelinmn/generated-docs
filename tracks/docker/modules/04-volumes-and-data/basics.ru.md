---
title: "Тома и данные: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Тома и данные: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-containers-and-docker/advanced.ru.md#эфемерность-и-чистка). Вывод — из реальных запусков. Путь `$PWD/work4` в примерах — папка на хосте; на Windows в Git Bash использован путь вида `C:/…`.

## Именованный том

```console
$ docker volume create learn-vol
learn-vol
$ docker run --rm -v learn-vol:/data alpine:3.20 sh -c "echo saved > /data/note.txt"
$ docker run --rm -v learn-vol:/data alpine:3.20 cat /data/note.txt   # a new container, same data
saved
$ docker volume ls --filter name=learn- --format '{{.Name}} {{.Driver}}'
learn-vol local
$ docker volume rm learn-vol
learn-vol
```

`-v имя:/путь` подключает том `имя` в `/путь`. Если тома нет, Docker создаёт его сам. Драйвер `local` хранит данные на диске хоста (в Docker Desktop — внутри Linux-VM). Контейнеры были удалены (`--rm`), а данные остались.

## Bind mount

```console
$ docker run --rm -v "$PWD/work4:/data" alpine:3.20 cat /data/host.txt   # bind mount
from host
$ docker run --rm -v "$PWD/work4:/data" alpine:3.20 sh -c "echo from container > /data/c.txt"; cat work4/c.txt
from container
$ docker run --rm -v "$PWD/work4:/data:ro" alpine:3.20 sh -c "echo x > /data/n.txt"   # read-only
sh: can't create /data/n.txt: Read-only file system
```

Bind mount подключает конкретную папку хоста: изменения видны с обеих сторон сразу. Суффикс `:ro` делает монтирование только для чтения. Источник-путь отличается от имени тома наличием слеша: `./work4` или `/abs/path` — папка, а `work4` — том.

## tmpfs

```console
$ docker run --rm --tmpfs /scratch alpine:3.20 sh -c "mount | grep /scratch | cut -d" " -f1,3,5"
tmpfs /scratch tmpfs
```

`--tmpfs` монтирует файловую систему в памяти: данные не попадают на диск и исчезают при остановке контейнера.

## Что выбрать

| Тип | Где данные | Переживает контейнер | Типичное применение |
|---|---|---|---|
| Том | под управлением Docker | да | базы данных, загрузки |
| Bind mount | папка хоста | да (это файлы хоста) | код при разработке, конфигурация |
| tmpfs | память | нет | временные данные |

## Типичные ошибки новичков

- ❌ Писать данные в слой контейнера → ✅ том.
- ❌ Путать имя тома и путь: `-v data:/x` — том, `-v ./data:/x` или `-v $PWD/data:/x` — папка → ✅ следите за форматом.
- ❌ Монтировать код без `:ro`, когда запись не нужна → ✅ `:ro`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [05 · Сети](../05-networking/overview.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/advanced.ru.md#эфемерность-и-чистка)

## Источники

- [Volumes — Docker Docs](https://docs.docker.com/engine/storage/volumes/)
- [Bind mounts — Docker Docs](https://docs.docker.com/engine/storage/bind-mounts/)
- [tmpfs mounts — Docker Docs](https://docs.docker.com/engine/storage/tmpfs/)
