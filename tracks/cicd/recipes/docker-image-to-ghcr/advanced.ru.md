---
title: "Образ Docker в GHCR: продвинутая теория"
lang: ru
track: cicd
kind: recipe
doc: advanced
slug: docker-image-to-ghcr
part: 2
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Образ Docker в GHCR: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Тег может переехать

```console
$ docker build -q -t localhost:15055/learn/hello:1.0.0 --build-arg VERSION=1.0.0-rebuilt .
$ docker push -q localhost:15055/learn/hello:1.0.0
$ docker run --rm --pull=always -q localhost:15055/learn/hello:1.0.0
hello from 1.0.0-rebuilt
$ docker run --rm localhost:15055/learn/hello@sha256:2170ccc44aac…
hello from 1.0.0
```

Тот же тег теперь указывает на другое содержимое, а запуск по дайджесту даёт прежний образ.

## Теги из событий git

```yaml
- uses: docker/metadata-action@v6
  id: meta
  with:
    images: ghcr.io/${{ github.repository }}
    tags: |
      type=ref,event=branch
      type=ref,event=pr
      type=semver,pattern={{version}}
      type=semver,pattern={{major}}.{{minor}}
      type=sha
```

Результат работы действия для репозитория `octo/Demo` и коммита `1a2b3c4…`:

| Событие | Теги `ghcr.io/octo/demo` |
|---|---|
| push в `main` | `main`, `sha-1a2b3c4` |
| pull request 7 | `pr-7`, `sha-1a2b3c4` |
| тег `v1.2.3` | `1.2.3`, `1.2`, `sha-1a2b3c4`, `latest` |
| тег `v1.3.0-rc.1` | `1.3.0-rc.1`, `sha-1a2b3c4` |

Имя приведено к нижнему регистру. `latest` появился только у стабильной semver-версии; предрелиз не получил ни `latest`, ни `1.3`.

## Метки OCI

Для тега `v1.2.3`:

```text
org.opencontainers.image.created=<build time>
org.opencontainers.image.description=demo service
org.opencontainers.image.licenses=
org.opencontainers.image.revision=1a2b3c4d5e6f7a8b9c0d1a2b3c4d5e6f7a8b9c0d
org.opencontainers.image.source=https://github.com/octo/Demo
org.opencontainers.image.title=Demo
org.opencontainers.image.url=https://github.com/octo/Demo
org.opencontainers.image.version=1.2.3
```

`org.opencontainers.image.source` связывает пакет GHCR с репозиторием.

## Полный workflow

`.github/workflows/image.yml`:

```yaml
name: image
on:
  push:
    branches: [main]
    tags: ['v*.*.*']
  pull_request:
permissions:
  contents: read
jobs:
  image:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
      id-token: write
      attestations: write
    steps:
      - uses: actions/checkout@v7
      - uses: docker/setup-buildx-action@v4
      - uses: docker/login-action@v4
        if: github.event_name != 'pull_request'
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/metadata-action@v6
        id: meta
        with:
          images: ghcr.io/${{ github.repository }}
          tags: |
            type=ref,event=branch
            type=ref,event=pr
            type=semver,pattern={{version}}
            type=semver,pattern={{major}}.{{minor}}
            type=sha
      - uses: docker/build-push-action@v7
        id: build
        with:
          context: .
          push: ${{ github.event_name != 'pull_request' }}
          tags: ${{ steps.meta.outputs.tags }}
          labels: ${{ steps.meta.outputs.labels }}
          build-args: VERSION=${{ steps.meta.outputs.version }}
          cache-from: type=gha
          cache-to: type=gha,mode=max
      - uses: actions/attest-build-provenance@v4
        if: github.event_name != 'pull_request'
        with:
          subject-name: ghcr.io/${{ github.repository }}
          subject-digest: ${{ steps.build.outputs.digest }}
          push-to-registry: true
```

- На pull request образ только собирается: вход и публикация пропущены.
- `cache-from/to: type=gha` хранит слои в кэше Actions.
- Аттестация связывает дайджест с workflow, который его собрал; проверить можно командой `gh attestation verify oci://ghcr.io/OWNER/APP:TAG --repo OWNER/APP`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
