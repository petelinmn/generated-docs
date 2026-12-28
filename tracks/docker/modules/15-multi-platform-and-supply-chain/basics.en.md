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
updated: 2026-12-28
---

# Multi-platform: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 02](../02-images-and-registries/basics.en.md). Output is from real runs (Docker Desktop, a `linux/amd64` host).

## What this module is about

The images from [module 02](../02-images-and-registries/basics.en.md) and [module 11](../11-registries-and-ci/basics.en.md) were built and run on one architecture. The shop developers work on laptops with an ARM processor while servers often use amd64: an image built on one architecture does not run on the other. By the end of the module the reader can:

- explain what a platform and a multi-platform image are;
- run an image of another architecture through emulation;
- build and publish one tag for several architectures;
- read an image index and tell platforms from service entries.

## The model: one tag is an index of variants

A **platform** is a pair "operating system/architecture", for example `linux/amd64` or `linux/arm64`. A compiled binary works only on its architecture. A **multi-platform image** is an **index**: a list where each platform has its own manifest. A client chooses the entry by its platform on `pull` or `run` so a user of one tag gets the right variant. **Emulation (QEMU)** allows running a foreign architecture but slowly. Besides platforms the builder adds **attestations** to the index: service entries about the provenance of an image (which source and which build produced it). They are needed to verify the supply chain.

An analogy: a tag is the name of a book, an index is a table of editions in different languages; a reader gets the edition in their language by one name.

```mermaid
flowchart TD
  T[tag shop-multi:1] --> I[(index)]
  I --> A[manifest linux/amd64]
  I --> B[manifest linux/arm64]
  I --> P[attestation: provenance for each]
  C1[amd64 server] -->|pull| A
  C2[ARM laptop] -->|pull| B
```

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

## A scenario: one tag for two architectures

At build time the image writes the architecture into the file `/built-on` and at start prints it together with the architecture of execution. The script `multi.sh` builds the image for `linux/amd64` and `linux/arm64`, publishes it to a local registry under one tag (`--push`), shows the platforms of the index and runs both variants. On an amd64 host the arm64 variant runs through emulation. The `Dockerfile`:

```dockerfile
FROM alpine:3.20
RUN uname -m > /built-on
CMD ["sh", "-c", "echo built on $(cat /built-on), running on $(uname -m)"]
```

`multi.sh`:

```bash
#!/usr/bin/env bash
# One tag, two architectures: build for amd64 and arm64, push, inspect the index, run each variant.
set -u
export MSYS_NO_PATHCONV=1
docker rm -f learn-reg >/dev/null 2>&1
docker run -d --name learn-reg -p 15000:5000 registry:2 >/dev/null
sleep 2
IMG=localhost:15000/learn/shop-multi:1
docker build -q --platform linux/amd64,linux/arm64 -t $IMG --push ctx >/dev/null 2>&1 && echo "build and push: ok" || echo "build and push: failed"
echo "platforms in the index:"
docker buildx imagetools inspect $IMG 2>&1 | grep -E '^\s*Platform:' | sort
echo "run amd64: $(docker run --rm --platform linux/amd64 $IMG)"
echo "run arm64: $(docker run --rm --platform linux/arm64 $IMG)"
docker rm -f learn-reg >/dev/null
docker rmi $IMG >/dev/null 2>&1
```

```text
build and push: ok
platforms in the index:
  Platform:    linux/amd64
  Platform:    linux/arm64
  Platform:    unknown/unknown
  Platform:    unknown/unknown
run amd64: built on x86_64, running on x86_64
run arm64: built on aarch64, running on aarch64
```

### Walkthrough

- One `docker build --platform linux/amd64,linux/arm64 --push` created one tag in the registry with two variants.
- The index contains `linux/amd64`, `linux/arm64` and two entries `unknown/unknown`: these are provenance attestations (`vnd.docker.reference.type: attestation-manifest`), one per platform; the builder adds them by default. They are not platforms. With the flag `--provenance=false` only two platforms would stay in the index (checked by running).
- `built on x86_64, running on x86_64` and `built on aarch64, running on aarch64`: `RUN` was executed on the target architecture so each variant corresponds fully to its platform.
- The arm64 variant on an amd64 host runs through emulation: the result is correct but the speed is lower and a heavy build is better run on native nodes.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a team on ARM and amd64, one image | a multi-platform build and one tag | separate tags per architecture |
| checking a foreign architecture | `--platform` with emulation | measuring performance under emulation |
| a big build for ARM | a native ARM node in CI | emulation: slow |
| checking the provenance of an image | attestations (provenance, SBOM), a signature | trusting a tag without checking |

Comparison with analogues: languages with a virtual machine (Java, .NET) have one artifact that works on all architectures while compiled ones (Go, Rust, C) do not, so they need image variants. Publishing in a pipeline is in [module 11](../11-registries-and-ci/basics.en.md) and the [CI/CD track](../../../cicd/overview.en.md).

## Try it yourself

1. Add `--provenance=false` to the build. Which entries stay in the index?
2. Run `docker run --rm --platform linux/arm64 alpine:3.20 uname -m` on an amd64 host. What is printed and why?
3. What happens when an arm64 image is run on an amd64 server without emulation?

<details>
<summary>Answers</summary>

1. Only `linux/amd64` and `linux/arm64`: attestations are not created (checked by running).
2. `aarch64`: Docker chooses the arm64 variant and runs it under QEMU emulation so the emulator reports the architecture of the target process.
3. The error `exec format error`: the kernel cannot execute a binary of another architecture.

</details>

## Common beginner mistakes

- ❌ Building an image on an ARM laptop and running it on an amd64 server (`exec format error`) → ✅ build for the target platform.
- ❌ Treating emulation as free → ✅ it is slower.
- ❌ Forgetting `--platform` when pulling a foreign-architecture image → ✅ state it explicitly.

## Summary

- A platform is a pair "OS/architecture"; a binary works only on its own.
- A multi-platform image is an index of manifests per platform; one tag suits everyone.
- `docker build --platform a,b --push` builds and publishes all variants.
- Emulation is convenient for checking but slow; heavy builds run on native nodes.
- Besides platforms the index has attestations about provenance: they serve to verify the supply chain.

**Next:** the Docker track is complete at the basics level; the next step is the [advanced level](advanced.en.md) of this module and orchestration in [Kubernetes](../../../kubernetes/overview.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Images and registries](../02-images-and-registries/basics.en.md)

## Sources

- [Multi-platform builds — Docker Docs](https://docs.docker.com/build/building/multi-platform/)
- [docker buildx build — Docker Docs](https://docs.docker.com/reference/cli/docker/buildx/build/)
