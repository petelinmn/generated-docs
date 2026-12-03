---
title: "Multi-platform: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-03
---

# Multi-platform: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 02](../02-images-and-registries/basics.en.md). Output is from real runs (Docker Desktop, a `linux/amd64` host).

## Platforms and emulation

```console
$ docker run --rm --platform linux/arm64 alpine:3.20 uname -m   # emulated (QEMU)
aarch64
$ docker run --rm --platform linux/amd64 alpine:3.20 uname -m
x86_64
```

- `--platform` selects a variant of the image from the index; if the host has another architecture, the process runs under emulation (QEMU), so `uname -m` shows `aarch64` on an amd64 host.
- Emulation is handy for checks but slower than a native run.

## Why it matters

- Developers on ARM (Apple Silicon) and amd64 servers use the same tag.
- One image for different cloud nodes.

## Common beginner mistakes

- ❌ Building an image on an ARM laptop and running it on an amd64 server (`exec format error`) → ✅ build for the target platform.
- ❌ Treating emulation as free → ✅ it is slower.
- ❌ Forgetting `--platform` when pulling a foreign-architecture image → ✅ state it explicitly.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Images and registries](../02-images-and-registries/basics.en.md)

## Sources

- [Multi-platform builds — Docker Docs](https://docs.docker.com/build/building/multi-platform/)
- [docker buildx build — Docker Docs](https://docs.docker.com/reference/cli/docker/buildx/build/)
