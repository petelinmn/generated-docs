---
title: "An application with a database in Compose: basics"
lang: en
track: docker
kind: recipe
doc: basics
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# An application with a database in Compose: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified on Docker 29.6 with Compose v5, the `postgres:17-alpine` and `python:3.12-slim` images. The project is called `learn-rdb`, the port is 18111.

## Files

The application counts hits in the `hits` table; `compose.yaml` describes the database, the application and the volume:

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

## Starting

`up -d --build --wait` builds the application image, starts the services and waits for the `healthy` state of the service that has a check. The application starts only after the database passed its check:

```console
$ docker compose -p learn-rdb up -d --build --wait 2>&1 | tail -0; true
$ docker compose -p learn-rdb ps --format '{{.Service}}  {{.Status}}' | sort
app  Up
db  Up (healthy)
```

Every request increments the counter in the database:

```console
$ curl -s localhost:18111/
{"hits":1}
$ curl -s localhost:18111/
{"hits":2}
$ curl -s localhost:18111/
{"hits":3}
```

## What happens to the data

The `down` command removes the containers and the network but not the `pgdata` volume:

```console
$ docker compose -p learn-rdb down 2>&1 | tail -0; true
$ docker volume ls --format '{{.Name}}' | grep learn-rdb
learn-rdb_pgdata
```

After a restart the counter continues from the saved value:

```console
$ docker compose -p learn-rdb up -d --wait 2>&1 | tail -0; true
$ curl -s localhost:18111/
{"hits":4}
```

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [06 · Docker Compose](../../modules/06-compose/overview.en.md)

## Sources

- [Docker Compose: services](https://docs.docker.com/reference/compose-file/services/)
- [Docker Compose: depends_on](https://docs.docker.com/reference/compose-file/services/#depends_on)
- [Docker Hub: postgres](https://hub.docker.com/_/postgres)
