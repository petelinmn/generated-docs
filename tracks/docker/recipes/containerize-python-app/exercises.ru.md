---
title: "Упражнения: контейнеризация Python-приложения"
lang: ru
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

# Упражнения: контейнеризация Python-приложения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте. Решения проверены запуском.

## 1. 🟢 Сборка и запуск

**Задача:** соберите образ из исходного `Dockerfile` и проверьте ответ приложения.

**Ожидаемый результат:** ответ содержит `"uid":0`.

<details><summary>Подсказка</summary>

`docker build`, `docker run -p`, `curl`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Не root

**Задача:** добавьте пользователя и проверьте `id` в контейнере.

**Ожидаемый результат:** `uid=10001(app)`.

<details><summary>Подсказка</summary>

`useradd --uid 10001` и `USER`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Кэш слоёв

**Задача:** убедитесь, что правка кода не пересобирает зависимости.

**Ожидаемый результат:** слои `COPY requirements.txt` и `RUN pip` — `CACHED`, выполняется только `COPY app.py`.

<details><summary>Подсказка</summary>

`docker build --progress=plain` дважды.

</details>

<details><summary>Решение</summary>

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
