---
title: "Exercises: Docker image to GHCR"
lang: en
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

# Exercises: Docker image to GHCR

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A major-only tag

**Task:** add a rule producing tag `1` for `v1.2.3`.

**Expected result:** a tag list containing `1`.

<details><summary>Hint</summary>

`pattern={{major}}`.

</details>

<details><summary>Solution</summary>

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

## 2. No publishing from forks

**Task:** write a job that publishes only on pushes to your own repository.

**Expected result:** no actionlint findings.

<details><summary>Hint</summary>

`github.repository` and `github.event_name`.

</details>

<details><summary>Solution</summary>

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

## 3. Pass the digest on

**Task:** pass the digest from `build-push-action` to a deploy job.

**Expected result:** no actionlint findings.

<details><summary>Hint</summary>

`outputs.digest`.

</details>

<details><summary>Solution</summary>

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
