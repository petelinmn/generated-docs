---
title: "Quiz: dive"
lang: en
track: docker
kind: library
doc: quiz
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# Quiz: dive

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does dive show?

- A) CVE vulnerabilities
- B) Image layers and their files
- C) Container logs
- D) Network traffic

<details><summary>Answer</summary>

**B.** It analyses content.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A file is removed by a later `RUN`. The image size:

- A) Doubles
- B) Becomes zero
- C) Does not shrink
- D) Shrinks by the file size

<details><summary>Answer</summary>

**C.** The lower layer stays.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to keep build tools out of the image?

- A) `RUN rm -rf /`
- B) `.gitignore`
- C) A `slim` tag on your image
- D) Multi-stage

<details><summary>Answer</summary>

**D.** Only the result is copied.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A built-in way to see layer sizes:

- A) `docker history`
- B) `docker ps`
- C) `docker logs`
- D) `docker top`

<details><summary>Answer</summary>

**A.** It shows no files.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `highestWastedBytes: 20MB` means:

- A) Cache layer size
- B) Fail when waste exceeds it
- C) Maximum image size
- D) Minimum waste

<details><summary>Answer</summary>

**B.** It is a waste limit.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `chmod` of a large file as a separate instruction:

- A) Edits the old layer
- B) Deletes the file
- C) Duplicates the file in a new layer
- D) Takes no space

<details><summary>Answer</summary>

**C.** Use `COPY --chmod`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which source reads `docker save` output?

- A) `registry`
- B) `containerd`
- C) `podman`
- D) `docker-archive`

<details><summary>Answer</summary>

**D.** It is an archive.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 99% efficiency, a 1 GB image:

- A) Possible: the base may be heavy
- B) Impossible
- C) A dive bug
- D) The image is optimal

<details><summary>Answer</summary>

**A.** The score is about duplication, not size.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A secret was copied and deleted. What now?

- A) Restart the container
- B) Revoke it and rebuild without it
- C) Nothing, it is deleted
- D) Retag

<details><summary>Answer</summary>

**B.** It stays in a layer.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What is described as experimental?

- A) The exit key
- B) Reading the image
- C) The efficiency estimate
- D) Layer browsing

<details><summary>Answer</summary>

**C.** It is a heuristic.
→ [Expert theory](expert.en.md)

</details>
