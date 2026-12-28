---
title: "Registries and CI"
lang: en
track: docker
kind: module
doc: overview
slug: 11-registries-and-ci
part: 2
levels: [1, 2, 3, 4]
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-28
---

# Registries and CI

🌐 [Русский](overview.ru.md) · **English**

> In CI an image is built automatically, labeled with clear tags and pushed to a registry from which the deployment environment pulls it.

## In short

A continuous integration (CI) pipeline builds an image on every commit, labels it with **tags** (version, commit hash), pushes it to a **registry** and uses a **build cache** from the registry or CI so as not to rebuild everything. Tags are movable pointers, a digest is an immutable identifier: deploy by digest or an immutable tag.

## Key ideas

- **A tag strategy:** `1.0.0`, `1`, `latest` and the commit hash; one image, several tags.
- **A digest:** `1.0.0` and `latest` have the same digest if they point to one image.
- **Build cache in a registry:** `--cache-to/--cache-from type=registry`.
- **CI:** log in to the registry, build, push; secrets from the CI store.
- **Immutability:** do not overwrite release tags.
- **Permissions:** the minimum needed for publishing.

## Minimal example

```console
$ docker build -t localhost:15000/learn/app:1.0.0 -t localhost:15000/learn/app:1 -t localhost:15000/learn/app:latest .
$ docker push --all-tags localhost:15000/learn/app
$ curl -s http://localhost:15000/v2/learn/app/tags/list
{"name":"learn/app","tags":["latest","1.0.0","1"]}
$ curl -sI -H "Accept: application/vnd.oci.image.index.v1+json, …" http://localhost:15000/v2/learn/app/manifests/1.0.0   # Docker-Content-Digest
sha256:50b37e2178bb...
1.0.0 and latest: same digest
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to use |
|---|---|
| A team builds images automatically | CI + a registry |
| Fast rebuilds in CI | build cache in a registry/CI |
| An air-gapped network | a local registry |
| One machine | a local image is enough |

- ❌ Do not deploy by `latest`: it changes over time.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | tags, pushing several tags, digest, registry API |
| [2. Advanced theory](advanced.en.md) | build cache in a registry, a CI pipeline, permissions and cleanup |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 11-registries-and-ci level 5` |
| 6. Tests | not created yet — `/learn docker 11-registries-and-ci level 6` |

## Related materials

- Before: [02 · Images and registries](../02-images-and-registries/overview.en.md), [07 · Multi-stage builds and BuildKit](../07-multi-stage-and-buildkit/overview.en.md)
- Next: [12 · Internals](../12-internals/overview.en.md)
- In Kubernetes: [GitOps](../../../kubernetes/modules/20-gitops/overview.en.md)
- Next: [15](../15-multi-platform-and-supply-chain/overview.en.md)
- CI/CD in full: [CI/CD track](../../../cicd/overview.en.md)
- Workflow syntax: [CI/CD: GitHub Actions basics](../../../cicd/modules/03-github-actions-basics/overview.en.md)
- Cache and artifacts in CI: [CI/CD · 04 Build and test in CI](../../../cicd/modules/04-build-and-test/overview.en.md)
