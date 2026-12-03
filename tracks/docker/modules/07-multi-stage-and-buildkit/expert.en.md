---
title: "Multi-stage builds and BuildKit: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Multi-stage builds and BuildKit: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6, BuildKit.

## Reference

| Feature | Syntax |
|---|---|
| A named stage | `FROM image AS name` |
| Copying from a stage | `COPY --from=name src dst` |
| Copying from another image | `COPY --from=nginx:1.27-alpine /etc/nginx/nginx.conf /x` |
| Build up to a stage | `docker build --target name` |
| A secret | `RUN --mount=type=secret,id=name` + `--secret id=name,src=file` |
| A cache mount | `RUN --mount=type=cache,target=path` |
| A bind mount for the step | `RUN --mount=type=bind,source=…,target=…` |
| Choosing the syntax version | first line `# syntax=docker/dockerfile:1` |
| A build argument | `ARG` / `--build-arg` |

## Internals

- **BuildKit** turns a Dockerfile into a graph of low-level operations (LLB), caches them by content and runs independent branches in parallel.
- **Cache:** the step key includes the instruction, the input files and the parent step; cache mounts are stored separately from layers.
- **Secrets and SSH:** are mounted into a temporary file system of the step and are not written into a layer.
- **The final image:** consists only of the layers of the target stage; intermediate stages stay in the builder cache but not in the image.
- **Builders:** `docker build` uses the built-in BuildKit; advanced features (multi-platform, external cache) go through `docker buildx` (module 15).

## Gotchas

### 1. `COPY --from` and ownership

Files keep the owner from the source stage; `--chown` changes it while copying.

### 2. A secret without a matching `id`

Without a matching `--secret id=…` the secret file in the step is empty or missing: the build may "pass" with a wrong result.

### 3. A cache mount is not guaranteed

It may be cleared; the build must not depend on it.

### 4. `scratch` without CA certificates

An empty image has no certificates or time zone data: HTTPS clients will not work until you copy them in.

### 5. A stage's size does not matter

The size of intermediate stages does not affect the final image, but it affects build time and cache.

## Trade-offs and alternatives

- **`scratch`, `distroless` or `alpine`:** the minimum against debugging convenience (a shell, utilities).
- **A multi-stage build or a build outside Docker:** reproducibility against the speed of local incremental builds.
- **Cache mounts or layer cache:** speeding up package managers against simplicity.

## Interview questions

<details><summary>1. Why a multi-stage build?</summary>

To build in one stage (the compiler, build dependencies) and take only the artifacts into the final image: smaller size and attack surface.

→ [Basics](basics.en.md#two-stages)

</details>

<details><summary>2. How to pass a file from one stage to another?</summary>

`COPY --from=stage_name /path /destination`.

→ [Basics](basics.en.md#rules)

</details>

<details><summary>3. What is `FROM scratch`?</summary>

An empty base image with no files or shell; suits static binaries.

→ [Basics](basics.en.md#two-stages)

</details>

<details><summary>4. What is `--target` for?</summary>

To stop the build at the given stage: debugging, running tests, separate images from one Dockerfile.

→ [Basics](basics.en.md#two-stages)

</details>

<details><summary>5. Gotcha: a binary in `scratch` does not run. Why?</summary>

It is dynamically linked and looks for libraries that are absent. You need a static build or a base image with libraries.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>6. How to use a secret safely during a build?</summary>

`RUN --mount=type=secret,id=…` and `docker build --secret`: the secret exists only during the step and does not enter the layers.

→ [Advanced](advanced.en.md#build-secrets)

</details>

<details><summary>7. Why are `ARG` and `ENV` unsuitable for secrets?</summary>

The values are kept in the image metadata and history and can be read through `docker history`/`inspect`.

→ [Advanced](advanced.en.md#build-secrets)

</details>

<details><summary>8. What does `--mount=type=cache` do?</summary>

Keeps a directory between builds (for example a pip cache) without including it in the image layers.

→ [Advanced](advanced.en.md#cache-mounts)

</details>

<details><summary>9. Which stages does BuildKit skip?</summary>

Those the final (target) stage does not depend on.

→ [Advanced](advanced.en.md#parallelism-and-unused-stages)

</details>

<details><summary>10. Do independent stages build in parallel?</summary>

Yes: BuildKit builds a dependency graph and runs independent branches at the same time.

→ [Advanced](advanced.en.md#parallelism-and-unused-stages)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [08 · Image optimization and security](../08-image-optimization-and-security/overview.en.md)
- The base Dockerfile: [03 · Dockerfile](../03-dockerfile/expert.en.md)

## Sources

- [BuildKit — Docker Docs](https://docs.docker.com/build/buildkit/)
- [Multi-stage builds — Docker Docs](https://docs.docker.com/build/building/multi-stage/)
- [Build secrets — Docker Docs](https://docs.docker.com/build/building/secrets/)
