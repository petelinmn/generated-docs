---
title: "Образы и реестры: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-03
---

# Образы и реестры: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-containers-and-docker/basics.ru.md). Вывод — из реальных запусков (Docker Engine 29.6, хранилище образов containerd).

## Слои

```console
$ docker image inspect alpine:3.20 --format 'layers={{len .RootFS.Layers}} os={{.Os}} arch={{.Architecture}}'
layers=1 os=linux arch=amd64
$ docker history alpine:3.20 --no-trunc --format '{{.CreatedBy}}' | cut -c1-60
CMD ["/bin/sh"]
ADD alpine-minirootfs-3.20.10-x86_64.tar.gz / # buildkit
```

Каждая инструкция сборки (кроме метаданных) создаёт слой. У `alpine:3.20` один слой с файловой системой и запись истории для `CMD`, которая слоя не создаёт. Образ `nginx:1.27-alpine` состоит из 8 слоёв.

## Имена, теги и дайджесты

```console
$ docker tag alpine:3.20 learn/alpine:custom
$ docker image ls learn/alpine --format '{{.Repository}}:{{.Tag}}'
learn/alpine:custom
# both tags point to the same image id:
same id: yes
# the image id is a content hash:
sha256:d9e853e87e55
```

- `docker tag` создаёт второе имя для того же образа: данные не копируются, идентификатор тот же.
- Идентификатор образа — хеш содержимого: меняется содержимое — меняется идентификатор.
- Имя целиком: `registry.example.com:5000/team/app:1.4`. Без тега Docker подставляет `latest`.

## Локальный реестр: push и pull

```console
$ docker run -d --name learn-reg -p 15000:5000 registry:2
<container id>
$ docker tag alpine:3.20 localhost:15000/learn/alpine:1
$ docker push -q localhost:15000/learn/alpine:1
localhost:15000/learn/alpine:1
$ curl -s http://localhost:15000/v2/_catalog
{"repositories":["learn/alpine"]}
$ curl -s http://localhost:15000/v2/learn/alpine/tags/list
{"name":"learn/alpine","tags":["1"]}
```

Чтобы отправить образ в реестр, в его имени должен быть адрес реестра (`localhost:15000/…`). Реестр — просто HTTP-API `/v2/…`: каталог и список тегов видны через `curl`. Для `localhost` Docker разрешает обычный HTTP без TLS.

## Создание образа из контейнера

```console
$ docker run --name learn-commit alpine:3.20 sh -c 'echo data > /note.txt'
$ docker diff learn-commit
A /note.txt
$ docker commit learn-commit learn/committed:1
sha256:<id>
$ docker image inspect learn/committed:1 --format 'layers={{len .RootFS.Layers}}'
layers=2
```

`docker diff` показывает изменения (`A` — добавлен файл), `commit` превращает их в новый слой: стало 2 слоя вместо 1. Такой образ нельзя воспроизвести по описанию — для поставки используйте [Dockerfile](../03-dockerfile/basics.ru.md).

## Типичные ошибки новичков

- ❌ Считать тег неизменным → ✅ тег можно перенаправить; для строгой фиксации используйте дайджест.
- ❌ Пушить без адреса реестра в имени → ✅ `docker tag` с префиксом реестра, затем `push`.
- ❌ Полагаться на `latest` → ✅ точный тег.
- ❌ Собирать образы через `commit` → ✅ Dockerfile.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [03 · Dockerfile](../03-dockerfile/overview.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/basics.ru.md)

## Источники

- [What is an image? — Docker Docs](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-an-image/)
- [docker image tag — Docker Docs](https://docs.docker.com/reference/cli/docker/image/tag/)
- [Deploy a registry server — Docker Docs](https://docs.docker.com/registry/deploying/)
