---
title: "A minimal image: expert"
lang: en
track: docker
kind: recipe
doc: expert
slug: minimal-image
part: 3
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2026-12-05
---

# A minimal image: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: Docker 29.6.

## Reference

| Technique | Effect | Verified |
|---|---|---|
| `slim` instead of the full image | smaller, glibc | yes (the recipe base) |
| `alpine` | noticeably smaller, musl | yes |
| a multi-stage build with a venv | almost no gain for pure Python | yes |
| a static binary + `scratch` | the minimum | yes |
| `.dockerignore` | a smaller context | see the Python recipe |
| merging `RUN` commands and cleaning in the same layer | fewer layers | not run |
| distroless images | no shell but with libraries | not run |
| `docker image history`, `dive` | where the space goes | partly |
| `docker buildx build --squash`, layer compression (zstd) | other ways | not run |

> ⚠️ Check: distroless images, zstd layer compression, `--squash` and analyzing layers with `dive` — see the documentation; not run here.

## Internals

The size of an image is the sum of its layers; deleting a file in a new layer only hides it and does not free space. A multi-stage build works because the final image is assembled anew from selected files of the previous stage (`COPY --from`), and the layers of the build stage do not enter it. The `scratch` image is a reserved empty start: the file system consists only of the copied files.

## Gotchas

- **musl and glibc:** `manylinux` binary wheels do not fit alpine; packages compile longer or fail to build.
- **A static build needs static libraries:** `gcc -static` on alpine (musl) works; on glibc distributions building static programs has quirks.
- **Vulnerabilities do not depend on size:** a small image has fewer packages but not an absence of problems; scan the image.
- **No shell:** `docker exec ... sh` does not work; debug through a companion image.

## Trade-offs and alternatives

- **`slim` or `alpine`:** reliability and compatibility against megabytes.
- **`scratch` or distroless:** distroless includes libraries and CA certificates, `scratch` only your file.
- **One image or a separate one for debugging:** an image with a shell is useful for debugging.

> ⚠️ Check: the comparison of sizes and security of distroless, Chainguard images and Alpine — see their documentation; not run.

## Interview questions

<details><summary>1. What does image size depend on first of all?</summary>

On the base image and on which files stay in the layers.

→ [basics](basics.en.md#the-same-service-on-different-bases)

</details>

<details><summary>2. How does alpine differ from slim?</summary>

alpine is smaller but uses musl instead of glibc: binary packages may not work.

→ [basics](basics.en.md#what-alpine-gave)

</details>

<details><summary>3. Why a multi-stage build?</summary>

So the compiler, headers and caches stay in the build stage and only the result goes into the final image.

→ [advanced level](advanced.en.md#a-multi-stage-build-for-python)

</details>

<details><summary>4. Why is the gain small for pure Python?</summary>

The final image still holds a base with the interpreter and the dependencies are needed in full.

→ [advanced level](advanced.en.md#a-multi-stage-build-for-python)

</details>

<details><summary>5. What is `scratch`?</summary>

An empty base image: it holds only what you copied.

→ [advanced level](advanced.en.md#the-extreme-case-a-static-binary-and-scratch)

</details>

<details><summary>6. Why does `RUN rm` not shrink the image?</summary>

The file stays in the previous layer; the new layer only hides it.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>7. Why will a dynamic binary not start on `scratch`?</summary>

There are no libraries (libc, the loader): static linking is needed.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>8. How do you debug a container without a shell?</summary>

A separate debug image or a temporary container with tools attached to the same namespaces.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>9. scratch or distroless?</summary>

distroless includes libc and certificates; scratch only your static file.

→ [expert level](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>10. Does a small image make you safer?</summary>

Fewer packages mean a smaller surface but no guarantee; the image must be scanned.

→ [expert level](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [07 · Multi-stage builds and BuildKit](../../modules/07-multi-stage-and-buildkit/overview.en.md)
- [15 · Multi-platform and supply chain](../../modules/15-multi-platform-and-supply-chain/overview.en.md)

## Sources

- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)
- [Docker: Building best practices](https://docs.docker.com/build/building/best-practices/)
- [Docker Hub: scratch](https://hub.docker.com/_/scratch)
