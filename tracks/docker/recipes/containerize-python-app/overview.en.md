---
title: "Containerizing a Python application"
lang: en
track: docker
kind: recipe
doc: overview
slug: containerize-python-app
part: 2
levels: [1, 2, 3, 4]
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2027-01-02
---

# Containerizing a Python application

🌐 [Русский](overview.ru.md) · **English**

> Recipe: package a Python application into a Docker image so that the build uses the layer cache, the process does not run as root and the container reports its health.

## In short

A naive `Dockerfile` (`COPY . .`, then `pip install`) works but re-installs dependencies on every code edit, runs the process as root and drags extras into the image. The recipe brings it to a working shape in three steps: layer order for the cache (module 03), a non-root user and `HEALTHCHECK`, then a `.dockerignore` file and checking the result. The application is Flask under gunicorn.

## Key ideas

- Copy `requirements.txt` first and install dependencies, then the code: this way the dependency layer is cached.
- The process must not run as root: create a user with a numeric uid.
- `CMD` in exec form (`["gunicorn", ...]`): the process receives stop signals.
- `HEALTHCHECK` lets an orchestrator and `docker ps` see the state.
- `.dockerignore` keeps `.git`, `.env` and virtual environments out of the build context.
- `PYTHONUNBUFFERED=1` — logs at once, unbuffered; `PIP_NO_CACHE_DIR=1` — no pip cache in the image.
- For development with auto-reload see the separate recipe.

## Minimal example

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

```console
$ docker build -q -t learn/rpy:1 . > /dev/null && echo built
built
```

```console
$ docker run -d --name learn-rpy -p 18101:8000 learn/rpy:1 > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18101/health >/dev/null && break; sleep 0.5; done; curl -s localhost:18101/
{"message":"hello","uid":0}
```

The application answers, but `uid` is 0: the process runs as root.

## When to use and when not

| Situation | Approach |
|---|---|
| A web service in Python | this recipe |
| Minimal size is needed | a minimal image |
| Several services | Compose |
| A script with no server | an ordinary image without `HEALTHCHECK` |

- ❌ Do not run a service as root without a reason.
- ❌ Do not put secrets in the image: they stay in the layers (see module 08).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the initial `Dockerfile`, what is wrong, the improved version |
| [2. Advanced theory](advanced.en.md) | the layer cache, size, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker containerize-python-app level 5` |
| 6. Tests | not created yet — `/learn docker containerize-python-app level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [A minimal image](../minimal-image/overview.en.md)
- [An application with a database in Compose](../compose-app-with-db/overview.en.md) — the next step
