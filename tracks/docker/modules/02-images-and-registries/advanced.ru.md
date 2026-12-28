---
title: "Образы и реестры: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-28
---

# Образы и реестры: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## Закрепление по дайджесту

```console
$ docker image inspect alpine:3.20 --format '{{index .RepoDigests 0}}' | cut -c1-30
alpine@sha256:d9e853e87e55526f
$ docker run --rm alpine@sha256:<digest> echo pinned   # reference by digest
pinned
```

Ссылка `имя@sha256:…` указывает на конкретное содержимое: даже если тег `3.20` перенаправят, вы получите тот же образ. В нашем окружении (хранилище образов containerd) идентификатор образа совпал с началом дайджеста. Для воспроизводимых сборок и развёртываний закрепляйте базовые образы по дайджесту (иногда вместе с тегом: `alpine:3.20@sha256:…`).

## Перенос образов без реестра

```console
$ docker save alpine:3.20 -o alpine.tar; tar -tf alpine.tar | head -4
blobs/
blobs/sha256/
blobs/sha256/<hash>
blobs/sha256/<hash>
```

`docker save` пишет образ в tar-архив (раскладка OCI, слои в `blobs/sha256/`), `docker load` читает его обратно. Это способ перенести образ в закрытую сеть.

## Удаление имён и образов

```console
$ docker tag alpine:3.20 learn/alpine:old; docker rmi learn/alpine:old
Untagged: learn/alpine:old
```

`docker rmi` снимает тег. Сам образ удаляется, когда у него не осталось тегов и ссылающихся контейнеров. Образ с работающими контейнерами удалить нельзя без `-f`.

## Ссылка на несуществующий образ

```console
$ docker run --rm learn/none:latest  # image absent locally and in registry
Unable to find image 'learn/none:latest' locally
docker: Error response from daemon: pull access denied for learn/none, repository does not exist or …
```

`docker run` сначала ищет образ локально, затем пробует скачать. Для имени без адреса реестра используется Docker Hub.

## Лучшие практики

- Точные теги (`python:3.12-alpine`), а не `latest`; в критичных местах — дайджест.
- Не храните секреты в образах: слои можно прочитать (`docker history`, `save`).
- Выбирайте маленькие базовые образы (модуль 08 трека).
- Для тегов приложения используйте версию и/или хеш коммита.

## Частые ошибки

- ❌ Пушить в чужой репозиторий Docker Hub без `docker login` → ✅ войдите и используйте своё пространство имён.
- ❌ Ожидать, что `docker commit` сохранит тома → ✅ тома не входят в образ.
- ❌ Удалять образ, пока от него запущены контейнеры → ✅ сначала остановите и удалите контейнеры.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md), [03 · Dockerfile](../03-dockerfile/overview.ru.md)

## Источники

- [docker image save — Docker Docs](https://docs.docker.com/reference/cli/docker/image/save/)
- [docker image rm — Docker Docs](https://docs.docker.com/reference/cli/docker/image/rm/)
- [Pin base image versions — Docker Docs](https://docs.docker.com/build/building/best-practices/#pin-base-image-versions)
