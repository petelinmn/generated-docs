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
updated: 2026-12-07
---

# Quiz: dive

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A file is removed by a later `RUN`. The image size:

- A) Becomes zero
- B) Does not shrink
- C) Shrinks by the file size
- D) Doubles

<details><summary>Answer</summary>

**B.** The lower layer stays.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to keep build tools out of the image?

- A) `.gitignore`
- B) A `slim` tag on your image
- C) Multi-stage
- D) `RUN rm -rf /`

<details><summary>Answer</summary>

**C.** Only the result is copied.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A built-in way to see layer sizes:

- A) `docker ps`
- B) `docker logs`
- C) `docker top`
- D) `docker history`

<details><summary>Answer</summary>

**D.** It shows no files.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `highestWastedBytes: 20MB` means:

- A) Fail when waste exceeds it
- B) Maximum image size
- C) Minimum waste
- D) Cache layer size

<details><summary>Answer</summary>

**A.** It is a waste limit.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `chmod` of a large file as a separate instruction:

- A) Deletes the file
- B) Duplicates the file in a new layer
- C) Takes no space
- D) Edits the old layer

<details><summary>Answer</summary>

**B.** Use `COPY --chmod`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which source reads `docker save` output?

- A) `containerd`
- B) `podman`
- C) `docker-archive`
- D) `registry`

<details><summary>Answer</summary>

**C.** It is an archive.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 99% efficiency, a 1 GB image:

- A) Impossible
- B) A dive bug
- C) The image is optimal
- D) Possible: the base may be heavy

<details><summary>Answer</summary>

**D.** The score is about duplication, not size.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 A secret was copied and deleted. What now?

- A) Revoke it and rebuild without it
- B) Nothing, it is deleted
- C) Retag
- D) Restart the container

<details><summary>Answer</summary>

**A.** It stays in a layer.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What is described as experimental?

- A) Reading the image
- B) The efficiency estimate
- C) Layer browsing
- D) The exit key

<details><summary>Answer</summary>

**B.** It is a heuristic.
→ [Expert theory](expert.en.md)

</details>
