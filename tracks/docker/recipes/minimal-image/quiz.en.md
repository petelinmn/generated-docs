---
title: "Quiz: A minimal image"
lang: en
track: docker
kind: recipe
doc: quiz
slug: minimal-image
part: 3
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2026-12-05
---

# Quiz: A minimal image

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does image size depend on most?

- A) On the number of containers
- B) On the base image
- C) On the image name
- D) On the port

<details><summary>Answer</summary>

**B.** And on the files in the layers.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which C standard library does alpine use?

- A) uclibc-ng
- B) None
- C) musl
- D) glibc

<details><summary>Answer</summary>

**C.** Because of this some binary packages are incompatible.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is `scratch`?

- A) A deleted image
- B) The build cache
- C) A volume type
- D) An empty base image

<details><summary>Answer</summary>

**D.** It holds only the copied files.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How do you copy a file from a previous build stage?

- A) `COPY --from=build`
- B) `ADD --stage`
- C) `RUN cp`
- D) `FROM build`

<details><summary>Answer</summary>

**A.** The rest of the stage does not reach the result.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why does a multi-stage build hardly shrink a Python image without compilation?

- A) Because of Flask
- B) All dependencies are needed and the base with the interpreter stays
- C) It is forbidden for Python
- D) It enlarges the image

<details><summary>Answer</summary>

**B.** The gain comes when a compiler is needed in the build stage.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why does `RUN rm bigfile` in a new layer not shrink the image?

- A) The image is cached
- B) `--force` is needed
- C) The file stays in the previous layer
- D) `rm` does not work

<details><summary>Answer</summary>

**C.** Delete in the same layer where it was created.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a binary need to run on `scratch`?

- A) Dynamic linking
- B) Python
- C) `bash`
- D) Static linking

<details><summary>Answer</summary>

**D.** The image has no libraries.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `docker exec c sh` do in a `scratch` container?

- A) An error: there is no shell
- B) Opens a shell
- C) Runs `ash`
- D) Hangs

<details><summary>Answer</summary>

**A.** Debugging is through a separate image.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What remains in the final image after `COPY --from`?

- A) The sources
- B) Only the selected files
- C) All layers of the build stage
- D) The compiler cache

<details><summary>Answer</summary>

**B.** The build stage layers are not in the result.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Is it true that a small image is safe?

- A) Yes, if `alpine`
- B) Only on `scratch`
- C) No: a smaller surface, but the image must be scanned
- D) Yes, always

<details><summary>Answer</summary>

**C.** Vulnerabilities can be in the application itself.
→ [Expert theory](expert.en.md)

</details>
