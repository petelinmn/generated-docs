---
title: "Тома и данные: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Тома и данные: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md).

## Синтаксис `--mount`

```console
$ docker run --rm --mount type=volume,source=learn-vol2,target=/d alpine:3.20 sh -c "echo ok > /d/f; cat /d/f"
ok
```

`--mount` задаёт параметры явно через `ключ=значение`: `type=volume|bind|tmpfs`, `source` (или `src`), `target` (или `dst`), `readonly`. Поведение с несуществующей папкой источника зависит от окружения: в нашем запуске на Docker Desktop (Windows) папка была создана молча, поэтому наличие источника проверяйте сами.

## Резервное копирование тома

Том копируют через временный контейнер, который монтирует и том, и папку хоста:

```bash
docker run --rm -v learn-vol:/data:ro -v "$PWD/backup:/backup" alpine:3.20 \
  tar czf /backup/data.tgz -C /data .
```

Восстановление — обратная операция (`tar xzf` в новый том). Не копируйте файлы тома напрямую с диска хоста: путь зависит от окружения (в Docker Desktop это Linux-VM).

## Общий том и права доступа

- Один том можно подключить к нескольким контейнерам (сервис пишет, другой читает).
- Права на файлы определяются числовыми UID/GID: процесс с другим UID внутри контейнера может не иметь доступа к файлам, созданным под root. Решения: `--user`, `chown` при старте, `USER` в Dockerfile.
- Когда в пустой именованный том монтируют папку, в которой образ уже содержит файлы, Docker копирует эти файлы в том при первом монтировании. Для bind mount так не происходит: содержимое образа в этой папке скрывается.

## Лучшие практики

- Для данных production — именованные тома, не bind mount.
- Явные имена томов и префиксы проекта; удаляйте ненужные (`docker volume rm`).
- `:ro` для всего, что контейнер не должен менять.
- Не кладите секреты в тома без необходимости; для временных — tmpfs.

## Частые ошибки

- ❌ Bind mount поверх папки образа ожидая видеть файлы образа → ✅ монтирование скрывает содержимое.
- ❌ `docker volume prune` на общей машине → ✅ удаляйте тома по имени.
- ❌ Резервная копия «копированием из /var/lib/docker» → ✅ временный контейнер с `tar`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Volumes — back up, restore — Docker Docs](https://docs.docker.com/engine/storage/volumes/#back-up-restore-or-migrate-data-volumes)
- [--mount flag — docker container run](https://docs.docker.com/reference/cli/docker/container/run/#mount)
