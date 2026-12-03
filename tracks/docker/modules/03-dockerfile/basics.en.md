---
title: "Dockerfile: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Dockerfile: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 02](../02-images-and-registries/basics.en.md). Output is from real builds (Docker Engine 29.6, BuildKit). The working folder contains `app.py`, `requirements.txt` and a `Dockerfile`; `app.py` prints its arguments.

## The first build

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY requirements.txt .
RUN echo "installing dependencies" && cat requirements.txt
COPY app.py .
ENTRYPOINT ["python", "app.py"]
CMD ["--default"]
```

| Instruction | What it does |
|---|---|
| `FROM` | the base image the build starts from |
| `WORKDIR` | the working folder for the next instructions and for the container |
| `COPY source target` | copies files from the build context into the image |
| `RUN` | runs a command at build time and saves the result as a layer |
| `ENTRYPOINT` | what to run when the container starts |
| `CMD` | default arguments for `ENTRYPOINT` (or the command if there is none) |

Build: `docker build -t learn/app:1 .` — the dot is the **build context** (the current folder).

## The layer cache

```console
$ docker build -t learn/app:1 .   # first build
[3/5] COPY requirements.txt .                  rebuilt
[4/5] RUN echo "installing dependencies" && ca rebuilt
[5/5] COPY app.py .                            rebuilt
$ (edit app.py) && docker build -t learn/app:2 .
[3/5] COPY requirements.txt .                  CACHED
[4/5] RUN echo "installing dependencies" && ca CACHED
[5/5] COPY app.py .                            rebuilt
```

After editing only `app.py`, the `COPY requirements.txt` and `RUN` steps come from the cache (`CACHED`); only `COPY app.py` is rebuilt. If `COPY . .` stood *before* `RUN`, any code change would reset the dependency install cache. The rule: first copy the dependency files and install them, then copy the code.

## ENTRYPOINT and CMD

```console
$ docker run --rm learn/app:2
app started with args: ['--default']
changed
$ docker run --rm learn/app:2 --custom 42   # args replace CMD, ENTRYPOINT stays
app started with args: ['--custom', '42']
changed
$ docker run --rm --entrypoint echo learn/app:2 override   # replaces ENTRYPOINT
override
```

- Arguments after the image name **replace `CMD`**, while `ENTRYPOINT` stays.
- `ENTRYPOINT` can be replaced only with the `--entrypoint` flag.
- The typical scheme: `ENTRYPOINT` is the program, `CMD` is its default arguments.

## Common beginner mistakes

- ❌ `COPY . .` before installing dependencies → ✅ the dependency file first, then the code.
- ❌ Many `RUN`s for every little thing → ✅ combine related commands with `&&`.
- ❌ Mixing up `ENTRYPOINT` and `CMD` → ✅ the program and its default arguments.
- ❌ Forgetting the dot in `docker build` → ✅ the build context is required.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Images and registries](../02-images-and-registries/basics.en.md)

## Sources

- [Dockerfile reference — Docker Docs](https://docs.docker.com/reference/dockerfile/)
- [Build cache — Docker Docs](https://docs.docker.com/build/cache/)
- [Best practices for Dockerfiles — Docker Docs](https://docs.docker.com/build/building/best-practices/)
