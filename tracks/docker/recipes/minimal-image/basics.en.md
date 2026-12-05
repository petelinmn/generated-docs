---
title: "A minimal image: basics"
lang: en
track: docker
kind: recipe
doc: basics
slug: minimal-image
part: 3
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2026-12-05
---

# A minimal image: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified on Docker 29.6; the sizes are as of the run and depend on the image versions.

## The same service on different bases

A Flask application is built on `python:3.12-slim` and `python:3.12-alpine`. The `Dockerfile` differs only in the base:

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

The sizes of the built images (the third is the multi-stage variant, discussed below):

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

The alpine image works the same way:

```console
$ docker run -d --name learn-min -p 18121:8000 learn/min:alpine > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18121/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18121/
{"message":"hello"}
```

## What alpine gave

The size dropped roughly twofold (97 MB against 200 MB), but the price is a different C library (musl) and a less familiar environment: packages with binary extensions for glibc may fail to install or need compilation.

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [07 · Multi-stage builds and BuildKit](../../modules/07-multi-stage-and-buildkit/overview.en.md)

## Sources

- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)
- [Docker Hub: python](https://hub.docker.com/_/python)
- [Docker: Building best practices](https://docs.docker.com/build/building/best-practices/)
