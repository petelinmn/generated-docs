---
title: "Dockerfile"
lang: en
track: docker
kind: module
doc: overview
slug: 03-dockerfile
part: 1
levels: [1, 2, 3, 4]
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Dockerfile

🌐 [Русский](overview.ru.md) · **English**

> A Dockerfile is a text recipe for building an image: each instruction adds a layer, and the order of instructions determines how well the cache works.

## In short

A **Dockerfile** describes how to build an image: a base image (`FROM`), files (`COPY`), build commands (`RUN`) and what to run (`ENTRYPOINT`, `CMD`). The build is run by `docker build`; each instruction produces a step whose result is cached. The right order of instructions and a `.dockerignore` file speed up the build and make the image smaller.

## Key ideas

- **An instruction is a step:** `FROM`, `WORKDIR`, `COPY`, `RUN`, `ENTRYPOINT`, `CMD` and others.
- **Layer cache:** a step is rebuilt if its instruction or the files it copies changed; so are all the steps after it.
- **Order matters:** rarely changing things (dependencies) go higher, often changing ones (code) lower.
- **`ENTRYPOINT` and `CMD`:** the first is what to run, the second is default arguments that can be replaced.
- **Exec form (`["a","b"]`)** runs the process directly, **shell form** runs it through `/bin/sh -c`.
- **`.dockerignore`** excludes files from the build context.
- **PID 1:** the container's main process receives signals; the form of the instruction decides whether SIGTERM reaches it.

## Minimal example

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY requirements.txt .
RUN echo "installing dependencies" && cat requirements.txt
COPY app.py .
ENTRYPOINT ["python", "app.py"]
CMD ["--default"]
```

```console
$ docker run --rm learn/app:2
app started with args: ['--default']
changed
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| A reproducible build of an application image | a Dockerfile |
| A one-off experiment | `docker run` and `commit` |
| Many services | a Dockerfile for each + Compose (module 06) |

- ❌ Do not copy the whole project before installing dependencies: any code change will reset the install cache.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | instructions, `build`, cache, `ENTRYPOINT` and `CMD` |
| [2. Advanced theory](advanced.en.md) | `.dockerignore`, instruction forms, PID 1 and signals, `--init` |
| [3. Expert theory](expert.en.md) | instruction reference, BuildKit, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 03-dockerfile level 5` |
| 6. Tests | not created yet — `/learn docker 03-dockerfile level 6` |

## Related materials

- Before: [02 · Images and registries](../02-images-and-registries/overview.en.md)
- Containers: [01 · Containers and Docker](../01-containers-and-docker/overview.en.md)
- A sample Python application: the [Python track](../../../python/overview.en.md)
- Next: [04 · Volumes and data](../04-volumes-and-data/overview.en.md), [06 · Docker Compose](../06-compose/overview.en.md)
- Advanced builds: [07 · Multi-stage builds and BuildKit](../07-multi-stage-and-buildkit/overview.en.md)
- Foundation: [Linux: packages](../../../linux/modules/07-packages/overview.en.md)
- Scripts: [Linux: Bash scripting](../../../linux/modules/09-bash-scripting/overview.en.md)
- A Docker action in CI: [CI/CD · 07 Reuse](../../../cicd/modules/07-reusable-workflows-and-actions/overview.en.md)
- [Containerizing a Python application](../../recipes/containerize-python-app/overview.en.md) — recipe: layer cache, non-root, healthcheck
- [Containerizing ASP.NET Core](../../recipes/containerize-dotnet-app/overview.en.md)
- [hadolint](../../tools/hadolint/overview.en.md)
