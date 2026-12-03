---
title: "Registries and CI: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-03
---

# Registries and CI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6, Buildx, Distribution registry 2.

## Reference

| Command / flag | Purpose |
|---|---|
| `docker login/logout` | log in to a registry |
| `docker push [--all-tags]` | push |
| `docker pull [--platform]` | pull |
| `docker buildx build --push` | build and push |
| `--cache-from`, `--cache-to` | external cache (`registry`, `gha`, `local`, `inline`) |
| `docker buildx imagetools inspect` | manifests and platforms in a registry |
| `--tag`/`-t` | several tags in one build |

| Registry HTTP API | Purpose |
|---|---|
| `GET /v2/` | availability check |
| `GET /v2/_catalog` | list of repositories |
| `GET /v2/<name>/tags/list` | list of tags |
| `GET/HEAD /v2/<name>/manifests/<reference>` | a manifest (tag or digest); the `Docker-Content-Digest` header |

## Internals

- **A registry** is a store of blobs (layers, configurations) and manifests addressed by digest; tags are names pointing to a manifest.
- **Push:** the client uploads the missing blobs, then the manifest; layers already present are skipped.
- **Cache in a registry:** the build cache is stored as a separate image/artifact with cache metadata; so it needs its own repository or tag.
- **Authentication:** registries issue tokens on `docker login`; a local `registry:2` without authentication allows HTTP on `localhost`.

## Gotchas

### 1. The `Accept` header for a manifest

A registry returns different manifest formats depending on `Accept`; without it the digest may differ from the expected one.

### 2. `inline` cache

Stores the cache inside the image itself and increases its size, unlike `type=registry`.

### 3. `latest` in CI

An automatic `latest` is overwritten by every push: you cannot rely on it for rollback.

### 4. Parallel builds

Two jobs writing to the same cache tag can overwrite each other.

### 5. Registry limits

Public registries limit the number of pulls; in CI use login and mirrors.

## Trade-offs and alternatives

- **Your own registry or a cloud one:** control against simplicity and features.
- **Cache in a registry or in CI:** portability against access speed.
- **Version tags or digests in deployment manifests:** readability against strict immutability.

## Interview questions

<details><summary>1. Why several tags for one image?</summary>

Different consumers: an exact version for reproducibility, a major one for auto-updates, `latest` for convenience, the commit hash for tracing.

→ [Basics](basics.en.md#several-tags-for-one-image)

</details>

<details><summary>2. Why do `1.0.0` and `latest` have the same digest?</summary>

Tags are pointers to the same manifest; it is one image.

→ [Basics](basics.en.md#several-tags-for-one-image)

</details>

<details><summary>3. How to push all tags?</summary>

`docker push --all-tags <repository>`.

→ [Basics](basics.en.md#several-tags-for-one-image)

</details>

<details><summary>4. Why must a release tag not be overwritten?</summary>

Deployments pinned to the tag silently get another image; reproducibility and rollback are broken.

→ [Basics](basics.en.md#tagging-rules)

</details>

<details><summary>5. How to learn a repository's tags without Docker?</summary>

`GET /v2/<name>/tags/list` through the registry HTTP API.

→ [Basics](basics.en.md#several-tags-for-one-image)

</details>

<details><summary>6. Why a build cache in a registry?</summary>

A CI machine is clean with no local cache: an external cache speeds up the build.

→ [Advanced](advanced.en.md#build-cache-in-a-registry)

</details>

<details><summary>7. Which cache backends does buildx have?</summary>

`registry`, `gha`, `local`, `inline` and others.

→ [Advanced](advanced.en.md#build-cache-in-a-registry)

</details>

<details><summary>8. Why use `GITHUB_TOKEN` in CI rather than a personal password?</summary>

The token is limited in rights and lifetime and does not expose personal data.

→ [Advanced](advanced.en.md#permissions-and-cleanup)

</details>

<details><summary>9. Does an image need rebuilding for each environment?</summary>

No: one image and different configuration at run time.

→ [Advanced](advanced.en.md#best-practices)

</details>

<details><summary>10. How to keep a registry from growing forever?</summary>

Retention policies: delete old and unused tags.

→ [Advanced](advanced.en.md#permissions-and-cleanup)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [GitOps](../../../kubernetes/modules/20-gitops/overview.en.md)

## Sources

- [OCI Distribution Specification](https://github.com/opencontainers/distribution-spec/blob/main/spec.md)
- [docker buildx build — Docker Docs](https://docs.docker.com/reference/cli/docker/buildx/build/)
- [Docker Build cache backends](https://docs.docker.com/build/cache/backends/)
