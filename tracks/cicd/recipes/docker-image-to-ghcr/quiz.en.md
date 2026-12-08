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
updated: 2026-12-08
---

# Quiz: Docker image to GHCR

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What signs a workflow in to GHCR?

- A) Nothing
- B) `GITHUB_TOKEN`
- C) The account password
- D) An SSH key

<details><summary>Answer</summary>

**B.** The token is issued per run.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which image name is valid?

- A) `ghcr.io/demo`
- B) `github.com/octo/demo`
- C) `ghcr.io/octo/demo`
- D) `ghcr.io/Octo/Demo`

<details><summary>Answer</summary>

**C.** Lowercase only.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The most reliable image reference is:

- A) The `latest` tag
- B) A version tag
- C) The bare name
- D) The digest

<details><summary>Answer</summary>

**D.** It is immutable.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `push: false` achieve in a pull request?

- A) Checks the build without publishing
- B) Disables the build
- C) Publishes privately
- D) Nothing

<details><summary>Answer</summary>

**A.** Unreviewed code stays out of the registry.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Which tags does `v1.3.0-rc.1` give?

- A) None
- B) The full version and `sha-…`
- C) `latest` and `1.3`
- D) Only `latest`

<details><summary>Answer</summary>

**B.** A pre-release is not stable.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why the `image.source` label?

- A) To sign the image
- B) To set the platform
- C) To link the package to the repository
- D) To speed up builds

<details><summary>Answer</summary>

**C.** GHCR reads the label.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does cache `mode=max` do?

- A) Compresses harder
- B) Builds all platforms
- C) Disables caching
- D) Stores layers of all stages

<details><summary>Answer</summary>

**D.** `min` stores only the final ones.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does attestation need?

- A) `id-token: write` and `attestations: write`
- B) `contents: write`
- C) A personal GPG key
- D) Nothing

<details><summary>Answer</summary>

**A.** Signing is based on OIDC.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `ARG TOKEN` with `--build-arg`:

- A) Only CI sees it
- B) The value shows in `docker history`
- C) The value is encrypted
- D) It is removed after the build

<details><summary>Answer</summary>

**B.** Image history keeps arguments.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `app.py` changed. What rebuilds?

- A) Only `FROM`
- B) Nothing
- C) `COPY` and everything after
- D) All layers

<details><summary>Answer</summary>

**C.** The cache is invalidated from the changed layer.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How to ship the tested image to production?

- A) Rebuild from the same commit
- B) Take `latest`
- C) Copy the Dockerfile
- D) Tag its digest

<details><summary>Answer</summary>

**D.** A rebuild may differ.
→ [Expert theory](expert.en.md)

</details>
