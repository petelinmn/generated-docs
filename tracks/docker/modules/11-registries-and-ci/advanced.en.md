---
title: "Registries and CI: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-28
---

# Registries and CI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md).

## Build cache in a registry

```console
$ docker buildx build --cache-to type=registry,ref=localhost:15000/learn/cache:buildcache \
    --cache-from type=registry,ref=localhost:15000/learn/cache:buildcache \
    -t localhost:15000/learn/app:2.0.0 --push .
$ curl -s http://localhost:15000/v2/_catalog
{"repositories":["learn/app","learn/cache"]}
```

During the build `docker buildx` wrote the cache into a separate registry repository (`learn/cache`, tag `buildcache`) and could read it on the next build on another machine (in CI a clean machine with no local cache). The main image was pushed with `--push`. The same technique works with other backends: `type=gha` (GitHub Actions cache), `type=local`.

## A CI pipeline example

```yaml
name: build
on:
  push:
    branches: [main]
    tags: ["v*"]
jobs:
  image:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    steps:
      - uses: actions/checkout@v7
      - uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/setup-buildx-action@v4
      - uses: docker/build-push-action@v7
        with:
          context: .
          push: true
          tags: ghcr.io/${{ github.repository }}:${{ github.sha }}
          cache-from: type=gha
          cache-to: type=gha,mode=max
```

The action versions were checked against their release pages, and the workflow was checked with actionlint 1.7.12. More on building images in CI — [CI/CD · 08 Containers in CI](../../../cicd/modules/08-containers-in-ci/overview.en.md).

Steps: get the code, log in to the registry (`GITHUB_TOKEN` instead of a personal password), set up Buildx, build and push the image with the commit-hash tag and a `gha` cache.

## Permissions and cleanup

- In CI use tokens with minimal rights (write only to the needed repository).
- Do not print tokens in logs; pass them through `secrets`.
- In registries enable retention policies (deleting old tags), otherwise they grow forever.

## Best practices

- Tag = version + commit hash; deploy by an immutable one.
- The build cache is stored separately from release images.
- Image scanning in the pipeline before publishing.
- One image from build to production: do not rebuild for every environment.

## Common mistakes

- ❌ Rebuilding the image for every environment → ✅ one image, different configuration ([module 10](../10-runtime-configuration/overview.en.md)).
- ❌ A personal password in CI → ✅ a token with limited rights.
- ❌ No cleanup policy → ✅ a retention period and removal of unused tags.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Cache storage backends — Docker Docs](https://docs.docker.com/build/cache/backends/)
- [Registry cache — Docker Docs](https://docs.docker.com/build/cache/backends/registry/)
- [Docker Build GitHub Actions — Docker Docs](https://docs.docker.com/build/ci/github-actions/)
