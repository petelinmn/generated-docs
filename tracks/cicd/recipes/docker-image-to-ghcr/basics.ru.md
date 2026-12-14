---
title: "Образ Docker в GHCR: базовая теория"
lang: ru
track: cicd
kind: recipe
doc: basics
slug: docker-image-to-ghcr
part: 2
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Образ Docker в GHCR: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимальное рабочее решение: войти в `ghcr.io`, собрать и отправить образ.

## Приложение

`app.py`:

```python
import os

print(f"hello from {os.environ['APP_VERSION']}")
```

```dockerfile
# syntax=docker/dockerfile:1
FROM python:3.12-alpine
ARG VERSION=dev
ENV APP_VERSION=$VERSION
WORKDIR /app
COPY app.py .
USER 10001:10001
ENTRYPOINT ["python", "app.py"]
```

```console
$ docker build -q -t localhost:15055/learn/hello:1.0.0 --build-arg VERSION=1.0.0 .
$ docker run --rm localhost:15055/learn/hello:1.0.0
hello from 1.0.0
```

## Что происходит при push

```console
$ docker push localhost:15055/learn/hello:1.0.0
The push refers to repository [localhost:15055/learn/hello]
1.0.0: digest: sha256:2170ccc44aac2c83abf9adbabd989d45a6d6824185efda8de8479c2630c1f964 size: 856
$ docker inspect --format '{{index .RepoDigests 0}}' localhost:15055/learn/hello:1.0.0
localhost:15055/learn/hello@sha256:2170ccc44aac2c83abf9adbabd989d45a6d6824185efda8de8479c2630c1f964
```

Registry возвращает дайджест — хэш манифеста. Ниже `localhost:15055` играет роль `ghcr.io`.

## Workflow

`.github/workflows/image.yml`:

```yaml
name: image
on:
  push:
    branches: [main]
permissions:
  contents: read
  packages: write
jobs:
  push:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - run: |
          image="ghcr.io/${GITHUB_REPOSITORY,,}:$GITHUB_SHA"
          docker build -t "$image" .
          docker push "$image"
```

- `packages: write` разрешает `GITHUB_TOKEN` публиковать.
- Имя образа должно быть в нижнем регистре; `${GITHUB_REPOSITORY,,}` преобразует его в bash.
- Тег `$GITHUB_SHA` однозначно связывает образ с коммитом.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Контейнеры в CI](../../modules/08-containers-in-ci/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [Образы и registry](../../../docker/modules/02-images-and-registries/overview.ru.md)
- [Multi-stage и BuildKit](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Registry и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)

## Источники

- [Publishing Docker images](https://docs.github.com/en/actions/tutorials/publish-packages/publish-docker-images)
- [Working with the Container registry](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-container-registry)
- [metadata-action](https://github.com/docker/metadata-action/blob/v6/README.md)
- [BuildKit cache backends](https://docs.docker.com/build/cache/backends/)
- [Build secrets](https://docs.docker.com/build/building/secrets/)
- [Artifact attestations](https://docs.github.com/en/actions/how-tos/secure-your-work/use-artifact-attestations/use-artifact-attestations)
