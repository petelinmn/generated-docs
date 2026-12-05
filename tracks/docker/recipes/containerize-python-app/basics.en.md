---
title: "Containerizing a Python application: basics"
lang: en
track: docker
kind: recipe
doc: basics
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Containerizing a Python application: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified on Docker 29.6, the `python:3.12-slim` image, Flask 3 and gunicorn 23. Containers and images use the `learn` prefix and free ports.

## The initial variant

The application serves JSON and a health page; `uid` shows who the process runs as:

`app.py`:

```python
import os
from flask import Flask, jsonify

app = Flask(__name__)


@app.get("/")
def index():
    return jsonify(message="hello", uid=os.getuid())


@app.get("/health")
def health():
    return "ok"
```

`requirements.txt`:

```text
flask==3.1.*
gunicorn==23.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
WORKDIR /app
COPY . .
RUN pip install -r requirements.txt
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

Build and run:

```console
$ docker build -q -t learn/rpy:1 . > /dev/null && echo built
built
```

```console
$ docker run -d --name learn-rpy -p 18101:8000 learn/rpy:1 > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18101/health >/dev/null && break; sleep 0.5; done; curl -s localhost:18101/
{"message":"hello","uid":0}
```

## What is wrong here

- `COPY . .` before `pip install`: any code edit invalidates the layer cache of the dependencies.
- The process runs as root (`"uid":0`).
- The whole directory content goes into the image: `.git`, `.env`, caches.
- There is no health check.

## The improved Dockerfile

`Dockerfile`:

```text
FROM python:3.12-slim

ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1

# A fixed non-root user: numeric ids work with Kubernetes runAsNonRoot checks
RUN useradd --uid 10001 --create-home app
WORKDIR /app

# Dependencies first: this layer is rebuilt only when requirements.txt changes
COPY requirements.txt .
RUN pip install -r requirements.txt

COPY app.py .
USER app

EXPOSE 8000
HEALTHCHECK --interval=2s --timeout=2s --start-period=3s --retries=3 \
  CMD python -c "import urllib.request,sys; sys.exit(0 if urllib.request.urlopen('http://127.0.0.1:8000/health').status == 200 else 1)"
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

`.dockerignore`:

```text
.git
__pycache__/
*.pyc
.venv/
.env
```

Build and run:

```console
$ docker build -q -t learn/rpy:2 . > /dev/null && echo built
built
```

```console
$ docker run -d --name learn-rpy2 -p 18102:8000 learn/rpy:2 > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18102/health >/dev/null && break; sleep 0.5; done; curl -s localhost:18102/
{"message":"hello","uid":10001}
$ sleep 5; docker inspect --format '{{.State.Health.Status}}' learn-rpy2
healthy
```

The process now runs as the `app` user, and `HEALTHCHECK` moved the container to the `healthy` state:

```console
$ docker exec learn-rpy2 id
uid=10001(app) gid=10001(app) groups=10001(app)
```

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)

## Sources

- [Docker: Dockerfile reference](https://docs.docker.com/reference/dockerfile/)
- [Docker: Building best practices](https://docs.docker.com/build/building/best-practices/)
- [gunicorn: Settings](https://docs.gunicorn.org/en/stable/settings.html)
