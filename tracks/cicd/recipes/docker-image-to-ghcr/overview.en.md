---
title: "Docker image to GHCR"
lang: en
track: cicd
kind: recipe
doc: overview
slug: docker-image-to-ghcr
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Docker image to GHCR

🌐 [Русский](overview.ru.md) · **English**

> A pipeline that builds the application image, tags it from git and publishes it to the GitHub Container Registry.

## In short

GHCR needs no third-party secrets: `GITHUB_TOKEN` with `packages: write` is enough. The production version adds tags and labels from `docker/metadata-action`, BuildKit caching and a provenance attestation. The Docker commands ran against a local registry instead of GHCR, the `metadata-action` code was run separately in a container, and the workflows passed actionlint; nothing was published to GitHub.

## Key ideas

- A tag is a mutable pointer, a digest is immutable.
- Tags are derived from the git event, not typed by hand.
- In a pull request the image is built but not pushed.
- Build secrets go through `--secret`, not `ARG`.
- Deploy the image you tested: by digest.

## Minimal example

```bash
echo "$TOKEN" | docker login ghcr.io -u USER --password-stdin
docker build -t ghcr.io/owner/app:1.0.0 .
docker push ghcr.io/owner/app:1.0.0
```

## When to use and when not

| Situation | Solution |
|---|---|
| Code and images on GitHub | GHCR and `GITHUB_TOKEN` |
| Deploying to a cloud provider | its registry with OIDC sign-in |
| A library only | a package, not an image |
| A cluster needs the image | then deploy to Kubernetes |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | sign-in, build and push on push |
| [2. Advanced theory](advanced.en.md) | tags from git, caching, labels, releasing by tag, digests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd docker-image-to-ghcr level 5` |
| 6. Tests | not created yet — `/learn cicd docker-image-to-ghcr level 6` |

## Related materials

- [08 · Containers in CI](../../modules/08-containers-in-ci/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- [Images and registries](../../../docker/modules/02-images-and-registries/overview.en.md)
- [Multi-stage builds and BuildKit](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)
- [Cloud: containers in Azure](../../../cloud/modules/09-containers/overview.en.md)
