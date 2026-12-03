---
title: "Тома и данные: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Тома и данные: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Engine 29.6.

## Справочник

| Тип | Флаги | Ключевые параметры `--mount` |
|---|---|---|
| Том | `-v имя:путь[:ro]` | `type=volume,source=имя,target=путь,readonly` |
| Bind mount | `-v /хост:путь[:ro]` | `type=bind,source=/хост,target=путь,readonly` |
| tmpfs | `--tmpfs путь` | `type=tmpfs,target=путь,tmpfs-size=…` |

| Команда | Назначение |
|---|---|
| `docker volume create/ls/inspect/rm/prune` | управление томами |
| `docker run -v …`, `--mount …` | подключение |
| `docker rm -v` | удалить вместе с контейнером анонимные тома |
| `docker volume prune` | удалить неиспользуемые тома |

Анонимный том создаётся, если в `-v` указан только путь (`-v /data`) или в образе есть `VOLUME`: у него случайное имя, и он накапливается.

## Внутреннее устройство

- **Драйвер `local`:** тома лежат в каталоге данных Docker на хосте (в Docker Desktop — внутри Linux-VM); Docker монтирует их в контейнер как bind mount с общей области.
- **Другие драйверы:** плагины томов (NFS, облачные диски) подключаются через `--driver`.
- **Порядок слоёв:** монтирование выполняется поверх файловой системы контейнера и скрывает то, что лежит по тому же пути в образе.
- **`VOLUME` в Dockerfile:** помечает путь как точку монтирования; если том не указан явно, создаётся анонимный.

## Подвохи

### 1. Анонимные тома копятся

`VOLUME` в образе и `-v /path` создают анонимные тома; `docker rm` без `-v` их оставляет.

### 2. Имя или путь

`-v data:/x` создаёт том `data`; `-v ./data:/x` — папку. Опечатка без `./` тихо создаст том.

### 3. Права и UID

Файлы создаются под UID процесса в контейнере; на хосте (bind mount) они могут оказаться с чужим владельцем.

### 4. Bind mount на Windows и macOS

Скорость и права зависят от слоя виртуализации файловой системы; тяжёлые операции быстрее на томе.

### 5. `docker volume prune`

Удаляет тома, не используемые ни одним контейнером, в том числе нужные данные остановленных контейнеров. На общей машине опасен.

## Компромиссы и альтернативы

- **Том или bind mount:** переносимость и скорость против прямого доступа с хоста.
- **Том или объектное хранилище/база вне контейнера:** простота против масштабируемости и надёжности.
- **tmpfs или шифрование на диске:** отсутствие следов на диске против ограничения памяти.

## Вопросы с собеседований

<details><summary>1. Чем том отличается от bind mount?</summary>

Том создаётся и управляется Docker и не зависит от структуры папок хоста; bind mount подключает конкретную папку хоста по абсолютному пути.

→ [Основы](basics.ru.md#что-выбрать)

</details>

<details><summary>2. Что происходит с данными при `docker rm`?</summary>

Записываемый слой удаляется; данные в томах и bind mount остаются.

→ [Основы](basics.ru.md#именованный-том)

</details>

<details><summary>3. Как отличить том от bind mount в `-v`?</summary>

Если источник — имя без слеша (`data:/x`), это том; если путь (`./data:/x`, `/abs:/x`) — bind mount.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

<details><summary>4. Для чего tmpfs?</summary>

Для временных данных в памяти, которые не должны попасть на диск и пропадают при остановке контейнера.

→ [Основы](basics.ru.md#tmpfs)

</details>

<details><summary>5. Что делает `:ro`?</summary>

Подключает том или папку только для чтения: запись даёт `Read-only file system`.

→ [Основы](basics.ru.md#bind-mount)

</details>

<details><summary>6. Подвох: bind mount скрыл файлы образа. Почему?</summary>

Монтирование накрывает папку образа содержимым хоста; в отличие от пустого тома, файлы образа не копируются.

→ [Продвинутый](advanced.ru.md#общий-том-и-права-доступа)

</details>

<details><summary>7. Как сделать резервную копию тома?</summary>

Запустить временный контейнер, монтирующий том (лучше с `:ro`) и папку хоста, и выполнить `tar` внутри.

→ [Продвинутый](advanced.ru.md#резервное-копирование-тома)

</details>

<details><summary>8. Чем `--mount` лучше `-v`?</summary>

Явные ключи `ключ=значение`: запись легче читать и проверять, особенно со многими параметрами.

→ [Продвинутый](advanced.ru.md#синтаксис---mount)

</details>

<details><summary>9. Почему процесс не может писать в том?</summary>

Часто из-за несовпадения UID/GID: файлы принадлежат другому пользователю. Решения: `--user`, `chown`, `USER` в Dockerfile.

→ [Продвинутый](advanced.ru.md#общий-том-и-права-доступа)

</details>

<details><summary>10. Можно ли подключить один том к нескольким контейнерам?</summary>

Да. Но параллельная запись в одни и те же файлы требует согласования на уровне приложения.

→ [Продвинутый](advanced.ru.md#общий-том-и-права-доступа)

</details>

<details><summary>11. Где физически лежат данные тома в Docker Desktop?</summary>

Внутри Linux-VM Docker Desktop, не в обычной папке Windows; напрямую их не копируют.

→ [Продвинутый](advanced.ru.md#резервное-копирование-тома)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- Файловая система Linux: [Linux · 02](../../../linux/modules/02-filesystem/overview.ru.md)

## Источники

- [Storage overview — Docker Docs](https://docs.docker.com/engine/storage/)
- [docker volume — Docker Docs](https://docs.docker.com/reference/cli/docker/volume/)
- [VOLUME — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#volume)
