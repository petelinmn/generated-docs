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
updated: 2026-12-28
---

# Образы и реестры: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 01](../01-containers-and-docker/basics.ru.md). Вывод — из реальных запусков (Docker Engine 29.6, хранилище образов containerd).

## О чём этот модуль

[Модуль 01](../01-containers-and-docker/basics.ru.md) запускал контейнеры из готовых образов, не объясняя, откуда они берутся и чем отличаются версии. Для магазина важно знать, какая именно версия приложения работает, и уметь доставить её на другой сервер. К концу модуля читатель умеет:

- объяснить, что такое слой, тег, дайджест и реестр;
- назвать образ полным именем и поставить на него второе имя;
- опубликовать образ в локальный реестр и найти его там;
- объяснить, почему тег нельзя считать неизменным, а дайджест можно.

## Модель: образ — стопка слоёв с именами

**Слой (layer)** — набор изменений файловой системы; образ — стопка слоёв плюс метаданные, например команда запуска. **Тег (tag)** — читаемое имя версии (`1.0`, `3.20`), которое указывает на образ и может быть перенаправлено на другой. **Дайджест (digest)** — хэш содержимого образа вида `sha256:…`: он однозначно определяет образ. **Реестр (registry)** — сервер, где образы хранятся и откуда их скачивают; сам реестр — это HTTP-API `/v2/…`.

Аналогия: образ — книга, слои — главы, тег — название издания на обложке, дайджест — ISBN. Издательство может выпустить другую книгу под тем же названием «1.0», а ISBN у каждой книги свой.

```mermaid
flowchart LR
  L1[layer 1: base files] --> IMG[image]
  L2[layer 2: app files] --> IMG
  IMG --> D[digest sha256: content hash]
  T1[tag 1.0] -.-> IMG
  T2[tag latest] -.-> IMG
  IMG -->|push| R[(registry: localhost:15000)]
  R -->|pull| H[another host]
```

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

## Сценарий: релиз 1.0 и перенесённый тег

Скрипт публикует в локальный реестр образ магазина под тегом `1.0`, запоминает его дайджест, затем публикует под тем же тегом другое содержимое (роль новой сборки играет `alpine:3.22`) и сравнивает, что получается по тегу и по дайджесту:

`tags.sh`:

```bash
#!/usr/bin/env bash
# A tag can move, a digest cannot: publish two "releases" under one tag and pin the first by digest.
set -u
docker rm -f learn-reg >/dev/null 2>&1
docker run -d --name learn-reg -p 15000:5000 registry:2 >/dev/null
sleep 2
R=localhost:15000/learn/shop
docker tag alpine:3.20 $R:1.0 && docker push -q $R:1.0 >/dev/null
D1=$(docker image inspect alpine:3.20 --format '{{index .RepoDigests 0}}' | cut -d@ -f2)
echo "release 1.0 -> $(echo $D1 | cut -c1-19)..."
docker tag alpine:3.22 $R:1.0 && docker push -q $R:1.0 >/dev/null        # the same tag, other content
curl -s http://localhost:15000/v2/learn/shop/tags/list
echo
echo "tag 1.0 now points to alpine 3.22: $(docker run --rm $R:1.0 cat /etc/alpine-release)"
echo "digest D1 still has the old one:   $(docker run --rm alpine@$D1 cat /etc/alpine-release)"
docker rm -f learn-reg >/dev/null
docker rmi $R:1.0 >/dev/null
```

```text
release 1.0 -> sha256:d9e853e87e55...
{"name":"learn/shop","tags":["1.0"]}

tag 1.0 now points to alpine 3.22: 3.22.8
digest D1 still has the old one:   3.20.10
```

### Разбор

- В первой строке запомнен дайджест исходного образа: хэш содержимого.
- Список тегов реестра после второй публикации содержит один `1.0`: тег переписан, а не добавлен.
- Запуск по тегу `1.0` теперь даёт Alpine 3.22.8 — другой образ под тем же именем.
- Запуск по дайджесту даёт прежний Alpine 3.20.10: содержимое по хэшу не изменить.
- Поэтому для воспроизводимых развёртываний образ закрепляют дайджестом или неизменяемым тегом, а `latest` не используют.

## Когда что использовать

| Способ обращения | Подходит | Не подходит, лучше |
|---|---|---|
| тег `latest` | быстрые опыты на своей машине | любое развёртывание: содержимое неизвестно |
| точный тег (`1.4.2`) | читаемые релизы при соглашении «теги не переписываем» | если реестр допускает перезапись: дайджест |
| дайджест (`@sha256:…`) | воспроизводимое развёртывание, проверка безопасности | ручная работа: непонятно, что за версия |
| `docker commit` | быстро сохранить состояние для расследования | поставка: образ невозможно воспроизвести, нужен Dockerfile ([модуль 03](../03-dockerfile/basics.ru.md)) |

Сравнение с аналогами: пакеты npm и pip имеют версии и контрольные суммы, образ — то же для целой файловой системы. Реестры бывают публичные (Docker Hub), облачные и свои; безопасность публикации — в [модуле 11](../11-registries-and-ci/basics.ru.md).

## Попробуйте сами

1. Поставьте второе имя `docker tag alpine:3.20 learn/alpine:custom` и удалите его `docker rmi learn/alpine:custom`. Останется ли `alpine:3.20`?
2. Выполните `docker push learn/alpine:custom` без адреса реестра. Куда пойдёт образ и что ответит сервер?
3. Как получить дайджест локального образа, чтобы закрепить его в `docker run`?

<details>
<summary>Ответы</summary>

1. Да: `rmi` убирает только имя (`Untagged: learn/alpine:custom`), а образ и его второе имя `alpine:3.20` остаются.
2. Имя без адреса означает Docker Hub: ответ `push access denied, repository does not exist or may require authorization`. Для своего реестра в имени нужен его адрес.
3. `docker image inspect alpine:3.20 --format '{{index .RepoDigests 0}}'`, как в сценарии; затем `docker run alpine@sha256:…`.

</details>

## Типичные ошибки новичков

- ❌ Считать тег неизменным → ✅ тег можно перенаправить; для строгой фиксации используйте дайджест.
- ❌ Пушить без адреса реестра в имени → ✅ `docker tag` с префиксом реестра, затем `push`.
- ❌ Полагаться на `latest` → ✅ точный тег.
- ❌ Собирать образы через `commit` → ✅ Dockerfile.

## Итоги

- Образ — стопка слоёв и метаданные; контейнер — запущенный образ.
- Тег — перенаправляемое имя, дайджест — хэш содержимого и не меняется.
- Образ в реестр публикуют под именем с адресом реестра; сам реестр — HTTP-API.
- `latest` и перезаписываемые теги не подходят для воспроизводимых развёртываний.
- `docker commit` годится для расследований, не для поставки.

**Дальше:** как описать сборку образа файлом, чтобы её можно было повторить, — в [модуле 03](../03-dockerfile/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [03 · Dockerfile](../03-dockerfile/overview.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/basics.ru.md)

## Источники

- [What is an image? — Docker Docs](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-an-image/)
- [docker image tag — Docker Docs](https://docs.docker.com/reference/cli/docker/image/tag/)
- [Deploy a registry server — Docker Docs](https://docs.docker.com/registry/deploying/)
