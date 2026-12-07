---
title: "Quiz: Docker image to GHCR"
lang: en
track: cicd
kind: recipe
doc: quiz
slug: docker-image-to-ghcr
part: 2
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Quiz: Docker image to GHCR

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which image name is valid?

- A) `github.com/octo/demo`
- B) `ghcr.io/octo/demo`
- C) `ghcr.io/Octo/Demo`
- D) `ghcr.io/demo`

<details><summary>Answer</summary>

**B.** Lowercase only.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The most reliable image reference is:

- A) A version tag
- B) The bare name
- C) The digest
- D) The `latest` tag

<details><summary>Answer</summary>

**C.** It is immutable.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `push: false` achieve in a pull request?

- A) Disables the build
- B) Publishes privately
- C) Nothing
- D) Checks the build without publishing

<details><summary>Answer</summary>

**D.** Unreviewed code stays out of the registry.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Which tags does `v1.3.0-rc.1` give?

- A) The full version and `sha-…`
- B) `latest` and `1.3`
- C) Only `latest`
- D) None

<details><summary>Answer</summary>

**A.** A pre-release is not stable.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Why the `image.source` label?

- A) To set the platform
- B) To link the package to the repository
- C) To speed up builds
- D) To sign the image

<details><summary>Answer</summary>

**B.** GHCR reads the label.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does cache `mode=max` do?

- A) Builds all platforms
- B) Disables caching
- C) Stores layers of all stages
- D) Compresses harder

<details><summary>Answer</summary>

**C.** `min` stores only the final ones.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does attestation need?

- A) `contents: write`
- B) A personal GPG key
- C) Nothing
- D) `id-token: write` and `attestations: write`

<details><summary>Answer</summary>

**D.** Signing is based on OIDC.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `ARG TOKEN` with `--build-arg`:

- A) The value shows in `docker history`
- B) The value is encrypted
- C) It is removed after the build
- D) Only CI sees it

<details><summary>Answer</summary>

**A.** Image history keeps arguments.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `app.py` changed. What rebuilds?

- A) Nothing
- B) `COPY` and everything after
- C) All layers
- D) Only `FROM`

<details><summary>Answer</summary>

**B.** The cache is invalidated from the changed layer.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to ship the tested image to production?

- A) Take `latest`
- B) Copy the Dockerfile
- C) Tag its digest
- D) Rebuild from the same commit

<details><summary>Answer</summary>

**C.** A rebuild may differ.
→ [Expert theory](expert.en.md)

</details>
