---
title: "Dockerfile: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Dockerfile: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6, BuildKit, Dockerfile reference (syntax 1).

## Reference

| Instruction | Purpose | Notes |
|---|---|---|
| `FROM [--platform=…] image [AS name]` | base image, build stage | `scratch` is an empty image |
| `RUN` | a build-time command | shell or exec form; `--mount` — BuildKit cache and secrets |
| `CMD` | default command or arguments | only the last `CMD` counts |
| `ENTRYPOINT` | the container's program | replaced by `--entrypoint` |
| `COPY`, `ADD` | files from the context (and URLs/archives for `ADD`) | `--chown`, `--from=stage` |
| `WORKDIR` | working folder | created automatically |
| `ENV` | environment variables | kept in the image and in the container |
| `ARG` | build-time-only variables | not for secrets: visible in history |
| `EXPOSE` | documents a port | does not publish the port |
| `VOLUME` | a volume mount point | the data does not go into the image |
| `USER` | user for the next steps and for running | root by default |
| `LABEL` | metadata | key-value |
| `HEALTHCHECK` | a health check | see module 10 |
| `STOPSIGNAL` | the signal for `docker stop` | SIGTERM by default |
| `SHELL` | the shell for the shell form | `["/bin/sh","-c"]` by default |
| `ONBUILD` | an instruction for child images | rarely needed |

`ENTRYPOINT` and `CMD` combinations: neither — nothing to run; only `CMD` — a command; only `ENTRYPOINT` — a program without arguments; both — `ENTRYPOINT` plus arguments from `CMD` (unless `docker run` supplies its own).

## Internals

- **The builder:** BuildKit builds a dependency graph of steps and runs independent ones in parallel; each step gets a cache key from the instruction, the input files and the parent step.
- **The cache:** a `RUN` step is cached by the command text, not by its result: `RUN apt-get update` is not refreshed until the text or the parent layer changes. `COPY` is cached by the content and metadata of the copied files.
- **Metadata versus layers:** `ENV`, `CMD`, `EXPOSE`, `LABEL` and the like create no file-system layers (we saw the `CMD` entry in history without a layer).
- **The context:** the client sends the builder only the context files minus `.dockerignore`; `COPY ../x` cannot leave it.
- **PID 1:** the kernel installs no default signal handlers for PID 1, so SIGTERM without an explicit handler is ignored.

## Gotchas

### 1. `ENV` and `ARG`

`ARG` is visible only at build time but stays in the layer history (`docker history`); `ENV` goes into the container environment. Do not put secrets in either.

### 2. `RUN cd` does not change the folder for long

`RUN cd /x` works only inside that `RUN`; for a lasting change use `WORKDIR`.

### 3. Shell-form `CMD` and variables

In the shell form `CMD echo $HOME` expands variables by the shell; in the exec form there is no expansion unless you start a shell yourself.

### 4. `EXPOSE` does not publish a port

It is documentation. `-p` or `-P` publishes.

### 5. A layer with a deletion does not shrink the image

Deleting in the next `RUN` only hides the file. Delete in the same `RUN` or use a multi-stage build (module 07).

### 6. Two `CMD`s

Only the last one counts.

## Trade-offs and alternatives

- **Few layers or a good cache:** combining `RUN`s saves layers, separate steps speed up rebuilds.
- **A Dockerfile or buildpacks/Jib:** explicit control against automatic builds without a Dockerfile.
- **A thin base image or convenience:** `alpine` and `distroless` are smaller, but `glibc`/debugging get harder.
- **`COPY` or `ADD`:** predictability against extra capabilities.

## Interview questions

<details><summary>1. What does the layer cache do and when is it invalidated?</summary>

Docker reuses a step's result if the instruction and the input files did not change. If a step changed, it and all the following steps are rebuilt.

→ [Basics](basics.en.md#the-layer-cache)

</details>

<details><summary>2. Why is `COPY requirements.txt` placed before `COPY . .`?</summary>

So that a code change does not reset the cache of the dependency install step: it depends only on the dependency file.

→ [Basics](basics.en.md#the-layer-cache)

</details>

<details><summary>3. How does `ENTRYPOINT` differ from `CMD`?</summary>

`ENTRYPOINT` is the program, `CMD` is default arguments; `docker run` arguments replace `CMD`, while `ENTRYPOINT` is replaced only with `--entrypoint`.

→ [Basics](basics.en.md#entrypoint-and-cmd)

</details>

<details><summary>4. How does the exec form differ from the shell form?</summary>

The exec form (`["a","b"]`) runs the program directly as PID 1; the shell form goes through `/bin/sh -c`, so PID 1 is the shell.

→ [Advanced](advanced.en.md#exec-form-and-shell-form-pid-1)

</details>

<details><summary>5. Gotcha: `docker stop` waits for a long time. What to check?</summary>

Whether PID 1 receives SIGTERM and handles it: the shell form and a program without a handler wait 10 seconds before SIGKILL. Fixes: the exec form, a signal handler, `--init`.

→ [Advanced](advanced.en.md#exec-form-and-shell-form-pid-1)

</details>

<details><summary>6. What does `--init` do?</summary>

Runs `docker-init` as PID 1: it forwards signals to the child process and reaps zombies.

→ [Advanced](advanced.en.md#exec-form-and-shell-form-pid-1)

</details>

<details><summary>7. Why `.dockerignore`?</summary>

It excludes files from the build context: a faster build, a smaller image, no secrets or junk.

→ [Advanced](advanced.en.md#dockerignore)

</details>

<details><summary>8. What is the build context?</summary>

The set of files the client sends to the builder (the folder in `docker build .`); `COPY` sees only it.

→ [Basics](basics.en.md#the-first-build)

</details>

<details><summary>9. Why combine `apt-get update` and `install` in one `RUN`?</summary>

A separate `update` layer is cached and goes stale, and `install` then uses an outdated package list.

→ [Advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>10. Gotcha: a file was removed by a following `RUN rm` — the image did not shrink. Why?</summary>

Layers are immutable: the file stays in the earlier layer, `rm` only hides it. Delete it in the same `RUN`.

→ [Advanced](advanced.en.md#best-practices)

</details>

<details><summary>11. How does `COPY` differ from `ADD`?</summary>

`ADD` can also unpack local archives and download URLs; `COPY` is recommended for plain copying as it is more predictable.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>12. What does `WORKDIR` do?</summary>

Sets the working folder for the following instructions and for the container process; creates the folder if it is missing.

→ [Basics](basics.en.md#the-first-build)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Images: [02 · Images and registries](../02-images-and-registries/expert.en.md)
- Containers: [01 · Containers and Docker](../01-containers-and-docker/expert.en.md)

## Sources

- [Dockerfile reference — Docker Docs](https://docs.docker.com/reference/dockerfile/)
- [Build cache invalidation — Docker Docs](https://docs.docker.com/build/cache/invalidation/)
- [Best practices for Dockerfiles — Docker Docs](https://docs.docker.com/build/building/best-practices/)
- [BuildKit — Docker Docs](https://docs.docker.com/build/buildkit/)
