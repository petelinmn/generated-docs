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
updated: 2026-12-28
---

# Multi-stage builds: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 03](../03-dockerfile/basics.en.md). Output is from real builds (Docker Engine 29.6, BuildKit). The source `hello.c`:

```c
#include <stdio.h>
int main(void) { puts("hello from a static binary"); return 0; }
```

## What this module is about

In [module 03](../03-dockerfile/basics.en.md) an image was built from one `Dockerfile` step by step. If a build needs a compiler and header files they stay in the image although only one finished file is needed at run time. By the end of the module the reader can:

- explain how a multi-stage build differs from a single-stage one;
- split a `Dockerfile` into a build stage and a run stage;
- stop a build at the needed stage with the flag `--target`;
- understand why a static binary and the image `scratch` are needed.

## The model: a workshop and a showcase

A **stage** is a part of a `Dockerfile` that starts with `FROM`; each stage has its own file system. Files pass between stages only with the command `COPY --from=<stage>` and the last stage goes into the final image. So the compiler lives in the "workshop" (the build stage) and only the finished product is carried to the "showcase" (the run stage). **`scratch`** is an empty image without files, a shell and utilities; only a **static binary** can be put into it — a program with all needed libraries already built in.

An analogy: the workshop with its tools stays in the shop and the buyer is sent the finished thing in a box.

```mermaid
flowchart LR
  subgraph B[stage build: alpine + gcc]
    S[hello.c] --> X[gcc -static]
    X --> BIN["/hello"]
  end
  BIN -->|COPY --from=build| R[stage final: scratch]
  R --> IMG[image: one file]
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

## A scenario: the size of the shop image

The same program (`hello.c`, a stand-in for a shop service) is built in two ways. The script compares image sizes, checks the run and the number of layers and also starts a shell in the final image. The single-stage `single.Dockerfile`:

```dockerfile
FROM alpine:3.20
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c
CMD ["/hello"]
```

The two-stage `multi.Dockerfile`:

```dockerfile
FROM alpine:3.20 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
```

`sizes.sh`:

```bash
#!/usr/bin/env bash
# Compare a single-stage and a two-stage build of the same program.
set -u
export MSYS_NO_PATHCONV=1
cd ctx
docker build -q -f single.Dockerfile -t learn/shop-single:1 . >/dev/null
docker build -q -f multi.Dockerfile -t learn/shop-multi:1 . >/dev/null
docker build -q -f multi.Dockerfile --target build -t learn/shop-build:1 . >/dev/null
kb() { echo "$(( $(docker image inspect "$1" --format '{{.Size}}') / 1024 )) KiB"; }
echo "single-stage:  $(kb learn/shop-single:1)"
echo "multi-stage:   $(kb learn/shop-multi:1)"
echo "build target:  $(kb learn/shop-build:1)"
echo "run multi:     $(docker run --rm learn/shop-multi:1)"
echo "run build:     $(docker run --rm learn/shop-build:1 /hello)"
echo "layers multi:  $(docker image inspect learn/shop-multi:1 --format '{{len .RootFS.Layers}}')"
docker run --rm --entrypoint sh learn/shop-multi:1 -c true >/dev/null 2>&1; echo "shell in multi: exit code $? (no shell in scratch)"
docker rmi learn/shop-single:1 learn/shop-multi:1 learn/shop-build:1 >/dev/null
```

```text
single-stage:  61112 KiB
multi-stage:   28 KiB
build target:  61112 KiB
run multi:     hello from a static binary
run build:     hello from a static binary
layers multi:  1
shell in multi: exit code 127 (no shell in scratch)
```

### Walkthrough

- The single-stage image weighs about 61 MiB (`61112 KiB`): the compiler and headers needed only at build time stayed in it.
- The two-stage image is 28 KiB: one layer with one file `/hello`.
- `--target build` stops the build at the first stage: the image equals the single-stage one in size and `/hello` runs in it. This is how a build is debugged and tests run without reaching the final stage.
- There is no shell in `scratch`: `sh` does not start (code 127). That is why `CMD` is written in list form (`["/hello"]`) without a shell.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a compiled language (Go, Rust, C) | a multi-stage build, the result is `scratch` or a minimal image | a single stage with a compiler |
| an interpreted language with dependencies | a multi-stage build: build dependencies, carry over the environment | `scratch`: an interpreter is needed |
| debugging inside the container is needed | a final image with a shell (for example `alpine`) | `scratch`: no utilities |
| tests in the build | `--target` at the test stage | running tests in the final image |

Comparison with analogues: a program can be built on the host and the binary copied into the image but then the build depends on the machine; a multi-stage build makes it repeatable. Image reduction and security are in [module 08](../08-image-optimization-and-security/basics.en.md).

## Try it yourself

1. Remove `-static` from the `gcc` command of the two-stage file and run the image. What happens?
2. What does `docker run --rm learn/shop-multi:1 ls` show?
3. How to build only the first stage and start a shell in it?

<details>
<summary>Answers</summary>

1. `exec /hello: no such file or directory` (checked by running): a dynamically built program needs system libraries and `scratch` has none; the message is misleading — the loader is missing and not the file `/hello`.
2. A start error: the image has no utility `ls` just as it has no shell.
3. `docker build --target build -t x .` and then `docker run --rm -it x sh`: the first stage has Alpine and a shell.

</details>

## Common beginner mistakes

- ❌ A dynamically linked binary in `scratch` → ✅ a static build or a base image with the needed libraries.
- ❌ Copying a whole directory from a stage → ✅ only the needed artifacts.
- ❌ Forgetting that `scratch` has no shell or utilities → ✅ `CMD` in exec form.

## Summary

- Every `FROM` starts a new stage; the last one goes into the final image.
- Files pass between stages only through `COPY --from`.
- The compiler and build dependencies stay in the build stage: the shop image takes 28 KiB instead of 61 MiB.
- A static binary is put into `scratch`; there is no shell or utilities there.
- `--target` stops the build at the needed stage for debugging and tests.

**Next:** how to reduce an image further and run it more safely — in [module 08](../08-image-optimization-and-security/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · Dockerfile](../03-dockerfile/basics.en.md)

## Sources

- [Multi-stage builds — Docker Docs](https://docs.docker.com/build/building/multi-stage/)
- [Dockerfile reference — FROM](https://docs.docker.com/reference/dockerfile/#from)
