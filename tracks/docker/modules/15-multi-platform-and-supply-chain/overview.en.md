---
title: "Multi-platform and supply chain"
lang: en
track: docker
kind: module
doc: overview
slug: 15-multi-platform-and-supply-chain
part: 3
levels: [1, 2, 3, 4]
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-28
---

# Multi-platform and supply chain

🌐 [Русский](overview.ru.md) · **English**

> One image tag can hold builds for several architectures, and next to them provenance statements and a bill of materials (SBOM).

## In short

A **multi-platform image** is an index (manifest list) that refers to separate images for `linux/amd64`, `linux/arm64` and other platforms; the client gets the suitable one. It is built with `docker buildx build --platform …` (QEMU emulation or native nodes). **Attestations** (SBOM and provenance) are extra manifests in the same index: they describe the image contents and how it was built.

## Key ideas

- **A platform** = OS/architecture: `linux/amd64`, `linux/arm64`.
- **The manifest index** picks the image for the client's platform.
- **Emulation** lets you run and build a foreign architecture, but slowly.
- **A multi-platform image cannot be loaded into the classic local store** — it is usually pushed to a registry (`--push`); with the containerd image store local storage is possible.
- **SBOM** is a list of components; **provenance** says how, where and from what the image was built.
- **Attestations are stored as manifests** with the platform `unknown/unknown`.

## Minimal example

```console
$ docker run --rm --platform linux/arm64 alpine:3.20 uname -m   # emulated (QEMU)
aarch64
$ docker run --rm --platform linux/amd64 alpine:3.20 uname -m
x86_64
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | Solution |
|---|---|
| Developing on Apple Silicon, production on amd64 | a multi-platform build |
| An image content audit is needed | SBOM |
| Supply chain requirements | provenance, signing |
| An image for a single machine only | one platform |

- ❌ Do not use emulation for heavy CI builds if native nodes are available.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | platforms, `--platform`, emulation |
| [2. Advanced theory](advanced.en.md) | build and publish, the index, attestations |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 15-multi-platform-and-supply-chain level 5` |
| 6. Tests | not created yet — `/learn docker 15-multi-platform-and-supply-chain level 6` |

## Related materials

- Before: [02 · Images and registries](../02-images-and-registries/overview.en.md), [07 · Multi-stage and BuildKit](../07-multi-stage-and-buildkit/overview.en.md), [11 · Registries and CI](../11-registries-and-ci/overview.en.md), [13 · Security](../13-security-deep-dive/overview.en.md)
- Alongside: [14 · Troubleshooting](../14-troubleshooting/overview.en.md)
- CI/CD: [15 · Supply chain](../../../cicd/modules/15-supply-chain/overview.en.md) — attestations, cosign signing, SLSA
- Application security: [Dependencies and supply chain](../../../application-security/modules/10-supply-chain/overview.en.md)
