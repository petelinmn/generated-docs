---
title: "Exercises: an application with a database in Compose"
lang: en
track: docker
kind: recipe
doc: exercises
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# Exercises: an application with a database in Compose

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers. The solutions were run.

## 1. 🟢 Starting the stand

**Task:** bring up the application and the database and make two requests.

**Expected result:** the counter grows: `{"hits":1}`, `{"hits":2}`.

<details><summary>Hint</summary>

`docker compose up -d --build --wait`.

</details>

<details><summary>Solution</summary>

`app.py`:

```python
import os

import psycopg
from flask import Flask

app = Flask(__name__)


def conn():
    return psycopg.connect(os.environ["DATABASE_URL"], autocommit=True)


with conn() as c:
    c.execute("CREATE TABLE IF NOT EXISTS hits (id int PRIMARY KEY, n int NOT NULL)")
    c.execute("INSERT INTO hits VALUES (1, 0) ON CONFLICT DO NOTHING")


@app.get("/")
def index():
    with conn() as c:
        row = c.execute("UPDATE hits SET n = n + 1 WHERE id = 1 RETURNING n").fetchone()
    return {"hits": row[0]}
```

`requirements.txt`:

```text
flask==3.1.*
gunicorn==23.*
psycopg[binary]==3.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
RUN useradd --uid 10001 --create-home app
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
USER app
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

`compose.yaml`:

```yaml
services:
  db:
    image: postgres:17-alpine
    environment:
      POSTGRES_PASSWORD: dev-only-password  # a throw-away value for local use; never commit real secrets
      POSTGRES_DB: app
    volumes:
      - pgdata:/var/lib/postgresql/data
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres -d app"]
      interval: 2s
      timeout: 3s
      retries: 15

  app:
    build: .
    environment:
      DATABASE_URL: postgresql://postgres:dev-only-password@db:5432/app
    depends_on:
      db:
        condition: service_healthy
    ports:
      - "18111:8000"

volumes:
  pgdata:
```

```console
$ docker compose -p learn-rdbx up -d --build --wait 2>&1 | tail -0; true
$ curl -s localhost:18111/
{"hits":1}
$ curl -s localhost:18111/
{"hits":2}
```

</details>

## 2. 🟡 Data survives down

**Task:** stop the stand with `down`, start it again and make sure the counter continued.

**Expected result:** after the restart `{"hits":3}`.

<details><summary>Hint</summary>

the named volume `pgdata`.

</details>

<details><summary>Solution</summary>

`app.py`:

```python
import os

import psycopg
from flask import Flask

app = Flask(__name__)


def conn():
    return psycopg.connect(os.environ["DATABASE_URL"], autocommit=True)


with conn() as c:
    c.execute("CREATE TABLE IF NOT EXISTS hits (id int PRIMARY KEY, n int NOT NULL)")
    c.execute("INSERT INTO hits VALUES (1, 0) ON CONFLICT DO NOTHING")


@app.get("/")
def index():
    with conn() as c:
        row = c.execute("UPDATE hits SET n = n + 1 WHERE id = 1 RETURNING n").fetchone()
    return {"hits": row[0]}
```

`requirements.txt`:

```text
flask==3.1.*
gunicorn==23.*
psycopg[binary]==3.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
RUN useradd --uid 10001 --create-home app
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
USER app
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

`compose.yaml`:

```yaml
services:
  db:
    image: postgres:17-alpine
    environment:
      POSTGRES_PASSWORD: dev-only-password  # a throw-away value for local use; never commit real secrets
      POSTGRES_DB: app
    volumes:
      - pgdata:/var/lib/postgresql/data
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres -d app"]
      interval: 2s
      timeout: 3s
      retries: 15

  app:
    build: .
    environment:
      DATABASE_URL: postgresql://postgres:dev-only-password@db:5432/app
    depends_on:
      db:
        condition: service_healthy
    ports:
      - "18111:8000"

volumes:
  pgdata:
```

```console
$ docker compose -p learn-rdbx down 2>&1 | tail -0; true
$ docker compose -p learn-rdbx up -d --wait 2>&1 | tail -0; true
$ curl -s localhost:18111/
{"hits":3}
```

</details>

## 3. 🔴 Resetting volumes

**Task:** reset the data and make sure the counter restarted.

**Expected result:** after `down -v` it is `{"hits":1}` again.

<details><summary>Hint</summary>

`docker compose down -v`.

</details>

<details><summary>Solution</summary>

`app.py`:

```python
import os

import psycopg
from flask import Flask

app = Flask(__name__)


def conn():
    return psycopg.connect(os.environ["DATABASE_URL"], autocommit=True)


with conn() as c:
    c.execute("CREATE TABLE IF NOT EXISTS hits (id int PRIMARY KEY, n int NOT NULL)")
    c.execute("INSERT INTO hits VALUES (1, 0) ON CONFLICT DO NOTHING")


@app.get("/")
def index():
    with conn() as c:
        row = c.execute("UPDATE hits SET n = n + 1 WHERE id = 1 RETURNING n").fetchone()
    return {"hits": row[0]}
```

`requirements.txt`:

```text
flask==3.1.*
gunicorn==23.*
psycopg[binary]==3.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
RUN useradd --uid 10001 --create-home app
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
USER app
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

`compose.yaml`:

```yaml
services:
  db:
    image: postgres:17-alpine
    environment:
      POSTGRES_PASSWORD: dev-only-password  # a throw-away value for local use; never commit real secrets
      POSTGRES_DB: app
    volumes:
      - pgdata:/var/lib/postgresql/data
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres -d app"]
      interval: 2s
      timeout: 3s
      retries: 15

  app:
    build: .
    environment:
      DATABASE_URL: postgresql://postgres:dev-only-password@db:5432/app
    depends_on:
      db:
        condition: service_healthy
    ports:
      - "18111:8000"

volumes:
  pgdata:
```

```console
$ docker compose -p learn-rdbx down -v 2>&1 | tail -0; true
$ docker compose -p learn-rdbx up -d --wait 2>&1 | tail -0; true
$ curl -s localhost:18111/
{"hits":1}
$ docker compose -p learn-rdbx down -v 2>&1 | tail -0; true; docker rmi -f learn-rdbx-app > /dev/null; echo cleaned
cleaned
```

</details>
