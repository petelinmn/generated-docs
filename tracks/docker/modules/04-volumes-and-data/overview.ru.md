---
title: "Тома и данные"
lang: ru
track: docker
kind: module
doc: overview
slug: 04-volumes-and-data
part: 1
levels: [1, 2, 3, 4]
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Тома и данные

🌐 **Русский** · [English](overview.en.md)

> Данные контейнера исчезают вместе с ним — всё, что нужно сохранить, хранят в томе, bind mount или в памяти (tmpfs).

## Коротко

Записываемый слой контейнера удаляется при `docker rm`. Чтобы данные пережили контейнер, их размещают вне него: в **томе** (volume) — хранилище под управлением Docker, в **bind mount** — папке хоста, подключённой в контейнер, или в **tmpfs** — оперативной памяти (данные пропадают при остановке).

## Ключевые идеи

- **Том (volume):** создаётся и управляется Docker, переживает контейнеры, общий для нескольких контейнеров.
- **Bind mount:** конкретная папка или файл хоста; удобно для разработки.
- **tmpfs:** временные данные в памяти, не попадают на диск.
- **`-v` и `--mount`:** две записи одного и того же; `--mount` явнее.
- **Режим `:ro`:** монтирование только для чтения.
- **Тома не входят в образ** и не удаляются командой `docker rm` (без `-v`).

## Минимальный пример

```console
$ docker volume create learn-vol
learn-vol
$ docker run --rm -v learn-vol:/data alpine:3.20 sh -c "echo saved > /data/note.txt"
$ docker run --rm -v learn-vol:/data alpine:3.20 cat /data/note.txt   # a new container, same data
saved
```

Данные пережили оба контейнера. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что использовать |
|---|---|
| База данных, загрузки пользователей | том |
| Исходный код при разработке | bind mount |
| Временные файлы, секреты в памяти | tmpfs |
| Конфигурация, которую нужно только читать | bind mount с `:ro` |

- ❌ Не храните данные в записываемом слое контейнера.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | тома, bind mount, tmpfs, `:ro` |
| [2. Продвинутая теория](advanced.ru.md) | `--mount`, резервное копирование, права, разделение между контейнерами |
| [3. Экспертная теория](expert.ru.md) | драйверы, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 04-volumes-and-data level 5` |
| 6. Тесты | пока не создан — `/learn docker 04-volumes-and-data level 6` |

## Связанные материалы

- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/overview.ru.md), [03 · Dockerfile](../03-dockerfile/overview.ru.md)
- Дальше: [05 · Сети](../05-networking/overview.ru.md)
- В Kubernetes: [Хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- Основа: [Linux: диски и файловые системы](../../../linux/modules/13-storage-and-disks/overview.ru.md)
- [Приложение с базой данных в Compose](../../recipes/compose-app-with-db/overview.ru.md) — рецепт: том, healthcheck, порядок запуска
- [Разработка с горячей перезагрузкой](../../recipes/hot-reload-dev/overview.ru.md)
