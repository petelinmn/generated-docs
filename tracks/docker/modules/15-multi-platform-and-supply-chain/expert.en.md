---
title: "Multi-platform: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-03
---

# Multi-platform: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6, buildx.

## Reference

| What | How |
|---|---|
| Build platforms | `--platform linux/amd64,linux/arm64` |
| Publishing | `--push` |
| Loading into the local store | `--load` (one platform; wider with the containerd image store) |
| SBOM | `--sbom=true` |
| Provenance | `--provenance=mode=min\|max` |
| Index inspection | `docker buildx imagetools inspect` |
| Running for a platform | `docker run --platform …` |
| Builder driver | `docker buildx create --driver docker-container` |
| Dockerfile automatic ARGs | `BUILDPLATFORM`, `TARGETPLATFORM`, `TARGETARCH`, `TARGETOS` |

## Internals

- **An index (OCI image index)** is a list of manifests with a `platform` field.
- **Attestations** are manifests with `vnd.docker.reference.type: attestation-manifest` that refer to an image manifest; platform `unknown/unknown`.
- **Emulation** — `binfmt_misc` and QEMU translate foreign-architecture instructions.
- **Cross-compilation** — building on `$BUILDPLATFORM` for `$TARGETPLATFORM` is faster than emulation.

## Gotchas

### 1. `--load` for several platforms

The classic store does not support indexes; use `--push` or the containerd image store.

### 2. Not all listed platforms are real

`imagetools inspect` also shows attestations as separate entries (`unknown/unknown`).

### 3. Emulation and performance

Building heavy languages under QEMU can be many times slower.

### 4. Base image drift

A base image tag can change; use a digest for reproducibility.

### 5. Signing and attestations are different things

An attestation describes the build; a signature confirms the author. They complement each other.

## Trade-offs and alternatives

- **Emulation or native nodes:** simplicity against speed.
- **Cross-compilation in a Dockerfile:** fast, but needs language support.
- **Provenance `min` or `max`:** metadata volume against completeness.

## Interview questions

<details><summary>1. What is a multi-platform image?</summary>

A tag that points to a manifest index with separate images for different platforms; the client gets the suitable one.

→ [Overview](overview.en.md)

</details>

<details><summary>2. How to build an image for amd64 and arm64?</summary>

`docker buildx build --platform linux/amd64,linux/arm64 --push …`.

→ [Advanced](advanced.en.md#build-and-publish)

</details>

<details><summary>3. What does `exec format error` mean?</summary>

The binary was built for an architecture other than the host's.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>4. How does running a foreign architecture work?</summary>

Through QEMU emulation; slower than native.

→ [Basics](basics.en.md#platforms-and-emulation)

</details>

<details><summary>5. What is `unknown/unknown` in `imagetools inspect`?</summary>

Attestations (provenance/SBOM) stored as manifests of the index.

→ [Advanced](advanced.en.md#build-and-publish)

</details>

<details><summary>6. How does SBOM differ from provenance?</summary>

SBOM is the image content; provenance is how, where and from what it was built.

→ [Advanced](advanced.en.md#sbom-and-provenance)

</details>

<details><summary>7. How to enable SBOM and provenance?</summary>

`--sbom=true` and `--provenance=mode=max` (or `min`) in `buildx build`.

→ [Advanced](advanced.en.md#sbom-and-provenance)

</details>

<details><summary>8. Why does `--load` not work for several platforms?</summary>

The classic local store does not keep an index; use `--push` or the containerd image store.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>9. How to check a published index?</summary>

`docker buildx imagetools inspect image`.

→ [Advanced](advanced.en.md#build-and-publish)

</details>

<details><summary>10. How to speed up a multi-platform build?</summary>

Native nodes per architecture instead of emulation, build cache.

→ [Expert](expert.en.md#trade-offs-and-alternatives)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Alongside: [13 · Security](../13-security-deep-dive/expert.en.md)

## Sources

- [Multi-platform builds — Docker Docs](https://docs.docker.com/build/building/multi-platform/)
- [Build attestations — Docker Docs](https://docs.docker.com/build/metadata/attestations/)
- [Dockerfile reference: automatic platform ARGs — Docker Docs](https://docs.docker.com/reference/dockerfile/#automatic-platform-args-in-the-global-scope)
