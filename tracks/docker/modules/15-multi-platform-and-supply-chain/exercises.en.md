---
title: "Exercises: Multi-platform and supply chain"
lang: en
track: docker
kind: module
doc: exercises
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-03
---

# Exercises: Multi-platform and supply chain

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 A foreign architecture

**Task:** run `alpine:3.20` for `linux/arm64` and `linux/amd64` and print `uname -m`.

**Expected result:** `aarch64` and `x86_64`.

<details><summary>Hint</summary>

`--platform`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --platform linux/arm64 alpine:3.20 uname -m
docker run --rm --platform linux/amd64 alpine:3.20 uname -m
```

</details>

## 2. 🟡 Multi-platform publishing

**Task:** start a local registry, build an image for two platforms with `--push` and check the index.

**Expected result:** platforms `linux/amd64` and `linux/arm64`.

<details><summary>Hint</summary>

`registry:2` on port 15000; a `docker-container` builder with `--driver-opt network=host`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2
mkdir learn-mp && cd learn-mp
printf 'FROM alpine:3.20\nRUN uname -m > /arch\nCMD ["cat","/arch"]\n' > Dockerfile
docker buildx create --name learn-bx --driver docker-container --driver-opt network=host
docker buildx build --builder learn-bx --platform linux/amd64,linux/arm64 -t localhost:15000/learn/mp:1 --push .
docker buildx imagetools inspect localhost:15000/learn/mp:1 | grep Platform
docker buildx rm learn-bx
docker rm -f learn-reg
```

</details>

## 3. 🟡 Attestations

**Task:** add an SBOM and provenance to a build and find the attestations in the index.

**Expected result:** an entry `vnd.docker.reference.type: attestation-manifest`.

<details><summary>Hint</summary>

`--sbom=true --provenance=mode=max --push`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2
mkdir learn-att && cd learn-att
printf 'FROM alpine:3.20\nRUN echo hi\n' > Dockerfile
docker buildx create --name learn-bx --driver docker-container --driver-opt network=host
docker buildx build --builder learn-bx --sbom=true --provenance=mode=max -t localhost:15000/learn/att:1 --push .
docker buildx imagetools inspect localhost:15000/learn/att:1 | grep -E 'Platform|vnd.docker'
docker buildx rm learn-bx
docker rm -f learn-reg
```

</details>
