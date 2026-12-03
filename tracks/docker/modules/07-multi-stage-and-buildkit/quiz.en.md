---
title: "Quiz: Multi-stage builds and BuildKit"
lang: en
track: docker
kind: module
doc: quiz
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Quiz: Multi-stage builds and BuildKit

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the final image take in a multi-stage build?

- A) Sources and the compiler
- B) The layers of the last stage and the copied artifacts
- C) All stages entirely
- D) Only the first stage

<details><summary>Answer</summary>

**B.** Intermediate stages stay in the builder cache, not in the image.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to copy a file from the `build` stage?

- A) `RUN copy build`
- B) `ADD --stage build`
- C) `COPY --from=build /hello /hello`
- D) `COPY build:/hello /hello`

<details><summary>Answer</summary>

**C.** `--from` accepts a stage or image name.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Roughly how much smaller is the two-stage image in the example?

- A) By 5%
- B) Twice
- C) Not smaller
- D) Thousands of times: 62.6 MB against tens of KB

<details><summary>Answer</summary>

**D.** We got 62.6 MB and 0.0 MB.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is `FROM scratch`?

- A) An empty image with no files
- B) An Alpine image
- C) The default image
- D) An error

<details><summary>Answer</summary>

**A.** Suits static binaries.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `--target build` do?

- A) Publishes the image
- B) Stops the build at the `build` stage
- C) Builds only the final one
- D) Removes the stage

<details><summary>Answer</summary>

**B.** Useful for tests and debugging.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How does the safe way to pass a secret differ from `ARG`?

- A) It is encrypted in the image
- B) It is copied into `/etc`
- C) The secret is mounted for the step and does not enter layers or history
- D) No difference

<details><summary>Answer</summary>

**C.** `ARG` stays in the image metadata.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `--mount=type=cache` give?

- A) A cache inside the image
- B) A DNS cache
- C) A registry cache
- D) A directory kept between builds outside the layers

<details><summary>Answer</summary>

**D.** It does not enter the final image.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does BuildKit do with a stage the target stage does not depend on?

- A) Skips it
- B) Always builds it
- C) Fails
- D) Copies it into the image

<details><summary>Answer</summary>

**A.** The dependency graph determines what is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why does a dynamically linked binary not run in `scratch`?

- A) `EXPOSE` is needed
- B) The libraries it looks for are absent
- C) `scratch` forbids binaries
- D) `--init` is needed

<details><summary>Answer</summary>

**B.** A static build is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How to pass a secret to a build?

- A) `COPY secret .`
- B) `ENV TOKEN=…`
- C) `docker build --secret id=tok,src=file`
- D) `-e TOKEN=…`

<details><summary>Answer</summary>

**C.** And `RUN --mount=type=secret,id=tok` in the Dockerfile.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What is BuildKit's internal build description?

- A) A shell script
- B) A YAML file
- C) A binary image
- D) A graph of low-level operations (LLB)

<details><summary>Answer</summary>

**D.** This enables caching and parallelism.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does an empty `scratch` image lack for an HTTPS client?

- A) CA certificates
- B) Only a port
- C) Only a volume
- D) Nothing

<details><summary>Answer</summary>

**A.** The certificates must be copied in.
→ [Expert theory](expert.en.md)

</details>
