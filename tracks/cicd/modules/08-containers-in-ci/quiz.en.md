---
title: "Quiz: Containers in CI"
lang: en
track: cicd
kind: module
doc: quiz
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Quiz: Containers in CI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `build-push-action` without `push` and `load`. What happens to the image?

- A) The build fails
- B) It is only built and goes nowhere
- C) It is sent to Docker Hub
- D) It is loaded into the local Docker

<details><summary>Answer</summary>

**B.** Both inputs default to `false`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which `GITHUB_TOKEN` permission is needed to publish to GHCR?

- A) `deployments: write`
- B) `id-token: write`
- C) `packages: write`
- D) `contents: write`

<details><summary>Answer</summary>

**C.** `contents: read` is for checkout.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which tags does metadata-action give for the tag `v1.2.3` with the semver patterns `version` and `major.minor`?

- A) `v1.2.3`, `v1`
- B) Only `1.2.3`
- C) `1`, `1.2`, `1.2.3`
- D) `1.2.3`, `1.2`, `latest`

<details><summary>Answer</summary>

**D.** There is no `major`-only pattern; `latest` is automatic for semver.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A job runs in `container:`. How to reach the `postgres` service?

- A) By the name `postgres`
- B) `localhost:5432`
- C) By the runner's IP
- D) Through `ports` and `127.0.0.1`

<details><summary>Answer</summary>

**A.** The service label is a network alias.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How to keep tests from starting before the database is ready?

- A) `timeout-minutes`
- B) A health check in the service `options`
- C) `sleep 30` in the first step
- D) `needs: postgres`

<details><summary>Answer</summary>

**B.** The runner waits for the healthy status.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How does `mode=max` differ from `mode=min`?

- A) It compresses more
- B) Nothing
- C) It caches all layers, including intermediate stages
- D) It keeps the cache longer

<details><summary>Answer</summary>

**C.** `min` — only the final image's layers (the default).
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A step before the build generated a file, but it is not in the image. Why?

- A) The file is in `.gitignore`
- B) There is no `load: true`
- C) The `type=gha` cache
- D) The default Git context ignores working folder changes

<details><summary>Answer</summary>

**D.** `context: .` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Can `load: true` be used for an image for `linux/amd64,linux/arm64`?

- A) No, a multi-platform image is published to a registry
- B) Yes, always
- C) Yes, only with QEMU
- D) Yes, only on an arm runner

<details><summary>Answer</summary>

**A.** The classic Docker store keeps one platform.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why can a cache export fail with `failed to reserve cache` on a PR from a fork?

- A) A wrong `scope`
- B) Untrusted triggers have a read-only cache
- C) The cache is full
- D) There is no `packages: write`

<details><summary>Answer</summary>

**B.** `ignore-error=true` makes the export optional.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Two images with `cache-to: type=gha` without `scope` in one repository. What happens?

- A) The build fails
- B) The second cache is not saved
- C) They overwrite each other's cache
- D) The cache is split automatically

<details><summary>Answer</summary>

**C.** The default `scope` is `buildkit`.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A push to `ghcr.io/Acme/Shop` fails. Why?

- A) There is no `latest`
- B) GHCR does not support organizations
- C) Docker Hub is needed
- D) The image name must be lower case

<details><summary>Answer</summary>

**D.** metadata-action lowercases the name.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why do service containers not work on `windows-latest`?

- A) They are supported only on Linux runners
- B) `ports` is needed
- C) A health check is needed
- D) They work, but slowly

<details><summary>Answer</summary>

**A.** The same applies to job containers and Docker actions.
→ [Expert theory](expert.en.md)

</details>
