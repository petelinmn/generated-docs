---
title: "Practicum: multiple platforms and the supply chain"
lang: en
track: docker
kind: module
doc: practice
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-28
---

# Practicum: multiple platforms and the supply chain

🌐 [Русский](practice.ru.md) · **English**

Running and building an image for amd64 and arm64, one tag for two platforms, SBOM and provenance. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker Desktop or Docker Engine with the containerd image store and QEMU emulation is needed.

```bash
docker pull -q --platform linux/amd64 alpine:3.20
docker run -d --name learn-reg -p 15000:5000 registry:2
mkdir -p /tmp/docker15 && cd /tmp/docker15
docker buildx version | cut -c1-40
```

```text
docker.io/library/alpine:3.20
<id>
github.com/docker/buildx v0.30.1-desktop
```

## Part 1. A foreign architecture

```bash
docker run --rm --platform linux/arm64 alpine:3.20 uname -m     # emulated
docker run --rm --platform linux/amd64 alpine:3.20 uname -m
```

```text
aarch64
x86_64
```

## Part 2. Building for two platforms

```bash
printf 'FROM alpine:3.20\nRUN uname -m > built-on\nCMD ["sh", "-c", "echo built on $(cat built-on), running on $(uname -m)"]\n' > Dockerfile
R=localhost:15000/learn/multi-arch:1
docker build -q --platform linux/amd64,linux/arm64 -t $R .
docker push -q $R
docker buildx imagetools inspect $R | grep -E 'Platform'
docker run --rm --platform linux/arm64 $R
docker run --rm --platform linux/amd64 $R
```

```text
sha256:<id>
localhost:15000/learn/multi-arch:1
  Platform:    linux/amd64
  Platform:    linux/arm64
  Platform:    unknown/unknown
  Platform:    unknown/unknown
built on aarch64, running on aarch64
built on x86_64, running on x86_64
```

**Check:** one tag, and every platform gets its own image.

## Part 3. SBOM and provenance

```bash
docker build -q --sbom=true --provenance=mode=max -t localhost:15000/learn/attest:1 .
docker push -q localhost:15000/learn/attest:1
docker buildx imagetools inspect localhost:15000/learn/attest:1 --format '{{if .SBOM}}SBOM present{{else}}no SBOM{{end}}'
docker buildx imagetools inspect localhost:15000/learn/attest:1 --format '{{json .Provenance}}' | grep -oE '"buildType": *"[^"]+"' | head -1
```

```text
sha256:<id>
localhost:15000/learn/attest:1
SBOM present"buildType": "https://mobyproject.org/buildkit@v1"
```

## Cleaning up

```bash
docker rm -f learn-reg
docker rmi localhost:15000/learn/multi-arch:1 localhost:15000/learn/attest:1 > /dev/null && echo removed
cd ~ && rm -rf /tmp/docker15
```

```text
learn-reg
removed
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
