---
title: "Exercises: containerizing a Python application"
lang: en
track: docker
kind: recipe
doc: exercises
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Exercises: containerizing a Python application

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers. The solutions were run.

## 1. 🟢 Build and run

**Task:** build an image from the initial `Dockerfile` and check the application's answer.

**Expected result:** the answer contains `"uid":0`.

<details><summary>Hint</summary>

`docker build`, `docker run -p`, `curl`.

</details>

<details><summary>Solution</summary>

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
$ docker run -d --name learn-rpy -p 18103:8000 learn/rpy:1 > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18103/health >/dev/null && break; sleep 0.5; done; curl -s localhost:18103/
{"message":"hello","uid":0}
$ docker rm -f learn-rpy > /dev/null; docker rmi -f learn/rpy:1 > /dev/null; echo cleaned
cleaned
```

</details>

## 2. 🟡 Not root

**Task:** add a user and check `id` in the container.

**Expected result:** `uid=10001(app)`.

<details><summary>Hint</summary>

`useradd --uid 10001` and `USER`.

</details>

<details><summary>Solution</summary>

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

```console
$ docker build -q -t learn/rpy:2 . > /dev/null && echo built
built
$ docker run -d --name learn-rpy2 learn/rpy:2 > /dev/null; sleep 2; docker exec learn-rpy2 id
uid=10001(app) gid=10001(app) groups=10001(app)
$ docker rm -f learn-rpy2 > /dev/null; docker rmi -f learn/rpy:2 > /dev/null; echo cleaned
cleaned
```

</details>

## 3. 🔴 The layer cache

**Task:** make sure that a code edit does not rebuild the dependencies.

**Expected result:** the `COPY requirements.txt` and `RUN pip` layers are `CACHED`, only `COPY app.py` runs.

<details><summary>Hint</summary>

`docker build --progress=plain` twice.

</details>

<details><summary>Solution</summary>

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

```console
$ docker build -q -t learn/rpy:3 . > /dev/null
$ echo '# exercise edit' >> app.py
$ docker build --progress=plain -t learn/rpy:3 . 2>&1
[4/6] COPY requirements.txt .                        CACHED
[5/6] RUN pip install -r requirements.txt            CACHED
[6/6] COPY app.py .                                  executed
$ docker rmi -f learn/rpy:3 > /dev/null; echo cleaned
```

</details>
