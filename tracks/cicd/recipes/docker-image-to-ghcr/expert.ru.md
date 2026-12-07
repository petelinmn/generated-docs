---
title: "Образ Docker в GHCR: экспертная теория"
lang: ru
track: cicd
kind: recipe
doc: expert
slug: docker-image-to-ghcr
part: 2
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Образ Docker в GHCR: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Мультиплатформенный образ

```console
$ docker buildx create --name learn-ghcr-builder --driver docker-container --driver-opt network=host
$ docker buildx build --builder learn-ghcr-builder --platform linux/amd64,linux/arm64 -t localhost:15055/learn/hello:2.0.0 --build-arg VERSION=2.0.0 --cache-to type=registry,ref=localhost:15055/learn/hello:buildcache,mode=max --push .
$ docker buildx imagetools inspect localhost:15055/learn/hello:2.0.0
Name:      localhost:15055/learn/hello:2.0.0
MediaType: application/vnd.oci.image.index.v1+json
  Name:        localhost:15055/learn/hello:2.0.0@sha256:27b0a4e50c9aa58c9259c4c43602c0ddb8ea4e287652f1ac8556d9a5d4513c72
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    linux/amd64
  Name:        localhost:15055/learn/hello:2.0.0@sha256:453c25e7307fec24a8e16763bd262f3949d4d618dddfd1f0641eaf7e123a446a
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    linux/arm64
  Name:        localhost:15055/learn/hello:2.0.0@sha256:be5c616325fca3d694e6a52bc842e545d8743b7000874875fccba80b8c180cc0
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    unknown/unknown
  Name:        localhost:15055/learn/hello:2.0.0@sha256:f7dd54ed67841f86a130ac4c800581881beb743aaf3a763af6bd620a71e9e3de
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    unknown/unknown
```

По одному тегу лежит индекс с манифестами для каждой платформы. Записи `unknown/unknown` — аттестации BuildKit, а не лишняя платформа. Если сборка выполняет команды другой архитектуры (`RUN`), нужна эмуляция (`docker/setup-qemu-action`) или родные runner.

## Кэш в registry

Локальный кэш builder очищен, слои берутся из registry:

```console
$ docker buildx build --builder learn-ghcr-builder --platform linux/amd64 --build-arg VERSION=2.0.0 --cache-from type=registry,ref=localhost:15055/le…
#6 importing cache manifest from localhost:15055/learn/hello:buildcache
#9 [2/3] WORKDIR /app
#9 CACHED
#10 [3/3] COPY app.py .
#10 CACHED
```

После изменения `app.py`:

```console
$ docker buildx build --builder learn-ghcr-builder --platform linux/amd64 --build-arg VERSION=2.0.0 --cache-from type=registry,ref=localhost:15055/le…
#1 DONE 0.0s
#2 DONE 0.3s
#3 CACHED
#4 DONE 0.3s
#5 DONE 0.0s
#6 DONE 0.0s
#7 DONE 0.0s
#8 DONE 0.0s
#9 [2/3] WORKDIR /app
#9 CACHED
#10 [3/3] COPY app.py .
#10 DONE 0.0s
```

Слой `COPY` и всё после него собираются заново. `mode=max` сохраняет и слои промежуточных стадий.

## Секрет в ARG остаётся в образе

```dockerfile
# syntax=docker/dockerfile:1
FROM alpine:3.22
ARG TOKEN
RUN echo "downloading with token" && test -n "$TOKEN"
```

```console
$ docker history --no-trunc --format '{{.CreatedBy}}' learn/leak:1
RUN |1 TOKEN=demo-not-a-secret /bin/sh -c echo "downloading with token" && test -n "$TOKEN" # buildkit
ARG TOKEN=demo-not-a-secret
```

Правильно — монтировать секрет на время одной инструкции:

```dockerfile
# syntax=docker/dockerfile:1
FROM alpine:3.22
RUN --mount=type=secret,id=token,env=TOKEN echo "downloading with token" && test -n "$TOKEN"
```

```console
$ BUILD_TOKEN=demo-not-a-secret docker build -q -t learn/safe:1 -f Dockerfile.safe --secret id=token,env=BUILD_TOKEN .
$ docker history --no-trunc --format '{{.CreatedBy}}' learn/safe:1
RUN /bin/sh -c echo "downloading with token" && test -n "$TOKEN" # buildkit
```

В `build-push-action` для этого есть вход `secrets`. Образ с утёкшим секретом удалить мало — секрет нужно отозвать.

## Продвижение без пересборки

`.github/workflows/promote.yml`:

```yaml
name: promote
on:
  workflow_dispatch:
    inputs:
      digest:
        required: true
        type: string
permissions:
  packages: write
jobs:
  tag:
    runs-on: ubuntu-latest
    environment: production
    steps:
      - uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - run: docker buildx imagetools create -t "$IMAGE:production" "$IMAGE@$DIGEST"
        env:
          IMAGE: ghcr.io/${{ github.repository }}
          DIGEST: ${{ inputs.digest }}
```

`imagetools create` добавляет тег существующему манифесту в registry: в production попадает ровно тот образ, который тестировали.

## Особенности GHCR и альтернативы

- Новый пакет по умолчанию приватный; видимость и доступ настраиваются в параметрах пакета.
- Кластеру для приватного образа нужен `imagePullSecrets` с токеном `read:packages`.
- Пакет, созданный не из workflow, нужно связать с репозиторием и дать ему доступ на запись.
- Старые теги и нетегированные манифесты накапливаются: настройте очистку, не удаляя манифесты, на которые ссылаются индексы.

| Вариант | Плюс | Минус |
|---|---|---|
| GHCR | не нужны внешние секреты | привязка к GitHub |
| Docker Hub | привычный публичный реестр | отдельный токен, лимиты |
| Registry облака | близко к кластеру, OIDC | настройка в облаке |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какое право нужно для публикации?</summary>

`packages: write`.

→ [основы](basics.ru.md#workflow)

</details>

<details><summary>2. Может ли тег измениться?</summary>

Да, он переназначается.

→ [продвинутая](advanced.ru.md#тег-может-переехать)

</details>

<details><summary>3. Получит ли предрелиз `latest`?</summary>

Нет.

→ [продвинутая](advanced.ru.md#теги-из-событий-git)

</details>

<details><summary>4. Что такое `unknown/unknown`?</summary>

Аттестации BuildKit.

→ [эксперт](expert.ru.md#мультиплатформенный-образ)

</details>

<details><summary>5. Почему нельзя передавать секрет через `ARG`?</summary>

Он виден в истории образа.

→ [эксперт](expert.ru.md#секрет-в-arg-остаётся-в-образе)

</details>

<details><summary>6. Как продвинуть образ без пересборки?</summary>

`imagetools create` по дайджесту.

→ [эксперт](expert.ru.md#продвижение-без-пересборки)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [08 · Контейнеры в CI](../../modules/08-containers-in-ci/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- Образы Docker
- BuildKit
- Registry

## Источники

- [Working with the Container registry](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-container-registry)
- [metadata-action](https://github.com/docker/metadata-action/blob/v6/README.md)
- [BuildKit cache backends](https://docs.docker.com/build/cache/backends/)
- [Build secrets](https://docs.docker.com/build/building/secrets/)
- [Artifact attestations](https://docs.github.com/en/actions/how-tos/secure-your-work/use-artifact-attestations/use-artifact-attestations)
