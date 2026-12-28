---
title: "Multi-platform: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-28
---

# Multi-platform: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md) and [registries and CI](../11-registries-and-ci/advanced.en.md). Output is from real runs against a local registry `localhost:15000` (a `registry:2` container).

## Build and publish

```console
$ docker buildx build --platform linux/amd64,linux/arm64 -t localhost:15000/learn/mp:1 --push .
pushed
$ docker buildx imagetools inspect localhost:15000/learn/mp:1 | grep Platform
  Platform:    linux/amd64
  Platform:    linux/arm64
  Platform:    unknown/unknown
  Platform:    unknown/unknown
$ docker run --rm --platform linux/arm64 localhost:15000/learn/mp:1
aarch64
$ docker run --rm --platform linux/amd64 localhost:15000/learn/mp:1
x86_64
```

- One command built images for two platforms and pushed the index to the registry.
- `imagetools inspect` shows the platforms: `linux/amd64`, `linux/arm64` and two `unknown/unknown` entries — these are attestations (one per platform) that buildx adds by default (provenance in `min` mode).
- `docker run --platform …` pulled the right variant: `aarch64` and `x86_64`.

## SBOM and provenance

```console
$ docker buildx build --sbom=true --provenance=mode=max -t localhost:15000/learn/att:1 --push .
pushed
$ docker buildx imagetools inspect localhost:15000/learn/att:1 | grep -E 'Platform|Attestation|vnd.docker'
MediaType: application/vnd.oci.image.index.v1+json
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    linux/amd64
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    unknown/unknown
    vnd.docker.reference.type:   attestation-manifest
```

- `--sbom=true` adds an SBOM, `--provenance=mode=max` — detailed provenance.
- Attestations sit in the index as manifests with `vnd.docker.reference.type: attestation-manifest`.
- The `grep` output is trimmed to the platform and type; the full output is longer.

## Best practices

- Build multi-platform images in CI on native nodes when possible.
- Publish SBOM and provenance; sign images.
- Check the index after publishing (`imagetools inspect`).
- Pin base images by digest.

## Common mistakes

- ❌ `--load` for several platforms in the classic store → ✅ `--push` or the containerd image store.
- ❌ Expecting `unknown/unknown` to be an error → ✅ these are attestations.
- ❌ Not pinning base image versions → ✅ digest.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Multi-platform builds — Docker Docs](https://docs.docker.com/build/building/multi-platform/)
- [SBOM attestations — Docker Docs](https://docs.docker.com/build/metadata/attestations/sbom/)
- [Provenance attestations — Docker Docs](https://docs.docker.com/build/metadata/attestations/slsa-provenance/)
- [docker buildx imagetools inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/buildx/imagetools/inspect/)
