---
title: "Multi-stage builds and BuildKit"
lang: en
track: docker
kind: module
doc: overview
slug: 07-multi-stage-and-buildkit
part: 2
levels: [1, 2, 3, 4]
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Multi-stage builds and BuildKit

🌐 [Русский](overview.ru.md) · **English**

> A multi-stage build builds the application in one image but takes only the result into the final one: the compiler and sources never reach production.

## In short

A Dockerfile can have several `FROM`s: each starts a **stage**. Heavy build tools stay in the early stages, and only the finished artifacts are copied into the final image with `COPY --from`. **BuildKit** is Docker's modern builder: it builds a graph of steps, runs independent stages in parallel and supports cache mounts and build secrets (`RUN --mount`).

## Key ideas

- **A stage:** `FROM … AS name`; the final image is the last stage.
- **`COPY --from=name`:** takes files from another stage.
- **`FROM scratch`:** an empty base image for static binaries.
- **`--target`:** build up to the given stage.
- **Build secrets:** `RUN --mount=type=secret` — the secret is available only during the step and does not enter the layers.
- **Cache mounts:** `RUN --mount=type=cache` keeps a package manager cache between builds.

## Minimal example

```dockerfile
FROM alpine:3.20 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
```

```console
$ docker run --rm learn/multi:1
hello from a static binary
```

The two-stage image weighs a fraction of a megabyte against 62.6 MB for the single-stage one. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| A compiled language (C, Go, Rust, .NET) | a multi-stage build |
| Building a frontend (Node) and serving static files | a build stage + a light web server |
| An interpreted language with no build step | one stage is enough |

- ❌ Do not leave compilers and sources in the final image.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | stages, `COPY --from`, `scratch`, `--target` |
| [2. Advanced theory](advanced.en.md) | build secrets, cache mounts, parallelism |
| [3. Expert theory](expert.en.md) | reference, BuildKit internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 07-multi-stage-and-buildkit level 5` |
| 6. Tests | not created yet — `/learn docker 07-multi-stage-and-buildkit level 6` |

## Related materials

- Before: [03 · Dockerfile](../03-dockerfile/overview.en.md)
- Next: [08 · Image optimization and security](../08-image-optimization-and-security/overview.en.md)
- Building images in CI: [CI/CD · 08 Containers in CI](../../../cicd/modules/08-containers-in-ci/overview.en.md)
- [A minimal image](../../recipes/minimal-image/overview.en.md) — recipe: slim, alpine, scratch
- [dive](../../tools/dive/overview.en.md)
- [Go logging and configuration](../../../golang/modules/14-logging-and-configuration/overview.en.md)
