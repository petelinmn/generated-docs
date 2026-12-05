---
title: "Containerizing a Python application: advanced"
lang: en
track: docker
kind: recipe
doc: advanced
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Containerizing a Python application: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: Docker 29.6, `python:3.12-slim`.

## The layer cache on a code edit

After editing only `app.py`, a rebuild uses the cache for the dependency layers: only `COPY app.py` is rebuilt:

```console
$ echo '# edited' >> app.py
$ docker build --progress=plain -t learn/rpy:3 . 2>&1
[2/6] RUN useradd --uid 10001 --create-home app      CACHED
[4/6] COPY requirements.txt .                        CACHED
[5/6] RUN pip install -r requirements.txt            CACHED
[6/6] COPY app.py .                                  CACHED
```

## Image sizes

```console
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/rpy:(1|2) ' | sort
learn/rpy:1  203MB
learn/rpy:2  200MB
```

The sizes are almost the same: the improved variant is for safety and fast rebuilds, not for saving space. Reducing size is the job of a minimal image.

## Common mistakes

- **`USER` before installing dependencies:** `pip install` without write access to system directories fails.
- **`CMD` in shell form (`CMD gunicorn ...`):** the process is a child of `/bin/sh` and may not get `SIGTERM`.
- **`latest` instead of a base image version:** reproducibility is lost.
- **Secrets in `ENV` or `COPY .env`:** they stay in the layers and the image history.
- **`HEALTHCHECK` without `start-period`:** the container is marked unhealthy while the application starts.

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)

## Sources

- [Docker: Build cache](https://docs.docker.com/build/cache/)
- [Docker: HEALTHCHECK](https://docs.docker.com/reference/dockerfile/#healthcheck)
- [Docker: USER](https://docs.docker.com/reference/dockerfile/#user)
