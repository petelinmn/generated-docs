---
title: "Quiz: Multi-platform and supply chain"
lang: en
track: docker
kind: module
doc: quiz
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-03
---

# Quiz: Multi-platform and supply chain

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What picks the image variant for a platform?

- A) The container name
- B) The manifest index
- C) The `.dockerignore` file
- D) The volume type

<details><summary>Answer</summary>

**B.** The client gets the suitable image.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What did `uname -m` show with `--platform linux/arm64` on an amd64 host?

- A) An error
- B) `i386`
- C) `aarch64`
- D) `x86_64`

<details><summary>Answer</summary>

**C.** The process ran under QEMU emulation.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `exec format error` mean?

- A) No disk space
- B) A port is taken
- C) A network error
- D) A binary for another architecture

<details><summary>Answer</summary>

**D.** The host and image platforms do not match.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Is emulation faster than a native run?

- A) No, slower
- B) Yes
- C) Same
- D) Depends on the image name

<details><summary>Answer</summary>

**A.** Translating instructions costs time.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How to build for two platforms at once?

- A) `docker commit`
- B) `docker buildx build --platform linux/amd64,linux/arm64 --push`
- C) `docker build --two`
- D) `docker run --platform`

<details><summary>Answer</summary>

**B.** The index is pushed to the registry.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What are `unknown/unknown` entries?

- A) Old tags
- B) Volumes
- C) Attestations (provenance/SBOM)
- D) Broken images

<details><summary>Answer</summary>

**C.** They are stored as index manifests.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does an SBOM describe?

- A) Build time
- B) Network ports
- C) User rights
- D) The image contents (components)

<details><summary>Answer</summary>

**D.** Provenance is how it was built.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which flag enables SBOM?

- A) `--sbom=true`
- B) `--bom`
- C) `--scan`
- D) `--audit`

<details><summary>Answer</summary>

**A.** Provenance — `--provenance=mode=max`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How to check a published index?

- A) `docker diff`
- B) `docker buildx imagetools inspect`
- C) `docker ps`
- D) `docker top`

<details><summary>Answer</summary>

**B.** The command shows platforms and attestations.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why does `--load` not suit several platforms in the classic store?

- A) Little space
- B) No network
- C) It does not keep indexes
- D) No permissions

<details><summary>Answer</summary>

**C.** `--push` or the containerd image store is needed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How to speed up a build for a foreign architecture?

- A) More layers
- B) Remove `FROM`
- C) Disable cache
- D) Native nodes or cross-compilation

<details><summary>Answer</summary>

**D.** QEMU emulation is slow.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Are an image signature and an attestation the same?

- A) No: an attestation describes the build, a signature confirms the author
- B) Yes
- C) Signatures do not exist
- D) Only in Compose

<details><summary>Answer</summary>

**A.** They complement each other.
→ [Expert theory](expert.en.md)

</details>
