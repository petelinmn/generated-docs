---
title: "Multi-stage builds: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Multi-stage builds: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 03](../03-dockerfile/basics.en.md). Output is from real builds (Docker Engine 29.6, BuildKit). The source `hello.c`:

```c
#include <stdio.h>
int main(void) { puts("hello from a static binary"); return 0; }
```

## One stage

```dockerfile
FROM alpine:3.20
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c
CMD ["/hello"]
```

The `gcc` compiler and headers stay in the image: it weighs 62.6 MB for a program that needs a single binary.

## Two stages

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
# image sizes (docker image inspect .Size):
single-stage: 62.6 MB
multi-stage (scratch): 0.0 MB
layers in multi-stage image: 1
$ docker run --rm learn/multi-build:1 /hello   # --target build stops at the first stage
hello from a static binary
```

- The first stage (`build`) installs the compiler and builds a **static** binary (`-static`, no dependency on system libraries).
- The second stage starts from `scratch` — an empty image — and copies only `/hello`.
- The final image has one layer with one file; its size is tens of kilobytes (rounded to 0.0 MB).
- `docker build --target build` stops the build at the `build` stage: useful for debugging and tests.

## Rules

- Each `FROM` starts a new stage; files pass between stages only through `COPY --from`.
- The final image is the last stage unless `--target` is given.
- Stages are given names (`AS build`) to refer to them.

## Common beginner mistakes

- ❌ A dynamically linked binary in `scratch` → ✅ a static build or a base image with the needed libraries.
- ❌ Copying a whole directory from a stage → ✅ only the needed artifacts.
- ❌ Forgetting that `scratch` has no shell or utilities → ✅ `CMD` in exec form.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · Dockerfile](../03-dockerfile/basics.en.md)

## Sources

- [Multi-stage builds — Docker Docs](https://docs.docker.com/build/building/multi-stage/)
- [Dockerfile reference — FROM](https://docs.docker.com/reference/dockerfile/#from)
