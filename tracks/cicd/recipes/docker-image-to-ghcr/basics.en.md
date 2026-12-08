---
title: "Docker image to GHCR: basics"
lang: en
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

# Docker image to GHCR: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The minimal working solution: sign in to `ghcr.io`, build and push the image.

## The application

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

## What a push does

```console
$ docker push localhost:15055/learn/hello:1.0.0
The push refers to repository [localhost:15055/learn/hello]
1.0.0: digest: sha256:2170ccc44aac2c83abf9adbabd989d45a6d6824185efda8de8479c2630c1f964 size: 856
$ docker inspect --format '{{index .RepoDigests 0}}' localhost:15055/learn/hello:1.0.0
localhost:15055/learn/hello@sha256:2170ccc44aac2c83abf9adbabd989d45a6d6824185efda8de8479c2630c1f964
```

The registry returns a digest, the hash of the manifest. Below `localhost:15055` plays the part of `ghcr.io`.

## The workflow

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

- `packages: write` lets `GITHUB_TOKEN` publish.
- The image name must be lowercase; `${GITHUB_REPOSITORY,,}` converts it in bash.
- The `$GITHUB_SHA` tag ties the image to a commit.

## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Containers in CI](../../modules/08-containers-in-ci/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- [Images and registries](../../../docker/modules/02-images-and-registries/overview.en.md)
- [Multi-stage builds and BuildKit](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)

## Sources

- [Publishing Docker images](https://docs.github.com/en/actions/tutorials/publish-packages/publish-docker-images)
- [Working with the Container registry](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-container-registry)
- [metadata-action](https://github.com/docker/metadata-action/blob/v6/README.md)
- [BuildKit cache backends](https://docs.docker.com/build/cache/backends/)
- [Build secrets](https://docs.docker.com/build/building/secrets/)
- [Artifact attestations](https://docs.github.com/en/actions/how-tos/secure-your-work/use-artifact-attestations/use-artifact-attestations)
