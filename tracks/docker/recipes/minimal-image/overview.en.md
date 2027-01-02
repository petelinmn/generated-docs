---
title: "A minimal image"
lang: en
track: docker
kind: recipe
doc: overview
slug: minimal-image
part: 3
levels: [1, 2, 3, 4]
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2027-01-02
---

# A minimal image

🌐 [Русский](overview.ru.md) · **English**

> Recipe: shrink a Docker image — choose a smaller base image, move the build to a separate stage and, where possible, leave only the needed file in the final image.

## In short

Image size affects download time, disk space and the attack surface. There are several levels of saving and it is important to know honestly what each gives. A `slim` base instead of the full one saves tens of percent; `alpine` saves more but has musl instead of glibc. A multi-stage build (module 07) leaves only the result in the final image but saves almost nothing for pure Python code: the gain appears when the build needs a compiler. The extreme case is a static binary on `scratch`: an image the size of the file itself.

## Key ideas

- Size depends first of all on the base image.
- `alpine` is smaller but uses musl: some binary packages may not work.
- A multi-stage build keeps the compiler and caches out of the final image.
- For interpreted languages the saving of a multi-stage build is modest.
- A static binary + `scratch` is the minimum; but there is no shell and debugging is harder.
- Do not delete files in a later layer: they stay in the earlier one (see module 08).
- Size is not the only goal: reproducibility and security matter more than a few megabytes.

## Minimal example

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PIP_NO_CACHE_DIR=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

```console
$ docker build -q -t learn/min:slim . > /dev/null && echo slim
slim
$ docker build -q -f Dockerfile.alpine -t learn/min:alpine . > /dev/null && echo alpine
alpine
$ docker build -q -f Dockerfile.venv -t learn/min:venv . > /dev/null && echo venv
venv
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/min:(slim|alpine|venv) ' | sort
learn/min:alpine  97.1MB
learn/min:slim  200MB
learn/min:venv  205MB
```

## When to use and when not

| Situation | Approach |
|---|---|
| A Python service with no compilation | `slim` |
| A minimum is needed and there are no binary dependencies | `alpine` |
| A compiled language | a multi-stage build and `scratch` or a minimal base |
| Debugging inside the container is needed | an image with a shell |

- ❌ Do not move to `alpine` for size without checking dependencies.
- ❌ Do not chase megabytes at the expense of reproducibility.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | slim and alpine, size comparison |
| [2. Advanced theory](advanced.en.md) | a multi-stage build, a static binary on `scratch` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker minimal-image level 5` |
| 6. Tests | not created yet — `/learn docker minimal-image level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [07 · Multi-stage builds and BuildKit](../../modules/07-multi-stage-and-buildkit/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [Containerizing a Python application](../containerize-python-app/overview.en.md)
