---
title: "Quiz: Registries and CI"
lang: en
track: docker
kind: module
doc: quiz
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-03
---

# Quiz: Registries and CI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why can `1.0.0` and `latest` share a digest?

- A) The registry copies the image
- B) Both tags point to one manifest
- C) It is an error
- D) The digest is random

<details><summary>Answer</summary>

**B.** In our run the digests matched.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to push all tags at once?

- A) `docker pushall`
- B) Impossible
- C) `docker push --all-tags`
- D) `docker push *`

<details><summary>Answer</summary>

**C.** The repository is given without a tag.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to get a registry's tag list over HTTP?

- A) `GET /tags`
- B) `POST /v2/list`
- C) `docker tags`
- D) `GET /v2/<name>/tags/list`

<details><summary>Answer</summary>

**D.** The OCI distribution API.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 By which tag should production not be deployed?

- A) `latest`
- B) `1.0.0`
- C) A commit hash
- D) A digest

<details><summary>Answer</summary>

**A.** `latest` changes over time.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 May a release tag be overwritten?

- A) Only in CI
- B) It should not be: reproducibility breaks
- C) It must be at each release
- D) The registry forbids it

<details><summary>Answer</summary>

**B.** A new release gets a new tag.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is `--cache-to type=registry` for?

- A) Clean the registry
- B) Enable HTTPS
- C) Save the build cache in a registry for other machines
- D) Push the image

<details><summary>Answer</summary>

**C.** The catalog got a `learn/cache` repository.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which credentials are best in CI?

- A) A personal password
- B) A password in the Dockerfile
- C) No authentication
- D) A minimal-rights token from CI secrets

<details><summary>Answer</summary>

**D.** A token is limited in rights and time.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Must an image be rebuilt for each environment?

- A) No, configuration changes at run time
- B) Yes, always
- C) Only for prod
- D) Only for dev

<details><summary>Answer</summary>

**A.** One image from build to production.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `type=gha` do?

- A) Enables SSH
- B) Uses the GitHub Actions cache
- C) Signs the image
- D) Scans the image

<details><summary>Answer</summary>

**B.** It is one of the buildx cache backends.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why a retention policy in a registry?

- A) To speed up the build
- B) To change tags
- C) Otherwise the registry grows forever
- D) For encryption

<details><summary>Answer</summary>

**C.** Old tags are deleted by age.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What does push send first?

- A) The manifest, then layers
- B) Only tags
- C) Only the digest
- D) The missing blobs, then the manifest

<details><summary>Answer</summary>

**D.** Existing layers are skipped.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 How does the `inline` cache differ from `registry`?

- A) Stored inside the image and enlarges it
- B) It is always faster
- C) It is not stored
- D) No difference

<details><summary>Answer</summary>

**A.** `registry` stores the cache separately.
→ [Expert theory](expert.en.md)

</details>
