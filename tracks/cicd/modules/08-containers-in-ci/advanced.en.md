---
title: "Containers in CI: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Containers in CI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## The type=gha build cache

```yaml
cache-from: type=gha
cache-to: type=gha,mode=max
```

| Parameter | Default | Meaning |
|---|---|---|
| `mode` | `min` | `min` — only the final image's layers; `max` — all layers, including intermediate stages |
| `scope` | `buildkit` | the cache entry key; different images get different values |
| `ignore-error` | `false` | do not fail the build if exporting the cache fails |
| `timeout` | `10m` | the timeout for cache operations |

- The cache lives in the same storage as `actions/cache`: the same branch access and eviction rules ([04 · Build and test in CI](../04-build-and-test/expert.en.md#reference)).
- It works only through cache API v2; it needs Buildx ≥ 0.21 and BuildKit ≥ 0.20 — current action versions provide that.
- On untrusted triggers the cache is read-only: the export fails with `failed to reserve cache`; `ignore-error=true` makes it optional.
- With the `docker` driver the `gha` cache works only if the containerd image store is enabled in Docker.
- An alternative is a registry cache (`type=registry,ref=…:buildcache`), see [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/advanced.en.md#build-cache-in-a-registry).

## Git context and a path

| | Git context (default) | A path (`context: .`) |
|---|---|---|
| Where the code comes from | BuildKit fetches the repository by the commit reference itself | the working folder after `actions/checkout` |
| Checkout needed | no | yes |
| File changes in previous steps | **ignored** | taken into account |
| `.dockerignore` | applied | applied |

If code is generated, a version is stamped or a frontend is built before the build — a `context: .` path is needed, otherwise the image gets the commit contents without those changes.

## Multiple platforms

```yaml
- uses: docker/setup-qemu-action@v4
- uses: docker/setup-buildx-action@v4
- uses: docker/build-push-action@v7
  with:
    context: .
    platforms: linux/amd64,linux/arm64
    push: true
    tags: ghcr.io/acme/shop:1.2.3
    cache-from: type=gha,scope=shop
    cache-to: type=gha,scope=shop,mode=max
```

- QEMU emulates arm64 on x64: simple, but slow for compilation.
- Faster — native runners (`ubuntu-24.04-arm`) in a matrix and merging the images into one manifest (`docker buildx imagetools create`).
- A multi-platform image cannot be loaded with `load: true` into the classic Docker store: it is published to a registry.

## A job container

`jobs.<id>.container` runs all of the job's steps inside an image:

- a reproducible environment with the needed tools (`psql` in the example from the [basics](basics.en.md#service-containers-for-tests));
- services are reachable by label names on a shared Docker network;
- JavaScript actions need Node.js in the image or are run through the runner; in minimal images (Alpine) some actions may not work;
- `credentials` — a login to a private registry for the job and service images.

## Compose instead of services

If the tests need a set of several services with their own `compose.yaml`, it is easier to start it in a step:

```yaml
- run: docker compose up -d --wait
- run: pytest -q tests/integration
- if: always()
  run: docker compose down -v
```

`--wait` waits for health checks, `down -v` under `always()` removes containers and volumes even on failure.

## Related materials

- Next: [expert theory](expert.en.md)
- Multi-stage builds: [Docker: multi-stage builds and BuildKit](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- Compose: [Docker: Compose in practice](../../../docker/modules/09-compose-in-practice/overview.en.md)

## Sources

- [Docker Docs: GitHub Actions cache backend](https://docs.docker.com/build/cache/backends/gha/)
- [Docker Docs: Cache storage backends — cache mode](https://docs.docker.com/build/cache/backends/)
- [Docker Docs: Cache management with GitHub Actions](https://docs.docker.com/build/ci/github-actions/cache/)
- [docker/build-push-action: Git context](https://github.com/docker/build-push-action#git-context)
