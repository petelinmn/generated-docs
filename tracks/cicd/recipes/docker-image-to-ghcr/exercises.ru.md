---
title: "Упражнения: Образ Docker в GHCR"
lang: ru
track: cicd
kind: recipe
doc: exercises
slug: docker-image-to-ghcr
part: 2
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Упражнения: Образ Docker в GHCR

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Тег только с мажорной версией

**Задача:** добавьте правило, дающее тег `1` для `v1.2.3`.

**Ожидаемый результат:** список тегов с `1`.

<details><summary>Подсказка</summary>

`pattern={{major}}`.

</details>

<details><summary>Решение</summary>

```yaml
tags: |
  type=semver,pattern={{major}}
```

```text
ghcr.io/octo/demo:1.2.3
ghcr.io/octo/demo:1.2
ghcr.io/octo/demo:1
ghcr.io/octo/demo:sha-1a2b3c4
ghcr.io/octo/demo:latest
```

</details>

## 2. Не публиковать из форка

**Задача:** напишите job, который публикует только при push в свой репозиторий.

**Ожидаемый результат:** actionlint без замечаний.

<details><summary>Подсказка</summary>

`github.repository` и `github.event_name`.

</details>

<details><summary>Решение</summary>

`.github/workflows/image.yml`:

```yaml
on: [push, pull_request]
jobs:
  publish:
    if: github.event_name == 'push' && github.repository == 'octo/demo'
    runs-on: ubuntu-latest
    permissions:
      packages: write
    steps:
      - run: echo "publish"
```

</details>

## 3. Дайджест в следующий job

**Задача:** передайте дайджест из `build-push-action` в job развёртывания.

**Ожидаемый результат:** actionlint без замечаний.

<details><summary>Подсказка</summary>

`outputs.digest`.

</details>

<details><summary>Решение</summary>

`.github/workflows/image.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    outputs:
      digest: ${{ steps.build.outputs.digest }}
    steps:
      - uses: actions/checkout@v7
      - uses: docker/build-push-action@v7
        id: build
        with:
          context: .
          tags: ghcr.io/octo/demo:main
  deploy:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploy ghcr.io/octo/demo@$DIGEST"
        env:
          DIGEST: ${{ needs.build.outputs.digest }}
```

</details>
