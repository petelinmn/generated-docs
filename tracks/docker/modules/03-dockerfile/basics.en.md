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
updated: 2026-12-28
---

# Dockerfile: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 02](../02-images-and-registries/basics.en.md). Output is from real builds (Docker Engine 29.6, BuildKit). The working folder contains `app.py`, `requirements.txt` and a `Dockerfile`; `app.py` prints its arguments.

## What this module is about

[Module 02](../02-images-and-registries/basics.en.md) explained that an image consists of layers and has a name. The shop image must be built repeatably from a description in a file and not by hand through `docker commit`. By the end of the module the reader can:

- write a `Dockerfile` of five to seven instructions and build an image from it;
- explain how the layer cache works and why the order of instructions affects build speed;
- distinguish `ENTRYPOINT` from `CMD` and change start arguments;
- understand what the build context is.

## The model: a recipe that is executed from top to bottom

A **Dockerfile** is a text file with build instructions. Each instruction that changes files (`RUN`, `COPY`) creates a layer. The **build context** is the folder that `docker build` hands to the builder: `COPY` takes files from it. The **layer cache** is reuse of a layer if the instruction and everything that goes into it (for example the content of copied files) did not change since the previous build; after the first changed step the cache is reset for all following steps.

An analogy: a build is a recipe with ready semi-finished products. If none of the first steps changed their result is taken from the shelf and cooking starts at the first changed step. That is why what changes rarely (dependencies) is put at the beginning and what changes often (code) at the end.

```mermaid
flowchart TD
  F[FROM alpine:3.20] --> W[WORKDIR /app]
  W --> C1[COPY deps.txt]
  C1 --> R[RUN install dependencies]
  R --> C2[COPY app.sh]
  C2 --> E[ENTRYPOINT and CMD]
  C2 -.->|code changed: only this step and below are rebuilt| E
```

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

## A scenario: instruction order and the cache

The folder `ctx` holds `deps.txt` (a list of dependencies), `app.sh` (the code of the shop application) and two Dockerfiles. In `good.Dockerfile` `deps.txt` is copied first, then comes `RUN` and then the code is copied; in `bad.Dockerfile` the whole context is copied by one command `COPY . .` before `RUN`. The script builds both variants, changes only the code and builds again. The first build uses `--no-cache` so that the result does not depend on previous runs:

`good.Dockerfile`:

```dockerfile
FROM alpine:3.20
WORKDIR /app
COPY deps.txt .
RUN echo "installing dependencies" && cat deps.txt
COPY app.sh .
ENTRYPOINT ["sh", "app.sh"]
CMD ["--default"]
```

`bad.Dockerfile`:

```dockerfile
FROM alpine:3.20
WORKDIR /app
COPY . .
RUN echo "installing dependencies" && cat deps.txt
ENTRYPOINT ["sh", "app.sh"]
CMD ["--default"]
```

`build.sh`:

```bash
#!/usr/bin/env bash
# Compare two Dockerfiles: after a code-only change, is the dependency step reused?
set -u
cd ctx
echo 'echo "shop api started with args: $*"' > app.sh      # version 1 of the code

build() {  # $1 variant, $2 tag, $3 extra flag; prints whether the RUN step came from the cache
  local log n
  log=$(docker build --progress=plain ${3:-} -f "$1.Dockerfile" -t "learn/shop-$1:$2" . 2>&1)
  n=$(echo "$log" | grep -E '^#[0-9]+ \[.*RUN echo' | head -1 | sed -E 's/^#([0-9]+).*/\1/')
  if echo "$log" | grep -qE "^#$n CACHED"; then echo "$1 build $2: RUN step CACHED"; else echo "$1 build $2: RUN step executed"; fi
}
for v in good bad; do build $v 1 --no-cache; done
echo 'echo "shop api started with args: $* (v2)"' > app.sh; echo "# $RANDOM$RANDOM" >> app.sh   # change only the code (the comment makes the file unique)
for v in good bad; do build $v 2; done
echo "run: $(docker run --rm learn/shop-good:2)"
echo "run: $(docker run --rm learn/shop-good:2 --custom 42)"
echo "override: $(docker run --rm --entrypoint echo learn/shop-good:2 override)"
docker rmi learn/shop-good:1 learn/shop-good:2 learn/shop-bad:1 learn/shop-bad:2 >/dev/null
```

```text
good build 1: RUN step executed
bad build 1: RUN step executed
good build 2: RUN step CACHED
bad build 2: RUN step executed
run: shop api started with args: --default (v2)
run: shop api started with args: --custom 42 (v2)
override: override
```

### Walkthrough

- Both first builds execute the `RUN` step (`--no-cache`).
- After editing only `app.sh` the `RUN` step of `good` comes from the cache (`CACHED`): `deps.txt` did not change and the code is copied later.
- In `bad` the `RUN` step is executed again: `COPY . .` captured the changed `app.sh`, the layer changed and the cache was reset for all following steps. In a real project dependency installation taking minutes would stand here.
- A run without arguments gives `--default` — the value of `CMD`; arguments after the image name replace `CMD` while `ENTRYPOINT` (`sh app.sh`) stays; `--entrypoint` replaces `ENTRYPOINT` itself.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a repeatable image build | `Dockerfile` | `docker commit`: cannot be reproduced |
| a program with default arguments | `ENTRYPOINT` + `CMD` | `CMD` alone if a user should easily replace the whole command |
| dependencies that rarely change | copy the dependency file before the code | `COPY . .` at the beginning |
| a small final image | a multi-stage build ([module 07](../07-multi-stage-and-buildkit/basics.en.md)) | a single stage with a compiler |

Comparison with analogues: a `Dockerfile` is declarative but is executed in order; a similar role is played by builders without Docker (Buildpacks, Jib) that build an image from sources without a file. A shell script also works with layers and a cache but is not as easily repeatable between machines.

## Try it yourself

1. Add a second line `CMD ["--second"]` to the end of `good.Dockerfile`. Which arguments does the application get without parameters?
2. Change `deps.txt` and rebuild `good`. Which steps are executed again?
3. What happens if `docker build -f good.Dockerfile -t x` is run without the dot?

<details>
<summary>Answers</summary>

1. `--second`: if `CMD` is given several times the last one applies (checked by running).
2. `COPY deps.txt`, then `RUN` and `COPY app.sh`: the cache is reset from the first changed step and all following steps are executed again.
3. Docker reports that the build context is required (`docker buildx build` requires 1 argument): the dot is a mandatory argument.

</details>

## Common beginner mistakes

- ❌ `COPY . .` before installing dependencies → ✅ the dependency file first, then the code.
- ❌ Many `RUN`s for every little thing → ✅ combine related commands with `&&`.
- ❌ Mixing up `ENTRYPOINT` and `CMD` → ✅ the program and its default arguments.
- ❌ Forgetting the dot in `docker build` → ✅ the build context is required.

## Summary

- A `Dockerfile` describes an image build repeatably; the instructions `RUN` and `COPY` create layers.
- The layer cache skips unchanged steps; after the first changed step all following ones are executed again.
- What rarely changes (the dependency file) is copied first and what changes often (code) later.
- `ENTRYPOINT` is the program, `CMD` is its default arguments; arguments after the image name replace `CMD`.
- The dot in `docker build` is the build context: the folder from which files are taken.

**Next:** a container forgets its data when removed. How to keep it — in [module 04](../04-volumes-and-data/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Images and registries](../02-images-and-registries/basics.en.md)

## Sources

- [Dockerfile reference — Docker Docs](https://docs.docker.com/reference/dockerfile/)
- [Build cache — Docker Docs](https://docs.docker.com/build/cache/)
- [Best practices for Dockerfiles — Docker Docs](https://docs.docker.com/build/building/best-practices/)
